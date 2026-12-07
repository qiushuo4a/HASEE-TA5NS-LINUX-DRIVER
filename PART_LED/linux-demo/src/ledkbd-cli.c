/*
 * ledkbd-cli.c - command line front end for the Linux per-key LED demo.
 *
 * Default behaviour is DRY-RUN: no hardware is touched, the feature reports
 * that would be sent are printed instead.  Pass --commit to actually talk to
 * the keyboard controller.
 *
 * SPDX-License-Identifier: MIT
 */
#define _GNU_SOURCE
#include "ledkbd.h"
#include "keymap.h"

#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <strings.h>
#include <unistd.h>

static void usage(FILE *f)
{
	fprintf(f,
"ledkbd - Linux control of Hasee/Clevo per-key RGB keyboards\n"
"\n"
"Usage: ledkbd [--commit] [--quiet] <command> [args...]\n"
"\n"
"Global options:\n"
"  --commit          really send HID reports (default: dry-run, print only)\n"
"  --quiet           suppress the dry-run report dump\n"
"\n"
"Commands:\n"
"  list                        list the recovered per-key LED indices\n"
"  info                        query MCU firmware / layout\n"
"  off                         turn the keyboard backlight off\n"
"  bright <0-4> [speed]        backlight level (0 = off), speed 0..4\n"
"  clear                       clear the per-key colour buffer\n"
"  set <key|all> <r> <g> <b>   static colour for one LED index or all keys\n"
"  keys <r> <g> <b>            paint every key of the recovered map\n"
"  effect <name> [--color r,g,b] [--param n]\n"
"      wave breath blink random scan ripple snake\n"
"      wave-adv scan-color random-color snake-adv fn-color\n"
"  lightbar <cmd> [b0 ... b61]   raw 62-byte light-bar report\n"
"\n"
"examples:\n"
"  ledkbd off\n"
"  ledkbd bright 3 2\n"
"  ledkbd keys 255 0 0\n"
"  ledkbd set all 0 0 255\n"
"  ledkbd effect wave-adv --param 3 --color 0,255,128\n"
"  ledkbd --commit bright 4 2\n");
}

/* ------------------------------------------------------------ argument helpers -- */

static int parse_key(const char *s, int *out)
{
	char *end = NULL;
	long v;

	if (!strcmp(s, "all")) {
		*out = -1;
		return 0;
	}
	v = strtol(s, &end, 0);
	if (end && *end == '\0' && v >= 0 && v <= 255) {
		*out = (int)v;
		return 0;
	}
	for (int i = 0; i < LEDKBD_KEY_COUNT; i++) {
		if (!strcasecmp(s, ledkbd_keys[i].label)) {
			*out = ledkbd_keys[i].code;
			return 0;
		}
	}
	return -1;
}

static int parse_color(const char *s, unsigned char *r, unsigned char *g,
		       unsigned char *b)
{
	int rr, gg, bb;

	if (sscanf(s, "%d,%d,%d", &rr, &gg, &bb) == 3) {
		if (rr < 0 || rr > 255 || gg < 0 || gg > 255 || bb < 0 || bb > 255)
			return -1;
		*r = (unsigned char)rr;
		*g = (unsigned char)gg;
		*b = (unsigned char)bb;
		return 0;
	}
	/* also accept "#RRGGBB" */
	if (s[0] == '#' && strlen(s) == 7) {
		unsigned long v = strtoul(s + 1, NULL, 16);
		*r = (unsigned char)((v >> 16) & 0xFF);
		*g = (unsigned char)((v >> 8) & 0xFF);
		*b = (unsigned char)(v & 0xFF);
		return 0;
	}
	return -1;
}

static int parse_rgb3(char **a, unsigned char *r, unsigned char *g,
		      unsigned char *b)
{
	int rr, gg, bb;

	if (sscanf(a[0], "%d", &rr) != 1)
		return -1;
	if (sscanf(a[1], "%d", &gg) != 1)
		return -1;
	if (sscanf(a[2], "%d", &bb) != 1)
		return -1;
	if (rr < 0 || rr > 255 || gg < 0 || gg > 255 || bb < 0 || bb > 255)
		return -1;
	*r = (unsigned char)rr;
	*g = (unsigned char)gg;
	*b = (unsigned char)bb;
	return 0;
}

