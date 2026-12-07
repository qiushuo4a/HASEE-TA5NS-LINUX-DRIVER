/* SPDX-License-Identifier: GPL-2.0 */
/*
 * clevoctl - Clevo / Insyde DCHU fan + performance-mode control for Linux.
 *
 * Transport: the generic \_SB.DCHU._DSM tunnel exported by the clevo_kbd
 * kernel module (/dev/clevo_kbd).  Every operation below maps 1:1 onto what
 * ControlCenter 3.0 / FanSpeedSetting / FnKey.exe ask the BIOS to do on
 * Windows; see README.md for the derivation.
 *
 * DSDT facts this file encodes (Insyde BIOS 1.07.11THZX5, Hasee CNH5S):
 *
 *   _DSM(UUID 93f224e4-fbdc-4bbf-add6-db71bdc0afad, rev, FN, Package{Buffer(256)})
 *     FN  1,5,6,8,9,0x0a,0x10,0x12,...  -> GCMD   (read 32-bit value)
 *     FN  0x13,...,0x67,...            -> SCMD   (write, uses low 32 bits)
 *     FN  0x04,0x07,0x0c,0x0d,0x0e,0x11-> CC30   (package mailbox)
 *     FN  0x02                         -> CPKG
 *     FN  0x03                         -> OCWR
 *   The 32-bit command word is payload[0..3], little endian: `ARGS`.
 */
#ifndef CLEVOCTL_H
#define CLEVOCTL_H

#define CLEVOCTL_VERSION "1.0.0"

#include <stdint.h>
#include <stddef.h>

/* ------------------------------------------------------------------ */
/* kernel transport contract (identical to clevo-led/kernel/clevo_kbd.h) */
/* ------------------------------------------------------------------ */

#define CLEVO_KBD_PAYLOAD	256
#define CLEVO_KBD_MAX_EXTRA	252
#define CLEVO_KBD_OUT_MAX	256

struct clevo_kbd_io {
	uint32_t cmd;
	uint32_t value;
	uint16_t extra_len;
	uint8_t  extra[CLEVO_KBD_MAX_EXTRA];
	uint32_t acpi_status;
	uint32_t ret;
	uint32_t out_len;
	uint8_t  out[CLEVO_KBD_OUT_MAX];
};

#define CLEVO_KBD_IOC_MAGIC	'K'
#define CLEVO_KBD_IOC_SEND	_IOWR(CLEVO_KBD_IOC_MAGIC, 1, struct clevo_kbd_io)

/* ------------------------------------------------------------------ */
/* DCHU function indices                                               */
/* ------------------------------------------------------------------ */

#define DCHU_PKG_SYSINFO	4	/* PK04: raw EC transaction mailbox */
#define DCHU_FN_FANTELEM	12	/* PK0C: rpm / duty / temperature */
#define DCHU_FN_FANCONF		13	/* PK0D: fan count, mode, fan curves */
#define DCHU_FN_FANTABLE	14	/* PK0E: write custom fan curve */
#define DCHU_FN_SUPPORT		17	/* PK11: per-machine feature bits */
#define DCHU_FN_CMD		121	/* SCMD with 24-bit sub command */

/* SCMD (121) sub commands, high byte of the 32-bit word */
#define SCMD_FAN_MODE		1
#define SCMD_FAN_OFFSET		14
#define SCMD_PERF_MODE		25	/* 0x19, \_SB.DCHU.SCMD */
#define SCMD_FAN_TABLE_RESET	34
#define SCMD_ANTIDUST_SCHEDULE	40
#define SCMD_ANTIDUST_RUN	41

/* PK04 sub command 1 = single raw EC transaction (FDAT/FBUF/FBF1-3/FCMD) */
#define PK04_EC_XACT		1

/* EC command bytes used by the AML */
#define EC_FCMD_FAN_MODE_GET	0xD7
#define EC_FCMD_PERF_MODE_GET	0xD8
#define EC_FCMD_ANTIDUST	0xB8

/* ------------------------------------------------------------------ */
/* fan mode: application value -> EC code word (\_SB.DCHU.SCMD case 1) */
/* ------------------------------------------------------------------ */

enum fan_mode {
	FAN_AUTO	= 0,
	FAN_MAX		= 1,
	FAN_NORMAL2	= 2,
	FAN_MAXQ	= 5,
	FAN_CUSTOM	= 6,
	FAN_TURBO	= 7,
};

