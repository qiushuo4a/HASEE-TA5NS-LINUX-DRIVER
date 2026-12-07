/*
 * ledkbd.c - Linux implementation of the Control Center 3.0 keyboard LED
 *            protocol for Hasee / Clevo per-key RGB keyboards.
 *
 * Everything here was reconstructed from the shipped Windows binaries:
 *
 *   perkey_api.dll   SetLEDStatus / GetLedData / InitPerkeyIo
 *   LineLEDAPI.dll   SetLightBarData62 / InitLineLEDIo / GetLedData
 *   LedKeyboardSetting.exe (managed)  -> the command table used by the UI
 *
 * The Windows stack reaches the MCUs through SetupAPI + HidD_SetFeature /
 * HidD_GetFeature.  On Linux the same bytes travel through /dev/hidrawN with
 * HIDIOCSFEATURE / HIDIOCGFEATURE.  For numbered reports the first byte of the
 * buffer is the report id on both platforms, so the buffers are identical.
 *
 * SPDX-License-Identifier: MIT
 */
#define _GNU_SOURCE
#include "ledkbd.h"

#include <dirent.h>
#include <errno.h>
#include <fcntl.h>
#include <stdarg.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <sys/ioctl.h>
#include <sys/stat.h>
#include <unistd.h>

/* ---------------------------------------------------------- hidraw ioctls -- */
#if defined(__has_include)
#  if __has_include(<linux/hidraw.h>)
#    include <linux/hidraw.h>
#    define LEDKBD_HAVE_HIDRAW_H 1
#  endif
#endif

#ifndef LEDKBD_HAVE_HIDRAW_H
#  include <linux/types.h>
#  ifndef HID_MAX_DESCRIPTOR_SIZE
#    define HID_MAX_DESCRIPTOR_SIZE 4096
#  endif
struct hidraw_report_descriptor {
	__u32 size;
	__u8 value[HID_MAX_DESCRIPTOR_SIZE];
};
#  define HIDIOCGRDESCSIZE _IOR('H', 0x01, int)
#  define HIDIOCGRDESC _IOR('H', 0x02, struct hidraw_report_descriptor)
#  define HIDIOCSFEATURE(len) _IOC(_IOC_WRITE | _IOC_READ, 'H', 0x06, len)
#  define HIDIOCGFEATURE(len) _IOC(_IOC_WRITE | _IOC_READ, 'H', 0x07, len)
#endif
#ifndef HID_MAX_DESCRIPTOR_SIZE
#  define HID_MAX_DESCRIPTOR_SIZE 4096
#endif

/* ------------------------------------------------------------------ misc -- */

void ledkbd_dev_init(struct ledkbd_dev *dev)
{
	if (!dev)
		return;
	memset(dev, 0, sizeof(*dev));
	dev->fd = -1;
	dev->vid = LEDKBD_VID;
}

const char *ledkbd_strerror(int rc)
{
	switch (rc) {
	case LEDKBD_OK: return "ok";
	case LEDKBD_ERR_ARG: return "invalid argument";
	case LEDKBD_ERR_NO_DEVICE: return "no matching hidraw device found";
	case LEDKBD_ERR_OPEN: return "cannot open hidraw device";
	case LEDKBD_ERR_IOCTL: return "hidraw ioctl failed";
	case LEDKBD_ERR_NOT_READY: return "device not initialised";
	case LEDKBD_ERR_DESCRIPTOR: return "unusable HID report descriptor";
	case LEDKBD_ERR_BUFFER: return "buffer too small";
	case LEDKBD_ERR_REFUSED: return "hardware access refused (dry-run)";
	default: return "unknown error";
	}
}

const char *ledkbd_last_error(const struct ledkbd_dev *dev)
{
	return (dev && dev->err[0]) ? dev->err : "";
}

static int fail(struct ledkbd_dev *dev, int rc, const char *fmt, ...)
{
	va_list ap;
	if (dev) {
		va_start(ap, fmt);
		vsnprintf(dev->err, sizeof(dev->err), fmt, ap);
		va_end(ap);
	}
	return rc;
}

/* -------------------------------------------------------- report capture -- */

