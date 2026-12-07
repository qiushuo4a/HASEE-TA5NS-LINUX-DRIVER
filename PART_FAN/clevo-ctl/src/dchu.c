// SPDX-License-Identifier: GPL-2.0
/*
 * dchu.c - the one and only transport: \_SB.DCHU._DSM through /dev/clevo_kbd.
 */
#include <errno.h>
#include <fcntl.h>
#include <stdio.h>
#include <string.h>
#include <unistd.h>
#include <sys/ioctl.h>

#include "clevoctl.h"

int dchu_open(struct dchu *d, const char *path, int dry_run)
{
	memset(d, 0, sizeof(*d));
	d->dry_run = dry_run;
	d->fd = open(path, O_RDWR);
	if (d->fd < 0) {
		fprintf(stderr, "clevoctl: cannot open %s: %s\n",
			path, strerror(errno));
		if (errno == EACCES)
			fprintf(stderr, "clevoctl: run as root "
				"(/dev/clevo_kbd is 0600 root)\n");
		if (errno == ENOENT)
			fprintf(stderr, "clevoctl: load the transport first: "
				"sudo modprobe clevo_kbd\n");
		return -1;
	}
	return 0;
}

void dchu_close(struct dchu *d)
{
	if (d->fd >= 0)
		close(d->fd);
	d->fd = -1;
}

int dchu_call(struct dchu *d, uint32_t fn, uint32_t value,
	      const uint8_t *extra, unsigned extra_len,
	      struct clevo_kbd_io *out)
{
	struct clevo_kbd_io r;

	memset(&r, 0, sizeof(r));
	r.cmd = fn;
	r.value = value;
	if (extra_len) {
		if (extra_len > CLEVO_KBD_MAX_EXTRA) {
			fprintf(stderr, "clevoctl: payload tail too long\n");
			return -EINVAL;
		}
		r.extra_len = (uint16_t)extra_len;
		memcpy(r.extra, extra, extra_len);
	}

	if (d->fd < 0)
		return -ENODEV;
	if (ioctl(d->fd, CLEVO_KBD_IOC_SEND, &r) < 0)
		return -errno;
	if (out)
		*out = r;
	return 0;
}

int dchu_package(struct dchu *d, uint32_t fn, uint8_t out[CLEVO_KBD_OUT_MAX])
{
	struct clevo_kbd_io r;
	int rc = dchu_call(d, fn, 0, NULL, 0, &r);

	if (rc)
		return rc;
	if (r.acpi_status) {
		fprintf(stderr, "clevoctl: _DSM(%u) failed, ACPI status 0x%x\n",
			fn, r.acpi_status);
		return -EIO;
	}
	if (!r.out_len) {
		fprintf(stderr, "clevoctl: _DSM(%u) returned no buffer\n", fn);
		return -EIO;
	}
	memset(out, 0, CLEVO_KBD_OUT_MAX);
	memcpy(out, r.out, r.out_len < CLEVO_KBD_OUT_MAX
	       ? r.out_len : CLEVO_KBD_OUT_MAX);
	return 0;
}

int dchu_get_int(struct dchu *d, uint32_t fn, uint32_t *value)
{
	struct clevo_kbd_io r = { 0 };
	int rc = dchu_call(d, fn, 0, NULL, 0, &r);

	if (rc)
		return rc;
	if (!r.out_len && !r.acpi_status && !r.ret)
		return -EIO;
	*value = r.ret;
	return 0;
}

int dchu_scmd(struct dchu *d, unsigned sub, uint32_t arg)
{
	if (sub > 0xff) {
		fprintf(stderr, "clevoctl: sub command out of range\n");
		return -EINVAL;
	}
	/* BitConverter.GetBytes(data) then array[3] = SubCommand */
	return dchu_call(d, DCHU_FN_CMD,
			 (arg & 0x00ffffffu) | ((uint32_t)sub << 24),
			 NULL, 0, NULL);
}

int dchu_ec_xact(struct dchu *d, uint8_t fcmd, uint8_t fdat, uint8_t fbuf,
		 uint8_t fbf1, uint8_t fbf2, uint8_t fbf3, uint8_t out6[6])
{
	/* payload[0]=1, [1]=FDAT, [2]=FBUF, [3]=FBF1, [4]=FBF2, [5]=FBF3,
	 * [6]=FCMD, [7]=repeat count (0 = single transaction) */
	uint32_t v = PK04_EC_XACT | ((uint32_t)fdat << 8) |
		     ((uint32_t)fbuf << 16) | ((uint32_t)fbf1 << 24);
	uint8_t tail[4] = { fbf2, fbf3, fcmd, 0 };
	struct clevo_kbd_io r;
	int rc = dchu_call(d, DCHU_PKG_SYSINFO, v, tail, sizeof(tail), &r);

	if (rc)
		return rc;
	if (r.acpi_status) {
		fprintf(stderr, "clevoctl: PK04 EC transaction failed, "
			"ACPI status 0x%x\n", r.acpi_status);
		return -EIO;
	}
	if (r.out_len < 6) {
		fprintf(stderr, "clevoctl: PK04 returned %u bytes, wanted 6\n",
			r.out_len);
		return -EIO;
	}
	memcpy(out6, r.out, 6);
	return 0;
}