static int effect_from_name(const char *n, enum ledkbd_mode *m)
{
	if (!strcmp(n, "wave")) *m = LEDKBD_MODE_WAVE;
	else if (!strcmp(n, "breath")) *m = LEDKBD_MODE_BREATH;
	else if (!strcmp(n, "blink")) *m = LEDKBD_MODE_BLINK;
	else if (!strcmp(n, "random")) *m = LEDKBD_MODE_RANDOM;
	else if (!strcmp(n, "scan")) *m = LEDKBD_MODE_SCAN;
	else if (!strcmp(n, "ripple")) *m = LEDKBD_MODE_RIPPLE;
	else if (!strcmp(n, "snake")) *m = LEDKBD_MODE_SNAKE;
	else if (!strcmp(n, "wave-adv")) *m = LEDKBD_MODE_WAVE_ADV;
	else if (!strcmp(n, "scan-color")) *m = LEDKBD_MODE_SCAN_COLOR;
	else if (!strcmp(n, "random-color")) *m = LEDKBD_MODE_RANDOM_COLOR;
	else if (!strcmp(n, "snake-adv")) *m = LEDKBD_MODE_SNAKE_ADV;
	else if (!strcmp(n, "fn-color")) *m = LEDKBD_MODE_FN_COLOR;
	else return -1;
	return 0;
}

/* ---------------------------------------------------------------------- main -- */