static void capture(struct ledkbd_dev *dev, const uint8_t *data, size_t len,
		    int is_get)
{
	struct ledkbd_report *rec;

	if (dev->captured_count >= LEDKBD_MAX_CAPTURED) {
		dev->captured_dropped++;
		return;
	}
	rec = &dev->captured[dev->captured_count++];
	memset(rec, 0, sizeof(*rec));
	if (len > sizeof(rec->data))
		len = sizeof(rec->data);
	memcpy(rec->data, data, len);
	rec->len = len;
	rec->is_get = is_get;
}

void ledkbd_dump_captured(const struct ledkbd_dev *dev, void *stream)
{
	FILE *f = stream ? (FILE *)stream : stdout;
	size_t i;

	if (!dev->captured_count && !dev->captured_dropped) {
		fprintf(f, "(no reports captured)\n");
		return;
	}
	for (i = 0; i < dev->captured_count; i++) {
		const struct ledkbd_report *r = &dev->captured[i];
		size_t j;
		fprintf(f, "  #%02zu %s len=%2zu :", i, r->is_get ? "GET" : "SET",
			r->len);
		for (j = 0; j < r->len; j++)
			fprintf(f, " %02X", r->data[j]);
		fprintf(f, "\n");
	}
	if (dev->captured_dropped)
		fprintf(f, "  (%zu further reports not captured)\n",
			dev->captured_dropped);
}

/* -------------------------------------------------------- hidraw transport -- */

/* Read HID_ID="0003:0000048D:00008910" out of the sysfs uevent file. */
static int read_hid_id(const char *hidraw_name, int *bus, int *vid, int *pid)
{
	char path[512], line[256];
	FILE *f;
	int found = 0;

	snprintf(path, sizeof(path), "/sys/class/hidraw/%s/device/uevent",
		 hidraw_name);
	f = fopen(path, "r");
	if (!f)
		return -1;
	while (fgets(line, sizeof(line), f)) {
		if (strncmp(line, "HID_ID=", 7) != 0)
			continue;
		if (sscanf(line + 7, "%x:%x:%x", bus, vid, pid) == 3)
			found = 1;
		break;
	}
	fclose(f);
	return found ? 0 : -1;
}

/* Read the HID report descriptor of an open hidraw node. */
static int read_report_descriptor(int fd, uint8_t *buf, size_t bufsz,
				  size_t *out_len)
{
	struct hidraw_report_descriptor rdesc;
	int size = 0;

	memset(&rdesc, 0, sizeof(rdesc));
	if (ioctl(fd, HIDIOCGRDESCSIZE, &size) < 0 || size <= 0)
		return -1;
	if ((size_t)size > sizeof(rdesc.value))
		size = (int)sizeof(rdesc.value);
	rdesc.size = (__u32)size;
	if (ioctl(fd, HIDIOCGRDESC, &rdesc) < 0)
		return -1;
	if ((size_t)size > bufsz)
		size = (int)bufsz;
	memcpy(buf, rdesc.value, (size_t)size);
	*out_len = (size_t)size;
	return 0;
}

/*
 * Walk a HID report descriptor and return the FeatureReportByteLength for one
 * report id, following HID 1.11 section 6.2.2: the length is one byte for the
 * report id (when ids are used) plus the sum of every Feature main item that
 * belongs to that id.
 *
 * Returns -1 when the descriptor does not declare that report id.
 */