/* EC side code written to FDAT for the matching application value */
#define ECC_AUTO	0x02
#define ECC_MAX		0x10
#define ECC_NORMAL2	0x08
#define ECC_MAXQ	0x01
#define ECC_CUSTOM	0x04
#define ECC_TURBO	0x40
#define ECC_SILENT	0x80	/* EC only: seen while system perf mode = quiet */

/* ------------------------------------------------------------------ */
/* performance mode (\_SB.DCHU.SCMD case 0x19, APPM index)             */
/* ------------------------------------------------------------------ */

enum perf_mode {
	PERF_QUIET	= 0,	/* 静音   APPM -> 0x02 */
	PERF_POWERSAVE	= 1,	/* 省电   APPM -> 0x03 */
	PERF_PERFORMANCE = 2,	/* 性能   APPM -> 0x01 */
	PERF_ENTERTAINMENT = 3,	/* 娱乐   APPM -> 0x00 */
};

/* ECPM: EC code -> application mode (from DSDT Name (ECPM, Buffer(4))) */
#define ECPM_BYTES { 0x03, 0x02, 0x00, 0x01 }

/* ------------------------------------------------------------------ */
/* transport                                                          */
/* ------------------------------------------------------------------ */

struct dchu {
	int fd;
	int dry_run;
};

int  dchu_open(struct dchu *d, const char *path, int dry_run);
void dchu_close(struct dchu *d);

/* Low level: send a 32-bit command word (+optional payload tail). */
int dchu_call(struct dchu *d, uint32_t fn, uint32_t value,
	      const uint8_t *extra, unsigned extra_len,
	      struct clevo_kbd_io *out);

/* Read a 256-byte package from PK0C/PK0D/PK11. */
int dchu_package(struct dchu *d, uint32_t fn, uint8_t out[CLEVO_KBD_OUT_MAX]);
/* Read a 32-bit integer through GCMD. */
int dchu_get_int(struct dchu *d, uint32_t fn, uint32_t *value);
/* SCMD: 24-bit argument plus 8-bit sub command. */
int dchu_scmd(struct dchu *d, unsigned sub, uint32_t arg);
/* PK04 sub 1: one EC transaction, returns the six EC registers. */
int dchu_ec_xact(struct dchu *d, uint8_t fcmd, uint8_t fdat, uint8_t fbuf,
		 uint8_t fbf1, uint8_t fbf2, uint8_t fbf3, uint8_t out6[6]);

/* ------------------------------------------------------------------ */
/* fan                                                                */
/* ------------------------------------------------------------------ */

#define FAN_MAX_FANS	3

struct fan_table {		/* one fan's 4-point curve, raw EC units */
	int count;		/* number of points (4) */
	uint8_t t[4];		/* temperature, degrees C */
	uint8_t d[4];		/* duty, 0..255 */
};

struct fan_state {
	int			fan_count;
	int			mode_raw;	/* EC code as read back */
	struct fan_table	table[FAN_MAX_FANS];
	unsigned		tach[FAN_MAX_FANS];	/* raw EC period counter */
	uint8_t			duty[FAN_MAX_FANS];	/* 0..255 */
	uint8_t			temp[FAN_MAX_FANS];	/* degC */
};

int  fan_read_state(struct dchu *d, struct fan_state *st);
int  fan_set_mode(struct dchu *d, enum fan_mode mode);
int  fan_set_offset(struct dchu *d, unsigned raw_value);
int  fan_write_table(struct dchu *d, const struct fan_state *st,
		     const struct fan_table *cpu, const struct fan_table *gpu,
		     const struct fan_table *fan3);
int  fan_table_reset(struct dchu *d);
int  fan_dust_run(struct dchu *d);
int  fan_dust_status(struct dchu *d, int *running);

/* byte-exact raw curve backup / restore */
int  fan_curve_save(struct dchu *d, const char *path);
int  fan_curve_load(struct dchu *d, const char *path);

const char *fan_mode_name(int ec_raw_or_app);
int  fan_mode_parse(const char *s, enum fan_mode *out);
void fan_default_duty_percent(uint8_t raw, unsigned *pct);
unsigned fan_rpm_estimate(unsigned tach);

/* ------------------------------------------------------------------ */
/* performance                                                        */
/* ------------------------------------------------------------------ */

int  perf_set_ec(struct dchu *d, enum perf_mode mode);
int  perf_get_ec(struct dchu *d, int *app_mode);
int  perf_apply_os(enum perf_mode mode, int verbose);
const char *perf_mode_name(int mode);
int  perf_mode_parse(const char *s, enum perf_mode *out);

/* persistence of the last applied mode (display only) */
int  perf_state_load(int *mode);
int  perf_state_save(int mode);

#endif /* CLEVOCTL_H */