int main(int argc, char **argv)
{
	struct ledkbd_dev dev;
	const char *cmd = NULL;
	char **args = calloc((size_t)argc + 1, sizeof(*args));
	int nargs = 0;
	int commit = 0, quiet = 0, rc = LEDKBD_OK;

	if (!args)
		return 1;
	ledkbd_dev_init(&dev);

	for (int i = 1; i < argc; i++) {
		if (!strcmp(argv[i], "--commit")) {
			commit = 1;
		} else if (!strcmp(argv[i], "--quiet")) {
			quiet = 1;
		} else if (!strcmp(argv[i], "-h") || !strcmp(argv[i], "--help")) {
			usage(stdout);
			free(args);
			return 0;
		} else if (!cmd) {
			cmd = argv[i];
		} else {
			args[nargs++] = argv[i];
		}
	}

	if (!cmd) {
		usage(stderr);
		free(args);
		return 2;
	}
	dev.commit = commit;

	/* ---- commands that never need a device ---- */
	if (!strcmp(cmd, "list")) {
		printf("%-12s %-6s %-6s %s\n", "label", "code", "code2", "geometry");
		for (int i = 0; i < LEDKBD_KEY_COUNT; i++) {
			const struct ledkbd_key *k = &ledkbd_keys[i];
			printf("%-12s 0x%02x   0x%02x   x=%.0f y=%.0f w=%.0f h=%.0f\n",
			       k->label[0] ? k->label : "-", k->code, k->code2,
			       k->x, k->y, k->w, k->h);
		}
		printf("\n%d keys; LED index = (bank << 5) | column\n",
		       LEDKBD_KEY_COUNT);
		free(args);
		return 0;
	}

	/* ---- everything else opens (or pretends to open) the controller ---- */
	rc = ledkbd_perkey_init(&dev);
	if (rc != LEDKBD_OK) {
		fprintf(stderr, "ledkbd: %s: %s\n", ledkbd_strerror(rc),
			ledkbd_last_error(&dev));
		free(args);
		return 1;
	}

	if (!strcmp(cmd, "info")) {
		struct ledkbd_info info;
		ledkbd_get_info(&dev, &info);
		printf("hidraw         : %s\n", dev.hidraw_path);
		printf("feature report : id 0x%02X, %zu byte(s)\n", LEDKBD_REPORT_ID,
		       dev.report_len);
		printf("layout type    : %d\n", info.layout_type);
		printf("layout language: %d\n", info.layout_language);
		printf("extended effect: %s\n",
		       info.supports_new_effect ? "yes" : "no/unknown");
		if (info.have_fw)
			printf("MCU firmware   : %s.%s\n", info.fw_minor,
			       info.fw_revision);
		else
			printf("MCU firmware   : not reported\n");

	} else if (!strcmp(cmd, "off")) {
		rc = ledkbd_set_brightness(&dev, 0, 0);

	} else if (!strcmp(cmd, "bright")) {
		int level, speed = 2;
		if (nargs < 1) {
			fprintf(stderr, "bright needs a level 0..4\n");
			rc = LEDKBD_ERR_ARG;
		} else {
			level = atoi(args[0]);
			if (nargs > 1)
				speed = atoi(args[1]);
			rc = ledkbd_set_brightness(&dev, level, speed);
		}

	} else if (!strcmp(cmd, "clear")) {
		rc = ledkbd_clear_all(&dev);

	} else if (!strcmp(cmd, "set")) {
		int key;
		unsigned char r, g, b;
		if (nargs < 4 || parse_key(args[0], &key) < 0 ||
		    parse_rgb3(&args[1], &r, &g, &b) < 0) {
			fprintf(stderr, "set needs <key|all> <r> <g> <b>\n");
			rc = LEDKBD_ERR_ARG;
		} else if (key < 0) {
			rc = ledkbd_set_all(&dev, r, g, b);
		} else {
			rc = ledkbd_set_key(&dev, (unsigned char)key, r, g, b);
			for (int i = 0; rc == LEDKBD_OK && i < LEDKBD_KEY_COUNT; i++) {
				if (ledkbd_keys[i].code == key && ledkbd_keys[i].code2)
					rc = ledkbd_set_key(&dev,
							    ledkbd_keys[i].code2,
							    r, g, b);
			}
		}

	} else if (!strcmp(cmd, "keys")) {
		unsigned char r, g, b;
		if (nargs < 3 || parse_rgb3(args, &r, &g, &b) < 0) {
			fprintf(stderr, "keys needs <r> <g> <b>\n");
			rc = LEDKBD_ERR_ARG;
		} else {
			rc = ledkbd_clear_all(&dev);
			for (int i = 0; rc == LEDKBD_OK && i < LEDKBD_KEY_COUNT; i++) {
				rc = ledkbd_set_key(&dev, ledkbd_keys[i].code, r, g, b);
				if (rc == LEDKBD_OK && ledkbd_keys[i].code2)
					rc = ledkbd_set_key(&dev,
							    ledkbd_keys[i].code2,
							    r, g, b);
			}
			if (rc == LEDKBD_OK)
				rc = ledkbd_set_brightness(&dev, 4, 2);
		}

	} else if (!strcmp(cmd, "effect")) {
		enum ledkbd_mode mode;
		unsigned char r = 0, g = 0, b = 255;
		int param = 0, have_param = 0;

		if (nargs < 1 || effect_from_name(args[0], &mode) < 0) {
			fprintf(stderr, "effect needs a name, see --help\n");
			rc = LEDKBD_ERR_ARG;
			goto done;
		}
		for (int i = 1; i < nargs; i++) {
			if (!strcmp(args[i], "--color") && i + 1 < nargs) {
				if (parse_color(args[++i], &r, &g, &b) < 0) {
					fprintf(stderr, "bad --color value\n");
					rc = LEDKBD_ERR_ARG;
					goto done;
				}
			} else if (!strncmp(args[i], "--color=", 8)) {
				if (parse_color(args[i] + 8, &r, &g, &b) < 0) {
					fprintf(stderr, "bad --color value\n");
					rc = LEDKBD_ERR_ARG;
					goto done;
				}
			} else if (!strcmp(args[i], "--param") && i + 1 < nargs) {
				param = atoi(args[++i]);
				have_param = 1;
			} else if (!strncmp(args[i], "--param=", 8)) {
				param = atoi(args[i] + 8);
				have_param = 1;
			} else {
				fprintf(stderr, "unknown effect option '%s'\n",
					args[i]);
				rc = LEDKBD_ERR_ARG;
				goto done;
			}
		}
		/*
		 * Colour-capable modes default to "custom colour" when the user
		 * passed --color, and to "random" when they did not - matching
		 * how the Windows UI toggles its Random/Custom radio buttons.
		 */
		if (!have_param) {
			switch (mode) {
			case LEDKBD_MODE_BREATH:
			case LEDKBD_MODE_BLINK:
			case LEDKBD_MODE_SCAN_COLOR:
			case LEDKBD_MODE_RANDOM_COLOR:
			case LEDKBD_MODE_WAVE_ADV:
			case LEDKBD_MODE_SNAKE_ADV:
				param = 1;
				break;
			default:
				param = 0;
				break;
			}
		}
		rc = ledkbd_set_effect(&dev, mode, param, r, g, b);
		if (rc == LEDKBD_OK)
			rc = ledkbd_set_brightness(&dev, 4, 2);

	} else if (!strcmp(cmd, "lightbar")) {
		uint8_t data[62];
		unsigned char lcmd;

		if (nargs < 1) {
			fprintf(stderr, "lightbar needs a command byte\n");
			rc = LEDKBD_ERR_ARG;
			goto done;
		}
		lcmd = (unsigned char)strtol(args[0], NULL, 0);
		memset(data, 0, sizeof(data));
		for (int i = 1; i < nargs && i <= 62; i++)
			data[i - 1] = (unsigned char)strtol(args[i], NULL, 0);
		rc = ledkbd_lightbar_init(&dev);
		if (rc == LEDKBD_OK)
			rc = ledkbd_lightbar_set62(&dev, lcmd, data);

	} else {
		usage(stderr);
		rc = LEDKBD_ERR_ARG;
	}

done:
	if (rc != LEDKBD_OK) {
		fprintf(stderr, "ledkbd: %s: %s\n", ledkbd_strerror(rc),
			ledkbd_last_error(&dev));
	} else if (!commit) {
		printf("dry-run: %zu report(s) that WOULD be sent:\n",
		       dev.captured_count);
		if (!quiet)
			ledkbd_dump_captured(&dev, stdout);
		printf("(re-run with --commit to really send them)\n");
	}
	if (dev.fd >= 0)
		close(dev.fd);
	free(args);
	return rc == LEDKBD_OK ? 0 : 1;
}