int ledkbd_descriptor_feature_len(const uint8_t *d, size_t n, int want_id)
{
	unsigned long bits[256];
	unsigned char have[256];
	size_t i = 0;
	unsigned report_size = 0, report_count = 0;
	int report_id = 0, uses_ids = 0;

	memset(bits, 0, sizeof(bits));
	memset(have, 0, sizeof(have));

	while (i < n) {
		uint8_t b = d[i];
		size_t dsize;
		unsigned value = 0, k;
		int type, tag;

		if (b == 0xFE) { /* long item: skip it */
			if (i + 2 >= n)
				break;
			dsize = d[i + 1];
			i += 3 + dsize;
			continue;
		}
		dsize = (size_t)(b & 0x03);
		if (dsize == 3)
			dsize = 4;
		type = (b >> 2) & 0x03;
		tag = (b >> 4) & 0x0F;
		if (i + 1 + dsize > n)
			break;
		for (k = 0; k < dsize; k++)
			value |= (unsigned)d[i + 1 + k] << (8 * k);

		if (type == 1) { /* global */
			switch (tag) {
			case 7: report_size = value; break;   /* Report Size  */
			case 9: report_count = value; break;  /* Report Count */
			case 8:                               /* Report ID    */
				report_id = (int)(value & 0xFF);
				uses_ids = 1;
				break;
			default: break;
			}
		} else if (type == 0) { /* main */
			if (tag == 11) { /* Feature */
				bits[report_id & 0xFF] +=
					(unsigned long)report_size * report_count;
				have[report_id & 0xFF] = 1;
			}
			/* every main item resets the local state */
		}
		i += 1 + dsize;
	}

	if (!have[want_id & 0xFF])
		return -1;
	/*
	 * FeatureReportByteLength counts the report id byte as well, and Linux
	 * requires us to hand that exact size to HIDIOCSFEATURE.
	 */
	return (int)((bits[want_id & 0xFF] + 7) / 8) + (uses_ids ? 1 : 0);
}

/* Open the first hidraw node that matches vid:pid and (optionally) exposes the
 * requested feature report id. */
static int open_hidraw(struct ledkbd_dev *dev, int want_pid, size_t fallback_len)
{
	DIR *dir;
	struct dirent *de;
	int best_fd = -1;
	char best_path[320] = "";
	size_t best_len = 0;
	long best_dlen = -1;

	dir = opendir("/sys/class/hidraw");
	if (!dir)
		return fail(dev, LEDKBD_ERR_NO_DEVICE,
			    "cannot list /sys/class/hidraw: %s", strerror(errno));

	while ((de = readdir(dir)) != NULL) {
		char devpath[320];
		uint8_t desc[HID_MAX_DESCRIPTOR_SIZE];
		size_t dlen = 0;
		int bus, vid, pid, fd, flen;

		if (strncmp(de->d_name, "hidraw", 6) != 0)
			continue;
		if (read_hid_id(de->d_name, &bus, &vid, &pid) < 0)
			continue;
		if (vid != dev->vid || pid != want_pid)
			continue;

		snprintf(devpath, sizeof(devpath), "/dev/%s", de->d_name);
		fd = open(devpath, O_RDWR | O_CLOEXEC);
		if (fd < 0)
			continue;

		flen = -1;
		if (read_report_descriptor(fd, desc, sizeof(desc), &dlen) == 0)
			flen = ledkbd_descriptor_feature_len(desc, dlen, LEDKBD_REPORT_ID);

		/*
		 * Prefer an interface that really declares feature report 0xCC;
		 * a composite device can expose several vendor collections.
		 */
		if (best_fd < 0 ||
		    (flen > 0 && (best_dlen <= 0 || (size_t)flen > (size_t)best_dlen))) {
			if (best_fd >= 0)
				close(best_fd);
			best_fd = fd;
			snprintf(best_path, sizeof(best_path), "%s", devpath);
			best_len = flen > 0 ? (size_t)flen : fallback_len;
			best_dlen = flen;
		} else {
			close(fd);
		}
	}
	closedir(dir);

	if (best_fd < 0)
		return fail(dev, LEDKBD_ERR_NO_DEVICE,
			    "no hidraw node for %04X:%04X - is the LED controller "
			    "present and is usbhid bound to it?",
			    dev->vid, want_pid);

	dev->fd = best_fd;
	dev->pid = want_pid;
	dev->report_len = best_len;
	dev->descriptor_len = best_dlen > 0 ? (size_t)best_dlen : 0;
	snprintf(dev->hidraw_path, sizeof(dev->hidraw_path), "%s", best_path);
	return LEDKBD_OK;
}

/*
 * Send one feature report.  `data` holds the complete report including the
 * report id, which is what both Windows HidD_SetFeature and the Linux
 * HIDIOCSFEATURE ioctl expect.
 */
