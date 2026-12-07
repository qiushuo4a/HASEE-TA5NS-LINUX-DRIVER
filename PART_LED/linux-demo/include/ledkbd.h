/*
 * ledkbd.h - Linux userspace control of the Hasee / Clevo "Control Center 3.0"
 *            per-key RGB keyboard and light bar.
 *
 * This is a clean-room reimplementation of the wire protocol used by the
 * vendor's Windows components:
 *
 *   perkey_api.dll   -> per-key keyboard   (USB HID 048D:8910, feature report 0xCC)
 *   LineLEDAPI.dll   -> light bar / line   (USB HID 048D:8297, feature report 0xCC)
 *
 * Both are driven entirely through HID *feature reports*, so on Linux nothing
 * more than /dev/hidraw* and the HIDIOCSFEATURE/HIDIOCGFEATURE ioctls is
 * required.  No kernel module and no ACPI helper are needed.
 *
 * SAFETY: nothing is written to hardware unless ledkbd_open() is called with
 * commit == 1.  In the default dry-run mode every report is captured in the
 * device object and can be printed, which lets you exercise the whole protocol
 * on a machine that does not have this hardware.
 *
 * SPDX-License-Identifier: MIT
 */
#ifndef LEDKBD_H
#define LEDKBD_H

#include <stddef.h>
#include <stdint.h>

/* ---------------------------------------------------------------- errors -- */

enum {
	LEDKBD_OK = 0,
	LEDKBD_ERR_ARG = -1,      /* bad argument from the caller                 */
	LEDKBD_ERR_NO_DEVICE = -2,/* no matching hidraw node found                */
	LEDKBD_ERR_OPEN = -3,     /* open() of the hidraw node failed             */
	LEDKBD_ERR_IOCTL = -4,    /* HIDIOCSFEATURE / HIDIOCGFEATURE failed       */
	LEDKBD_ERR_NOT_READY = -5,/* no device bound / not initialised            */
	LEDKBD_ERR_DESCRIPTOR = -6,/* report descriptor is unusable              */
	LEDKBD_ERR_BUFFER = -7,   /* caller buffer too small                      */
	LEDKBD_ERR_REFUSED = -8,  /* hardware access refused (dry-run)            */
};

/* ------------------------------------------------------------- transports -- */

/* The two ITE devices the vendor stack talks to. */
enum ledkbd_pid {
	LEDKBD_PID_PERKEY = 0x8910,  /* per-key RGB keyboard MCU            */
	LEDKBD_PID_LIGHTBAR = 0x8297,/* edge / light-bar LED controller     */
};

#define LEDKBD_VID 0x048D        /* ITE Tech. Inc.                      */
#define LEDKBD_REPORT_ID 0xCC    /* feature report id used by both MCUs */

/* Hard limits taken from the vendor DLLs; the actual size is read from the
 * HID report descriptor whenever that is possible. */
#define LEDKBD_PERKEY_REPORT_LEN 16   /* perkey_api.dll: HidD_SetFeature(.., 16)  */
#define LEDKBD_LIGHTBAR_REPORT_LEN 64 /* LineLEDAPI.dll: HidD_SetFeature(.., 64)  */
#define LEDKBD_MAX_REPORT_LEN 64
#define LEDKBD_MAX_CAPTURED 64        /* dry-run ring buffer                     */

struct ledkbd_report {
	uint8_t data[LEDKBD_MAX_REPORT_LEN];
	size_t len;
	int is_get;
};

struct ledkbd_dev {
	/* discovery */
	int vid, pid;
	char hidraw_path[320];
	int fd;

	/* negotiated transport */
	size_t report_len;      /* feature report length incl. report id */
	size_t descriptor_len;  /* bytes of report descriptor we parsed  */

	/* mode */
	int commit;             /* 0 = dry-run (never touches hardware)  */
	int ready;              /* init handshake completed              */

	/* dry-run capture */
	struct ledkbd_report captured[LEDKBD_MAX_CAPTURED];
	size_t captured_count;
	size_t captured_dropped;

	/* last error, human readable */
	char err[256];
};

/* ------------------------------------------------------------ per-key API -- */
/* These mirror the exported symbols of perkey_api.dll one to one.            */

/* PerKeyInit        <- InitPerkeyIo()          : find the MCU, open it.      */
int ledkbd_perkey_init(struct ledkbd_dev *dev);

/*
 * PerKeySetLEDStatus <- SetLEDStatus(cmd, d0, d1, d2, d3)
 *
 * Wire format (feature report, 16 bytes total):
 *   [0] = 0xCC   report id
 *   [1] = cmd
 *   [2] = d0
 *   [3] = d1
 *   [4] = d2
 *   [5] = d3
 *   [6..15] = 0
 */
