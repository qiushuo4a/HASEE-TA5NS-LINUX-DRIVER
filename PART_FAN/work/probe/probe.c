// SPDX-License-Identifier: GPL-2.0
/* Read-only probe of \_SB.DCHU via /dev/clevo_kbd. Sends only GET commands. */
#include <stdio.h>
#include <stdint.h>
#include <string.h>
#include <fcntl.h>
#include <unistd.h>
#include <errno.h>
#include <sys/ioctl.h>

#define PAYLOAD 256
#define EXTRA_MAX 252
#define OUT_MAX 256
struct clevo_kbd_io {
	uint32_t cmd;
	uint32_t value;
	uint16_t extra_len;
	uint8_t  extra[EXTRA_MAX];
	uint32_t acpi_status;
	uint32_t ret;
	uint32_t out_len;
	uint8_t  out[OUT_MAX];
};
#define CLEVO_KBD_IOC_MAGIC 'K'
#define CLEVO_KBD_IOC_SEND _IOWR(CLEVO_KBD_IOC_MAGIC, 1, struct clevo_kbd_io)

static int dev = -1;

static int call(uint32_t cmd, uint32_t value, uint8_t *extra, int extra_len,
		struct clevo_kbd_io *r)
{
	memset(r, 0, sizeof(*r));
	r->cmd = cmd;
	r->value = value;
	if (extra_len > 0) {
		r->extra_len = extra_len;
		memcpy(r->extra, extra, extra_len);
	}
	if (ioctl(dev, CLEVO_KBD_IOC_SEND, r) < 0)
		return -errno;
	return 0;
}

static void dump_pkg(const char *label, uint32_t cmd)
{
	struct clevo_kbd_io r;
	int rc = call(cmd, 0, NULL, 0, &r);
	int i, j;

	printf("== %s: _DSM(fn=%u) rc=%d acpi=0x%x ret=0x%x out_len=%u\n",
	       label, cmd, rc, r.acpi_status, r.ret, r.out_len);
	if (rc || !r.out_len)
		return;
	for (i = 0; i < (int)r.out_len && i < 64; i += 16) {
		printf("  [%02x]", i);
		for (j = 0; j < 16 && i + j < (int)r.out_len; j++)
			printf(" %02x", r.out[i + j]);
		printf("\n");
	}
}

int main(void)
{
	struct clevo_kbd_io r;
	uint8_t extra[8];
	int rc;

	dev = open("/dev/clevo_kbd", O_RDWR);
	if (dev < 0) {
		perror("open /dev/clevo_kbd");
		return 1;
	}

	dump_pkg("PK0C fan telemetry (cmd 12)", 12);
	dump_pkg("PK0D fan/keyboard config (cmd 13)", 13);
	dump_pkg("PK11 feature support (cmd 17)", 17);

	/* GCMD integer reads (function indices listed in DSDT _DSM dispatch) */
	{
		static const uint32_t gets[] = { 0x10, 0x12, 0x32, 0x33, 0x60, 0x62, 0x63 };
		unsigned k;
		printf("== GCMD integer reads\n");
		for (k = 0; k < sizeof(gets) / sizeof(gets[0]); k++) {
			rc = call(gets[k], 0, NULL, 0, &r);
			printf("  fn=0x%02x rc=%d acpi=0x%x ret=0x%08x\n",
			       gets[k], rc, r.acpi_status, r.ret);
		}
	}

	/* PK04 sub-command 8 = system info package (read only) */
	memset(extra, 0, sizeof(extra));
	extra[0] = 8;
	rc = call(4, 0, extra, 8, &r);
	printf("== PK04 sub 8 (sysinfo) rc=%d acpi=0x%x out_len=%u\n",
	       rc, r.acpi_status, r.out_len);
	if (!rc && r.out_len) {
		int i;
		printf("  ");
		for (i = 0; i < 32 && i < (int)r.out_len; i++)
			printf("%02x ", r.out[i]);
		printf("\n");
	}

	close(dev);
	return 0;
}
