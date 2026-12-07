// SPDX-License-Identifier: GPL-2.0
/*
 * ledctl - control the keyboard backlight of Clevo/Insyde machines whose
 *         keyboard is the "15 colour zone RGB" type (Kb_Type = 6).
 *
 * Reconstructed from Control Center 3.0 (LedKeyboardSetting.exe / RGBKB.cs)
 * and from the firmware itself (DSDT \_SB.DCHU.SCMD, function index 103).
 *
 *   ledctl status                 show Kb_Type and capability bits
 *   ledctl on | off               enable / disable the backlight
 *   ledctl bright 1..4            brightness level
 *   ledctl color R G B            all three zones to one colour
 *   ledctl zone left|mid|right R G B
 *   ledctl mode NAME              custom|breath|random|wave|cycle|dance|tempo|flash|all
 *   ledctl raw CMD VALUE          send an arbitrary 32-bit command word
 *   ledctl demo                   walk through a few states
 *
 * Requires /dev/clevo_kbd (module clevo_kbd.ko).
 */

#include <errno.h>
#include <fcntl.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <sys/ioctl.h>
#include <unistd.h>

#include "../kernel/clevo_kbd.h"

#define FN_LED 103	/* SCMD function index used by SetDCHU_Data for LEDs */
#define FN_CAP 13	/* capability / status buffer (Kb_Type at [15]) */

/* command word prefixes, read out of the AML dispatch */
#define CMD_ZONE	0xF0u
#define CMD_BRIGHT	0xF4u
#define CMD_ENABLE	0xE0u

/* zone ids as the firmware sees them (Local4 of the command word) */
enum { ZONE_LEFT = 0, ZONE_MID = 1, ZONE_RIGHT = 2, ZONE_BAR = 3, ZONE_LOGO = 6 };

static int fd = -1;

static int xfer(unsigned int cmd, unsigned int value, struct clevo_kbd_io *out)
{
	struct clevo_kbd_io r;

	memset(&r, 0, sizeof(r));
	r.cmd = cmd;
	r.value = value;

	if (ioctl(fd, CLEVO_KBD_IOC_SEND, &r) < 0) {
		if (errno == ENOTTY || errno == EINVAL)
			fprintf(stderr, "ledctl: device rejected request: %s\n",
				strerror(errno));
		else
			fprintf(stderr, "ledctl: ioctl failed: %s\n", strerror(errno));
		return -1;
	}
	if (r.acpi_status) {
		fprintf(stderr, "ledctl: ACPI status 0x%x for cmd %u\n",
			r.acpi_status, cmd);
		return -1;
	}
	if (out)
		*out = r;
	return 0;
}

static int send_word(unsigned int value)
{
	return xfer(FN_LED, value, NULL);
}

static unsigned int enc_zone(int zone, int r, int g, int b)
{
	return ((unsigned int)(CMD_ZONE + zone) << 24)
	     | ((unsigned int)(b & 0xff) << 16)
	     | ((unsigned int)(r & 0xff) << 8)
	     |  (unsigned int)(g & 0xff);
}

static unsigned int enc_bright(int level)
{
	static const unsigned char v[5] = { 0, 47, 95, 143, 191 };

	if (level < 1) level = 1;
	if (level > 4) level = 4;
	return ((unsigned int)CMD_BRIGHT << 24) | v[level];
}

static unsigned int enc_enable(int on, unsigned int zones)
{
	unsigned int word = (unsigned int)CMD_ENABLE << 24;

	if (on)
		word |= 1u << 12;		/* status */
	word |= (zones & 1) ? (1u << 16) : 0;	/* left  */
	word |= (zones & 2) ? (1u << 17) : 0;	/* mid   */
	word |= (zones & 4) ? (1u << 18) : 0;	/* right */
	return word;
}

static void usage(void)
{
	fprintf(stderr,
"usage: ledctl <command>\n"
"  status                        show keyboard type and capabilities\n"
"  on | off                      backlight on/off (all zones)\n"
"  bright 1..4                   brightness level\n"
"  color R G B                   all zones\n"
"  zone left|mid|right R G B     single zone\n"
"  mode NAME                     custom|breath|random|wave|cycle|dance|tempo|flash|all\n"
"  raw CMD VALUE                 raw 32-bit command word (decimal or 0x...)\n"
"  demo                          cycle a few visible states\n"
"  -d PATH                       device (default /dev/clevo_kbd)\n");
}

static int read_caps(struct clevo_kbd_io *r)
{
	if (xfer(FN_CAP, 0, r))
		return -1;
	if (r->out_len < 16) {
		fprintf(stderr, "ledctl: capability buffer too short (%u)\n",
			r->out_len);
		return -1;
	}
	return 0;
}

static const struct { const char *name; unsigned int word; } modes[] = {
	{ "random", 0x70000000u },
	{ "dance",  0x80000000u },
	{ "tempo",  0x90000000u },
	{ "flash",  0xA0000000u },
	{ "wave",   0xB0000000u },
	{ "cycle",  0x33000000u },
	{ "breath", 0x1002A000u },
};