int ledkbd_perkey_set(struct ledkbd_dev *dev, uint8_t cmd, uint8_t d0,
		      uint8_t d1, uint8_t d2, uint8_t d3);

/*
 * PerKeyGetLedData  <- GetLedData(cmd, type, arr, size)
 *
 * Sends {0xCC, cmd, type} and reads the feature report back.  `size` is
 * limited to 1..32 like the vendor DLL.  The vendor code skips a leading
 * echo byte when it equals `type`.
 */
int ledkbd_perkey_get(struct ledkbd_dev *dev, uint8_t cmd, uint8_t type,
		      uint8_t *out, size_t size);

/* ----------------------------------------------------------- light bar API -- */

/* LineInit          <- InitLineLEDIo()                                      */
int ledkbd_lightbar_init(struct ledkbd_dev *dev);

/*
 * LineSetData62     <- SetLightBarData62(cmd, data[62])
 *
 * Wire format (feature report, 64 bytes total):
 *   [0]  = 0xCC  report id
 *   [1]  = cmd
 *   [2..63] = data[0..61]
 */
int ledkbd_lightbar_set62(struct ledkbd_dev *dev, uint8_t cmd,
			  const uint8_t data[62]);

/* -------------------------------------------------------- high level API -- */

/* LED indices are (bank << 5) | column, exactly as the vendor sends them. */
#define LEDKBD_KEY_BANK(k) ((k) >> 5)
#define LEDKBD_KEY_COL(k) ((k) & 0x1F)

/* Brightness levels accepted by cmd 9; the vendor maps 1..4 to 2,4,6,10. */
enum {
	LEDKBD_BRIGHT_OFF = 0,
	LEDKBD_BRIGHT_L1 = 2,
	LEDKBD_BRIGHT_L2 = 4,
	LEDKBD_BRIGHT_L3 = 6,
	LEDKBD_BRIGHT_L4 = 10,
};

/* Effect modes, matching the vendor's KB_Mode enum order. */
enum ledkbd_mode {
	LEDKBD_MODE_WAVE = 0,
	LEDKBD_MODE_BREATH = 1,
	LEDKBD_MODE_BLINK = 2,
	LEDKBD_MODE_RANDOM = 3,
	LEDKBD_MODE_SCAN = 4,
	LEDKBD_MODE_RIPPLE = 5,
	LEDKBD_MODE_SNAKE = 6,
	LEDKBD_MODE_WAVE_ADV = 7,
	LEDKBD_MODE_SCAN_COLOR = 8,
	LEDKBD_MODE_RANDOM_COLOR = 9,
	LEDKBD_MODE_SNAKE_ADV = 10,
	LEDKBD_MODE_FN_COLOR = 11,
};

struct ledkbd_info {
	/* GetLedData(0x11, 0x04) -> 2 ASCII digits, MCU firmware minor version */
	char fw_minor[3];
	/* GetLedData(0x11, 0x05/0x06/0x07) -> 9 ASCII chars, revision string   */
	char fw_revision[10];
	/* GetLedData(0x11, 0x01) -> low nibble language, high nibble layout   */
	int layout_type;
	int layout_language;
	/* GetLedData(0x11, 0x10) bit 0: MCU understands the extended effects   */
	int supports_new_effect;
	int have_fw;      /* fw_minor/fw_revision were readable and plausible   */
};

int ledkbd_get_info(struct ledkbd_dev *dev, struct ledkbd_info *info);

int ledkbd_clear_all(struct ledkbd_dev *dev);
int ledkbd_set_key(struct ledkbd_dev *dev, unsigned char code,
		   unsigned char r, unsigned char g, unsigned char b);
int ledkbd_set_all(struct ledkbd_dev *dev, unsigned char r, unsigned char g,
		   unsigned char b);
int ledkbd_set_brightness(struct ledkbd_dev *dev, int level, int speed);
int ledkbd_set_boot_effect(struct ledkbd_dev *dev, unsigned char value);

int ledkbd_set_effect(struct ledkbd_dev *dev, enum ledkbd_mode mode, int param,
		      unsigned char r, unsigned char g, unsigned char b);

/* ------------------------------------------------------------- utilities -- */

const char *ledkbd_strerror(int rc);
const char *ledkbd_last_error(const struct ledkbd_dev *dev);

/* Print the reports captured during a dry-run session. */
void ledkbd_dump_captured(const struct ledkbd_dev *dev, void *stream);

/* Zeroed device: dry-run, no fd. */
void ledkbd_dev_init(struct ledkbd_dev *dev);

/*
 * Compute FeatureReportByteLength for one report id from a raw HID report
 * descriptor (HID 1.11 6.2.2).  Returns -1 if that report id is not declared.
 * Exposed because the transport sizing depends on it and it is worth testing.
 */
int ledkbd_descriptor_feature_len(const uint8_t *desc, size_t len, int want_id);

#endif /* LEDKBD_H */
