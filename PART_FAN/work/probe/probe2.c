// SPDX-License-Identifier: GPL-2.0
/* Read-only probe #2: PK04 raw EC transaction to read EC-side mode registers. */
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

static int dev;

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

/* PK04 sub 1: FDAT/FBUF/FBF1..3/FCMD, count=0 -> single transaction */
static int ec_xact(uint8_t fdat, uint8_t fbuf, uint8_t fbf1, uint8_t fbf2,
		   uint8_t fbf3, uint8_t fcmd, uint8_t *out6)
{
	struct clevo_kbd_io r;
	uint8_t p[8] = { 1, fdat, fbuf, fbf1, fbf2, fbf3, fcmd, 0 };
	int rc = call(4, 0, p, 8, &r);

	if (rc) {
		printf("  ec_xact(fcmd=0x%02x) rc=%d\n", fcmd, rc);
		return rc;
	}
	memcpy(out6, r.out, 6);
	return 0;
}

static void show(const char *label, uint8_t fcmd, uint8_t fdat)
{
	uint8_t o[6];
	int rc = ec_xact(fdat, 0, 0, 0, 0, fcmd, o);

	if (rc)
		return;
	printf("== %-34s FCMD=0x%02x FDAT=0x%02x -> "
	       "FCMD=0x%02x FDAT=0x%02x FBUF=0x%02x FBF1=0x%02x FBF2=0x%02x FBF3=0x%02x\n",
	       label, fcmd, fdat, o[0], o[1], o[2], o[3], o[4], o[5]);
}

int main(void)
{
	struct clevo_kbd_io r;
	uint8_t p[8];

	dev = open("/dev/clevo_kbd", O_RDWR);
	if (dev < 0) {
		perror("open");
		return 1;
	}

	show("perf mode (0xD8 read)", 0xD8, 0);
	show("fan mode  (0xD7 read)", 0xD7, 0);
	show("fan mode  (0xD7 read, FDAT=1)", 0xD7, 1);

	/* PK04 sub 8: system info (temperatures / power state flags) */
	memset(p, 0, sizeof(p));
	p[0] = 8;
	if (call(4, 0, p, 8, &r) == 0) {
		int i;
		printf("== PK04 sub8 sysinfo [0..31]:");
		for (i = 0; i < 32 && i < (int)r.out_len; i++)
			printf(" %02x", r.out[i]);
		printf("\n");
	}

	/* fan mode read again directly from PK0D slot 0x0E for cross-check */
	if (call(13, 0, NULL, 0, &r) == 0)
		printf("== PK0D[0x0C]=%u fancount  [0x0E]=%u fanmode-raw\n",
		       r.out[0x0C], r.out[0x0E]);

	close(dev);
	return 0;
}