int main(int argc, char **argv)
{
	const char *dev = "/dev/clevo_kbd";
	const char *cmdname;
	struct clevo_kbd_io r;
	int i = 1;

	if (i < argc && !strcmp(argv[i], "-d") && i + 1 < argc) {
		dev = argv[i + 1];
		i += 2;
	}

	if (i >= argc) {
		usage();
		return 2;
	}
	cmdname = argv[i++];

	if (i < argc && (!strcmp(cmdname, "status") || !strcmp(cmdname, "demo"))) {
		usage();
		return 2;
	}

	fd = open(dev, O_RDWR);
	if (fd < 0) {
		fprintf(stderr, "ledctl: cannot open %s: %s\n", dev, strerror(errno));
		fprintf(stderr, "ledctl: is clevo_kbd.ko loaded?\n");
		return 1;
	}

	if (!strcmp(cmdname, "status")) {
		if (read_caps(&r))
			return 1;
		printf("capability buffer (%u bytes):\n", r.out_len);
		for (unsigned int k = 0; k < r.out_len; k++) {
			printf("%02x%s", r.out[k], (k % 16 == 15) ? "\n" : " ");
		}
		if (r.out_len % 16)
			printf("\n");
		printf("Kb_Type = %u  (6 = 15 colour zone RGB)\n", r.out[15]);
		return 0;
	}

	if (!strcmp(cmdname, "on")) {
		/* restoring a non-zero brightness is what actually lights the
		 * panel: brightness 0 (see "off") is the master switch. */
		if (send_word(enc_enable(1, 7)))
			return 1;
		return send_word(enc_bright(2)) ? 1 : 0;
	}

	if (!strcmp(cmdname, "off")) {
		/* Verified on hardware: 0xF4000000 (brightness 0) blanks the
		 * backlight.  Clearing the enable mask (0xE0...) does not. */
		return send_word(0xF4000000u) ? 1 : 0;
	}

	if (!strcmp(cmdname, "bright")) {
		int lvl;
		if (i >= argc) { usage(); return 2; }
		lvl = atoi(argv[i]);
		return send_word(enc_bright(lvl)) ? 1 : 0;
	}

	if (!strcmp(cmdname, "color")) {
		int c[3];
		if (i + 2 >= argc) { usage(); return 2; }
		for (int k = 0; k < 3; k++)
			c[k] = (int)strtol(argv[i + k], NULL, 0);
		if (send_word(enc_bright(4)))
			return 1;
		if (send_word(enc_enable(1, 7)))
			return 1;
		for (int z = 0; z < 3; z++)
			if (send_word(enc_zone(z, c[0], c[1], c[2])))
				return 1;
		return 0;
	}

	if (!strcmp(cmdname, "zone")) {
		int zone, c[3];
		if (i + 3 >= argc) { usage(); return 2; }
		if (!strcmp(argv[i], "left"))       zone = ZONE_LEFT;
		else if (!strcmp(argv[i], "mid"))   zone = ZONE_MID;
		else if (!strcmp(argv[i], "right")) zone = ZONE_RIGHT;
		else { usage(); return 2; }
		for (int k = 0; k < 3; k++)
			c[k] = (int)strtol(argv[i + 1 + k], NULL, 0);
		if (send_word(enc_enable(1, 7)))
			return 1;
		return send_word(enc_zone(zone, c[0], c[1], c[2])) ? 1 : 0;
	}

	if (!strcmp(cmdname, "mode")) {
		if (i >= argc) { usage(); return 2; }
		if (!strcmp(argv[i], "custom")) {
			if (send_word(enc_bright(4)))
				return 1;
			if (send_word(enc_enable(1, 7)))
				return 1;
			return 0;
		}
		if (!strcmp(argv[i], "all")) {
			if (send_word(enc_bright(4)))
				return 1;
			if (send_word(enc_enable(1, 7)))
				return 1;
			for (int z = 0; z < 3; z++)
				if (send_word(enc_zone(z, 255, 255, 255)))
					return 1;
			return 0;
		}
		for (unsigned k = 0; k < sizeof(modes) / sizeof(modes[0]); k++) {
			if (!strcmp(argv[i], modes[k].name)) {
				if (send_word(enc_enable(1, 7)))
					return 1;
				return send_word(modes[k].word) ? 1 : 0;
			}
		}
		fprintf(stderr, "ledctl: unknown mode '%s'\n", argv[i]);
		return 2;
	}

	if (!strcmp(cmdname, "raw")) {
		unsigned int cmd, value;
		if (i + 1 >= argc) { usage(); return 2; }
		cmd = (unsigned int)strtoul(argv[i], NULL, 0);
		value = (unsigned int)strtoul(argv[i + 1], NULL, 0);
		if (xfer(cmd, value, &r))
			return 1;
		printf("_DSM(%u, 0x%08x) -> ret 0x%x", cmd, value, r.ret);
		if (r.out_len)
			printf(", %u byte buffer\n", r.out_len);
		else
			printf("\n");
		return 0;
	}

	if (!strcmp(cmdname, "demo")) {
		const int colors[][3] = {
			{ 255, 0, 0 }, { 0, 255, 0 }, { 0, 0, 255 },
			{ 255, 255, 0 }, { 0, 255, 255 }, { 255, 0, 255 },
		};
		send_word(enc_bright(4));
		send_word(enc_enable(1, 7));
		for (unsigned k = 0; k < sizeof(colors) / sizeof(colors[0]); k++) {
			for (int z = 0; z < 3; z++)
				send_word(enc_zone(z, colors[k][0], colors[k][1],
						   colors[k][2]));
			printf("colour %d: R=%d G=%d B=%d\n", (int)k,
			       colors[k][0], colors[k][1], colors[k][2]);
			fflush(stdout);
			sleep(1);
		}
		return 0;
	}

	usage();
	return 2;
}