static int feature_set(struct ledkbd_dev *dev, const uint8_t *data, size_t len)
{
	/* Dry-run first: no device was opened, but the report is still recorded. */
	if (!dev->commit) {
		capture(dev, data, len, 0);
		return LEDKBD_OK;
	}
	if (dev->fd < 0)
		return fail(dev, LEDKBD_ERR_NOT_READY, "device not open");
	if (ioctl(dev->fd, HIDIOCSFEATURE(len), (void *)data) < 0)
		return fail(dev, LEDKBD_ERR_IOCTL,
			    "HIDIOCSFEATURE(%zu) on %s: %s", len,
			    dev->hidraw_path, strerror(errno));
	capture(dev, data, len, 0);
	return LEDKBD_OK;
}

static int feature_get(struct ledkbd_dev *dev, uint8_t *data, size_t len)
{
	if (!dev->commit) {
		/* Nothing to read back without hardware. */
		memset(data, 0, len);
		capture(dev, data, len, 1);
		return LEDKBD_OK;
	}
	if (dev->fd < 0)
		return fail(dev, LEDKBD_ERR_NOT_READY, "device not open");
	memset(data, 0, len);
	if (ioctl(dev->fd, HIDIOCGFEATURE(len), data) < 0)
		return fail(dev, LEDKBD_ERR_IOCTL,
			    "HIDIOCGFEATURE(%zu) on %s: %s", len,
			    dev->hidraw_path, strerror(errno));
	capture(dev, data, len, 1);
	return LEDKBD_OK;
}

/* ------------------------------------------------------------- per-key API -- */

int ledkbd_perkey_init(struct ledkbd_dev *dev)
{
	/* Dry-run: no hardware needed, just report what would happen. */
	if (!dev->commit) {
		dev->fd = -1;
		dev->pid = LEDKBD_PID_PERKEY;
		dev->report_len = LEDKBD_PERKEY_REPORT_LEN;
		snprintf(dev->hidraw_path, sizeof(dev->hidraw_path),
			 "(dry-run, no device)");
		dev->ready = 1;
		return LEDKBD_OK;
	}
	if (open_hidraw(dev, LEDKBD_PID_PERKEY, LEDKBD_PERKEY_REPORT_LEN) != LEDKBD_OK)
		return LEDKBD_ERR_NO_DEVICE;
	if (dev->report_len < 6)
		return fail(dev, LEDKBD_ERR_DESCRIPTOR,
			    "feature report 0x%02X on %s is only %zu bytes, expected "
			    "at least %d", LEDKBD_REPORT_ID, dev->hidraw_path,
			    dev->report_len, LEDKBD_PERKEY_REPORT_LEN);
	dev->ready = 1;
	return LEDKBD_OK;
}

int ledkbd_perkey_set(struct ledkbd_dev *dev, uint8_t cmd, uint8_t d0,
		      uint8_t d1, uint8_t d2, uint8_t d3)
{
	uint8_t buf[LEDKBD_MAX_REPORT_LEN];
	size_t len;

	if (!dev->ready)
		return fail(dev, LEDKBD_ERR_NOT_READY, "call ledkbd_perkey_init() first");

	len = dev->report_len;
	if (len < 6 || len > sizeof(buf))
		len = LEDKBD_PERKEY_REPORT_LEN;

	memset(buf, 0, sizeof(buf));
	buf[0] = LEDKBD_REPORT_ID;
	buf[1] = cmd;
	buf[2] = d0;
	buf[3] = d1;
	buf[4] = d2;
	buf[5] = d3;
	return feature_set(dev, buf, len);
}

int ledkbd_perkey_get(struct ledkbd_dev *dev, uint8_t cmd, uint8_t type,
		      uint8_t *out, size_t size)
{
	uint8_t buf[LEDKBD_MAX_REPORT_LEN];
	uint8_t tmp[LEDKBD_MAX_REPORT_LEN];
	size_t len, want, n;
	const uint8_t *src;
	int rc;

	if (!dev->ready)
		return fail(dev, LEDKBD_ERR_NOT_READY, "call ledkbd_perkey_init() first");
	if (!out || size == 0 || size > 32)
		return fail(dev, LEDKBD_ERR_ARG, "size must be 1..32");

	/*
	 * The vendor DLL sizes the reply per (cmd, type) pair:
	 *   cmd 0x11, type 1 -> 2 bytes, 2 -> 3, 3 -> 5, 4 -> 3, 5 -> 4
	 *   anything else    -> 32 bytes
	 */
	want = 32;
	if (cmd == 0x11) {
		switch (type) {
		case 1: want = 2; break;
		case 2: want = 3; break;
		case 3: want = 5; break;
		case 4: want = 3; break;
		case 5: want = 4; break;
		default: want = 32; break;
		}
	}

	len = dev->report_len;
	if (len < 3 || len > sizeof(buf))
		len = LEDKBD_PERKEY_REPORT_LEN;

	memset(buf, 0, sizeof(buf));
	buf[0] = LEDKBD_REPORT_ID;
	buf[1] = cmd;
	buf[2] = type;
	rc = feature_set(dev, buf, len);
	if (rc != LEDKBD_OK)
		return rc;

	memset(tmp, 0, sizeof(tmp));
	rc = feature_get(dev, tmp, len);
	if (rc != LEDKBD_OK)
		return rc;

	/* tmp[0] is the report id; the payload starts at tmp[1]. */
	if (want > len - 1)
		want = len - 1;
	n = size < want ? size : want;

	/*
	 * Quirk carried over from GetLedData(): if the first payload byte
	 * echoes the requested sub-command, skip it.
	 */
	src = &tmp[1];
	if (want > 0 && tmp[1] == type)
		src = &tmp[2];

	memcpy(out, src, n);
	return LEDKBD_OK;
}

/* ---------------------------------------------------------- light bar API -- */

int ledkbd_lightbar_init(struct ledkbd_dev *dev)
{
	if (!dev->commit) {
		dev->fd = -1;
		dev->pid = LEDKBD_PID_LIGHTBAR;
		dev->report_len = LEDKBD_LIGHTBAR_REPORT_LEN;
		snprintf(dev->hidraw_path, sizeof(dev->hidraw_path),
			 "(dry-run, no device)");
		dev->ready = 1;
		return LEDKBD_OK;
	}
	if (open_hidraw(dev, LEDKBD_PID_LIGHTBAR, LEDKBD_LIGHTBAR_REPORT_LEN) != LEDKBD_OK)
		return LEDKBD_ERR_NO_DEVICE;
	if (dev->report_len < 3)
		return fail(dev, LEDKBD_ERR_DESCRIPTOR,
			    "feature report 0x%02X on %s is only %zu bytes",
			    LEDKBD_REPORT_ID, dev->hidraw_path, dev->report_len);
	dev->ready = 1;
	return LEDKBD_OK;
}

int ledkbd_lightbar_set62(struct ledkbd_dev *dev, uint8_t cmd,
			  const uint8_t data[62])
{
	uint8_t buf[LEDKBD_MAX_REPORT_LEN];
	size_t len, payload;

	if (!dev->ready)
		return fail(dev, LEDKBD_ERR_NOT_READY,
			    "call ledkbd_lightbar_init() first");

	len = dev->report_len;
	if (len < 3 || len > sizeof(buf))
		len = LEDKBD_LIGHTBAR_REPORT_LEN;

	/* 62 payload bytes on the wire, but never past the real report size. */
	payload = len - 2;
	if (payload > 62)
		payload = 62;

	memset(buf, 0, sizeof(buf));
	buf[0] = LEDKBD_REPORT_ID;
	buf[1] = cmd;
	if (data && payload)
		memcpy(&buf[2], data, payload);
	return feature_set(dev, buf, len);
}

/* ------------------------------------------------------- high level API -- */

int ledkbd_get_info(struct ledkbd_dev *dev, struct ledkbd_info *info)
{
	uint8_t v2[2] = { 0 }, v3[3] = { 0 }, rev[9] = { 0 };
	int rc;

	if (!info)
		return LEDKBD_ERR_ARG;
	memset(info, 0, sizeof(*info));

	/* GetLedData(0x11, 1) -> layout type (high nibble) + language (low) */
	rc = ledkbd_perkey_get(dev, 0x11, 1, v2, sizeof(v2));
	if (rc == LEDKBD_OK) {
		info->layout_language = v2[0] & 0x0F;
		info->layout_type = (v2[0] >> 4) & 0x0F;
	}

	/* GetLedData(0x11, 4) -> two ASCII digits, firmware minor version */
	rc = ledkbd_perkey_get(dev, 0x11, 4, v2, sizeof(v2));
	if (rc == LEDKBD_OK) {
		info->fw_minor[0] = (char)v2[0];
		info->fw_minor[1] = (char)v2[1];
		info->fw_minor[2] = '\0';
		/*
		 * The revision string arrives in three 3-byte chunks (types 5,6,7)
		 * and terminates at a '$' (0x24) pad byte.
		 */
		if (ledkbd_perkey_get(dev, 0x11, 5, v3, 3) == LEDKBD_OK)
			memcpy(&rev[0], v3, 3);
		if (ledkbd_perkey_get(dev, 0x11, 6, v3, 3) == LEDKBD_OK)
			memcpy(&rev[3], v3, 3);
		if (ledkbd_perkey_get(dev, 0x11, 7, v3, 3) == LEDKBD_OK)
			memcpy(&rev[6], v3, 3);
		for (int i = 0; i < 9; i++)
			if (rev[i] == 0x24)
				rev[i] = 0;
		memcpy(info->fw_revision, rev, 9);
		info->fw_revision[9] = '\0';

		info->have_fw = (v2[0] >= '0' && v2[0] <= '9' &&
				 v2[1] >= '0' && v2[1] <= '9');
	}

	/* GetLedData(0x11, 16) bit 0 -> extended effect set supported */
	rc = ledkbd_perkey_get(dev, 0x11, 16, v3, 3);
	if (rc == LEDKBD_OK)
		info->supports_new_effect = (v3[0] & 1) != 0;

	return LEDKBD_OK;
}

/*
 * Command 1: program one key's static colour.
 * Wire: CC 01 <key> <r> <g> <b>
 */
int ledkbd_set_key(struct ledkbd_dev *dev, unsigned char code,
		   unsigned char r, unsigned char g, unsigned char b)
{
	return ledkbd_perkey_set(dev, 0x01, code, r, g, b);
}

/*
 * Command 0 with sub-command 12 clears the whole per-key buffer.
 * The Windows UI calls this before repainting a static all-key picture.
 */
int ledkbd_clear_all(struct ledkbd_dev *dev)
{
	int rc = ledkbd_perkey_set(dev, 0x00, 12, 0, 0, 0);

	/* The vendor code sleeps 100 ms afterwards; keep the same pacing. */
	if (rc == LEDKBD_OK && dev->commit)
		usleep(100 * 1000);
	return rc;
}

int ledkbd_set_all(struct ledkbd_dev *dev, unsigned char r, unsigned char g,
		   unsigned char b)
{
	int rc = ledkbd_clear_all(dev);
	int i;

	if (rc != LEDKBD_OK)
		return rc;
	/*
	 * The vendor UI never uses the exported SetLEDStatusAll(); it paints the
	 * board one key per report, so do the same.  192 covers the six banks the
	 * recovered key map uses (highest observed index is 179).
	 */
	for (i = 0; i < 192; i++) {
		rc = ledkbd_set_key(dev, (unsigned char)i, r, g, b);
		if (rc != LEDKBD_OK)
			return rc;
	}
	return LEDKBD_OK;
}

/*
 * Command 9: enable the LEDs and set brightness + effect speed.
 * The vendor maps UI levels 1..4 onto 2, 4, 6, 10.
 */
int ledkbd_set_brightness(struct ledkbd_dev *dev, int level, int speed)
{
	unsigned char v;

	if (level <= 0)
		return ledkbd_perkey_set(dev, 0x09, 0, 0, 0, 0);

	switch (level) {
	case 1: v = LEDKBD_BRIGHT_L1; break;
	case 2: v = LEDKBD_BRIGHT_L2; break;
	case 3: v = LEDKBD_BRIGHT_L3; break;
	case 4: v = LEDKBD_BRIGHT_L4; break;
	default:
		v = (unsigned char)level; /* allow raw values */
		break;
	}
	return ledkbd_perkey_set(dev, 0x09, v, (unsigned char)speed, 0, 0);
}

/* Command 32: choose which stored effect the firmware plays at boot. */
int ledkbd_set_boot_effect(struct ledkbd_dev *dev, unsigned char value)
{
	return ledkbd_perkey_set(dev, 0x20, value, 0, 0, 0);
}

/*
 * The whole effect table, transcribed from LedKeyboardSetting's PerkeyKB class.
 *
 *   mode 0  wave            -> 00 04
 *   mode 1  breath          -> 0A 00            or 0A AA R G B
 *   mode 2  blink           -> 0B 00            or 0B AA R G B
 *   mode 3  random          -> 00 09
 *   mode 4  scan            -> 00 0A
 *   mode 5  ripple          -> 07 00   (sub-variant lives in ACPI settings)
 *   mode 6  snake           -> 00 0B
 *   mode 7  wave advanced   -> 15 71+i        or 15 A1+(i-8) R G B
 *   mode 8  scan two-colour -> 00 0A          or 17 A1 c1 / 17 A2 c2
 *   mode 9  random colour   -> 00 09          or 18 A1 R G B
 *   mode 10 snake advanced  -> 16 71+i        or 16 A1+(i-4) R G B
 *   mode 11 fn colour       -> 00 0C
 */
int ledkbd_set_effect(struct ledkbd_dev *dev, enum ledkbd_mode mode, int param,
		      unsigned char r, unsigned char g, unsigned char b)
{
	switch (mode) {
	case LEDKBD_MODE_WAVE:
		return ledkbd_perkey_set(dev, 0x00, 0x04, 0, 0, 0);

	case LEDKBD_MODE_BREATH:
		if (param <= 0)
			return ledkbd_perkey_set(dev, 0x0A, 0x00, 0, 0, 0);
		return ledkbd_perkey_set(dev, 0x0A, 0xAA, r, g, b);

	case LEDKBD_MODE_BLINK:
		if (param <= 0)
			return ledkbd_perkey_set(dev, 0x0B, 0x00, 0, 0, 0);
		return ledkbd_perkey_set(dev, 0x0B, 0xAA, r, g, b);

	case LEDKBD_MODE_RANDOM:
		return ledkbd_perkey_set(dev, 0x00, 0x09, 0, 0, 0);

	case LEDKBD_MODE_SCAN:
		return ledkbd_perkey_set(dev, 0x00, 0x0A, 0, 0, 0);

	case LEDKBD_MODE_RIPPLE:
		return ledkbd_perkey_set(dev, 0x07, 0x00, 0, 0, 0);

	case LEDKBD_MODE_SNAKE:
		return ledkbd_perkey_set(dev, 0x00, 0x0B, 0, 0, 0);

	case LEDKBD_MODE_WAVE_ADV:
		if (param < 0 || param > 15)
			return fail(dev, LEDKBD_ERR_ARG, "wave sub-mode 0..15");
		if (param < 8)
			return ledkbd_perkey_set(dev, 0x15,
						 (unsigned char)(0x71 + param),
						 0, 0, 0);
		return ledkbd_perkey_set(dev, 0x15,
					 (unsigned char)(0xA1 + (param - 8)),
					 r, g, b);

	case LEDKBD_MODE_SCAN_COLOR: {
		int rc;
		if (param <= 0)
			return ledkbd_perkey_set(dev, 0x00, 0x0A, 0, 0, 0);
		rc = ledkbd_perkey_set(dev, 0x17, 0xA1, r, g, b);
		if (rc != LEDKBD_OK)
			return rc;
		/* second colour defaults to the first one, like the UI does */
		return ledkbd_perkey_set(dev, 0x17, 0xA2, r, g, b);
	}

	case LEDKBD_MODE_RANDOM_COLOR:
		if (param <= 0)
			return ledkbd_perkey_set(dev, 0x00, 0x09, 0, 0, 0);
		return ledkbd_perkey_set(dev, 0x18, 0xA1, r, g, b);

	case LEDKBD_MODE_SNAKE_ADV:
		if (param < 0 || param > 7)
			return fail(dev, LEDKBD_ERR_ARG, "snake sub-mode 0..7");
		if (param < 4)
			return ledkbd_perkey_set(dev, 0x16,
						 (unsigned char)(0x71 + param),
						 0, 0, 0);
		return ledkbd_perkey_set(dev, 0x16,
					 (unsigned char)(0xA1 + (param - 4)),
					 r, g, b);

	case LEDKBD_MODE_FN_COLOR:
		return ledkbd_perkey_set(dev, 0x00, 0x0C, 0, 0, 0);

	default:
		return fail(dev, LEDKBD_ERR_ARG, "unknown mode %d", (int)mode);
	}
}
