// SPDX-License-Identifier: GPL-2.0
/*
 * fan.c - fan telemetry and fan control.
 *
 * Telemetry comes from PK0C (function index 12), which the firmware fills in
 * \_SB.DCHU.PK0C by reading EC registers directly:
 *
 *   [0x02] word  RPM1        [0x04] word  RPM2        [0x06] word  RPM3
 *   [0x10]       duty  fan1  [0x12]       temp  fan1
 *   [0x13]       duty  fan2  [0x15]       temp  fan2
 *   [0x16]       duty  fan3  [0x18]       temp  fan3
 *
 * Configuration comes from PK0D (13):
 *
 *   [0x0C] fan count         [0x0E] current fan mode (EC code)
 *   [0x10+8n] T1 D1 T2 D2 T3 D3 T4 D4   (fan n curve, degC / 0..255 duty)
 *
 * A custom curve is written with PK0E (14); the EC only accepts the middle
 * two points (T2/D2, T3/D3) plus the three slope helpers R12/R23/R34.
 */
#include <errno.h>
#include <math.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#include "clevoctl.h"

/*
 * The EC stores fan RPM big endian in the two registers the firmware copies
 * into PK0C, while ACPI CreateWordField reads them little endian; the vendor
 * application compensates with  array[3] + (array[2] << 8),  i.e. big endian.
 * Verified on the machine: bytes 03 d8 -> 984 rpm.
 */
static unsigned be16(const uint8_t *p)
{
	return (p[0] << 8) | p[1];
}

int fan_read_state(struct dchu *d, struct fan_state *st)
{
	uint8_t conf[CLEVO_KBD_OUT_MAX];
	uint8_t tele[CLEVO_KBD_OUT_MAX];
	int i, rc;

	memset(st, 0, sizeof(*st));

	rc = dchu_package(d, DCHU_FN_FANCONF, conf);
	if (rc)
		return rc;
	rc = dchu_package(d, DCHU_FN_FANTELEM, tele);
	if (rc)
		return rc;

	st->fan_count = conf[0x0C];
	st->mode_raw = conf[0x0E];
	if (st->fan_count < 0 || st->fan_count > FAN_MAX_FANS)
		st->fan_count = 0;

	for (i = 0; i < FAN_MAX_FANS; i++) {
		const uint8_t *p = &conf[0x10 + 8 * i];

		st->table[i].count = 4;
		st->table[i].t[0] = p[0];
		st->table[i].d[0] = p[1];
		st->table[i].t[1] = p[2];
		st->table[i].d[1] = p[3];
		st->table[i].t[2] = p[4];
		st->table[i].d[2] = p[5];
		st->table[i].t[3] = p[6];
		st->table[i].d[3] = p[7];
	}

	st->tach[0] = be16(&tele[0x02]);
	st->tach[1] = be16(&tele[0x04]);
	st->tach[2] = be16(&tele[0x06]);

	st->duty[0] = tele[0x10];
	st->temp[0] = tele[0x12];
	st->duty[1] = tele[0x13];
	st->temp[1] = tele[0x15];
	st->duty[2] = tele[0x16];
	st->temp[2] = tele[0x18];

	return 0;
}

int fan_set_mode(struct dchu *d, enum fan_mode mode)
{
	if (d->dry_run) {
		printf("dry-run: SCMD(fan_mode=%d)\n", (int)mode);
		return 0;
	}
	return dchu_scmd(d, SCMD_FAN_MODE, (uint32_t)mode);
}

int fan_set_offset(struct dchu *d, unsigned raw_value)
{
	if (raw_value > 255)
		raw_value = 255;
	if (d->dry_run) {
		printf("dry-run: SCMD(fan_offset=%u)\n", raw_value);
		return 0;
	}
	return dchu_scmd(d, SCMD_FAN_OFFSET, raw_value);
}

int fan_table_reset(struct dchu *d)
{
	if (d->dry_run) {
		printf("dry-run: SCMD(fan_table_reset)\n");
		return 0;
	}
	return dchu_scmd(d, SCMD_FAN_TABLE_RESET, 1);
}

int fan_dust_run(struct dchu *d)
{
	if (d->dry_run) {
		printf("dry-run: SCMD(antidust_run)\n");
		return 0;
	}
	return dchu_scmd(d, SCMD_ANTIDUST_RUN, 1);
}

int fan_dust_status(struct dchu *d, int *running)
{
	uint8_t o[6];
	int rc = dchu_ec_xact(d, EC_FCMD_ANTIDUST, 0xA3, 0, 0, 0, 0, o);

	if (rc)
		return rc;
	/* result lands in FBUF after the transaction */
	*running = o[2] ? 1 : 0;
	return 0;
}

/*
 * Slope helper: the EC interpolates duty linearly between the curve points and
 * wants the dy/dT rate of each segment scaled by 16 (duty register units are
 * 0..255, the curve is written in the same units).
 *
 *   R12 = round((D2 - D1) / (T2 - T1) * 16)
 */
static unsigned slope(const struct fan_table *t, int lo, int hi)
{
	int dt = (int)t->t[hi] - (int)t->t[lo];
	int dd = (int)t->d[hi] - (int)t->d[lo];
	double v;

	if (dt <= 0)
		return 0;
	v = (double)dd / (double)dt * 16.0;
	if (v < 0.0)
		v = 0.0;
	if (v > 0xffff)
		v = 0xffff;
	return (unsigned)llround(v);
}

static void put_table(struct fan_table *dst, const struct fan_table *src)
{
	if (src)
		*dst = *src;
}

int fan_write_table(struct dchu *d, const struct fan_state *st,
		    const struct fan_table *cpu, const struct fan_table *gpu,
		    const struct fan_table *fan3)
{
	struct fan_table t[FAN_MAX_FANS];
	uint32_t head;
	uint8_t body[28];
	unsigned r[9];
	int i;

	for (i = 0; i < FAN_MAX_FANS; i++)
		t[i] = st->table[i];
	put_table(&t[0], cpu);
	put_table(&t[1], gpu);
	put_table(&t[2], fan3);

	for (i = 0; i < FAN_MAX_FANS; i++) {
		/* fans the machine does not have keep their all-zero table */
		if (i >= st->fan_count || !t[i].t[1] || !t[i].t[2])
			continue;
		if (t[i].t[1] <= t[i].t[0] || t[i].t[2] <= t[i].t[1]) {
			fprintf(stderr, "clevoctl: fan%d curve temperatures must "
				"increase: T1=%u T2=%u T3=%u\n", i + 1,
				t[i].t[0], t[i].t[1], t[i].t[2]);
			return -EINVAL;
		}
		if (t[i].d[1] < t[i].d[0] || t[i].d[2] < t[i].d[1]) {
			fprintf(stderr, "clevoctl: fan%d curve duty must not "
				"decrease: D1=%u D2=%u D3=%u\n", i + 1,
				t[i].d[0], t[i].d[1], t[i].d[2]);
			return -EINVAL;
		}
	}

	/*
	 * PK0E payload, from the DSDT:
	 *
	 *   [0x00..0x01] unused
	 *   [0x02] F1T2  [0x03] F1D2  [0x04] F1T3  [0x05] F1D3
	 *   [0x06] F2T2  [0x07] F2D2  [0x08] F2T3  [0x09] F2D3
	 *   [0x0a] F3T2  [0x0b] F3D2  [0x0c] F3T3  [0x0d] F3D3
	 *   [0x0e] F1R1  [0x10] F1R2  [0x12] F1R3     (16-bit words)
	 *   [0x14] F2R1  [0x16] F2R2  [0x18] F2R3
	 *   [0x1a] F3R1  [0x1c] F3R2  [0x1e] F3R3
	 *
	 * The transport puts the 32-bit `value` at payload[0], so the first four
	 * bytes are built from it and the tail starts at payload[4].
	 */
	head = ((uint32_t)t[0].t[1] << 16) | ((uint32_t)t[0].d[1] << 24);
	memset(body, 0, sizeof(body));
	body[0] = t[0].t[2];
	body[1] = t[0].d[2];
	body[2] = t[1].t[1];
	body[3] = t[1].d[1];
	body[4] = t[1].t[2];
	body[5] = t[1].d[2];
	body[6] = t[2].t[1];
	body[7] = t[2].d[1];
	body[8] = t[2].t[2];
	body[9] = t[2].d[2];

	for (i = 0; i < FAN_MAX_FANS; i++) {
		r[3 * i + 0] = slope(&t[i], 0, 1);
		r[3 * i + 1] = slope(&t[i], 1, 2);
		r[3 * i + 2] = slope(&t[i], 2, 3);
	}
	for (i = 0; i < 9; i++) {
		body[10 + 2 * i] = r[i] & 0xff;
		body[11 + 2 * i] = (r[i] >> 8) & 0xff;
	}

	if (d->dry_run) {
		printf("dry-run: PK0E payload head=0x%08x body=", head);
		for (i = 0; i < 28; i++)
			printf("%02x", body[i]);
		printf("\n");
		return 0;
	}
	return dchu_call(d, DCHU_FN_FANTABLE, head, body, 28, NULL);
}

/* ------------------------------------------------------------------ */

static const struct {
	int			code;
	const char		*name;
} mode_names[] = {
	{ ECC_AUTO,	"auto"		},
	{ ECC_MAX,	"max"		},
	{ ECC_NORMAL2,	"normal"	},
	{ ECC_MAXQ,	"maxq"		},
	{ ECC_CUSTOM,	"custom"	},
	{ ECC_TURBO,	"turbo"		},
	/* not in the SCMD table: the EC sets this by itself when the system
	 * performance mode is "quiet" (see perf_set_ec) */
	{ 0x80,		"silent"	},
};

const char *fan_mode_name(int raw)
{
	unsigned i;

	for (i = 0; i < sizeof(mode_names) / sizeof(mode_names[0]); i++)
		if (mode_names[i].code == raw)
			return mode_names[i].name;
	return NULL;
}

int fan_mode_parse(const char *s, enum fan_mode *out)
{
	if (!strcmp(s, "auto") || !strcmp(s, "normal")) {
		*out = FAN_AUTO;
		return 0;
	}
	if (!strcmp(s, "max") || !strcmp(s, "full")) {
		*out = FAN_MAX;
		return 0;
	}
	if (!strcmp(s, "maxq") || !strcmp(s, "quiet")) {
		*out = FAN_MAXQ;
		return 0;
	}
	if (!strcmp(s, "custom")) {
		*out = FAN_CUSTOM;
		return 0;
	}
	if (!strcmp(s, "turbo")) {
		*out = FAN_TURBO;
		return 0;
	}
	if (!strcmp(s, "2") || !strcmp(s, "normal2")) {
		*out = FAN_NORMAL2;
		return 0;
	}
	return -1;
}

/*
 * The EC does not store revolutions per minute in RPM1/RPM2/RPM3: it stores a
 * tachometer period counter, so the value goes DOWN as the fan speeds up.
 * Measured on the machine (CPU fan, same thermal load):
 *
 *   duty 89 (35%)  tach 989      duty 93  tach 969    duty 97  tach 927
 *   duty 101       tach 891      duty 103 tach 873    duty 255 tach 414
 *
 * speed is proportional to duty and tach is proportional to 1/speed, so the
 * estimate below uses rpm = K / tach with K = 1e6, which puts a 35% duty fan
 * at ~1011 rpm and a 100% duty fan at ~2415 rpm.  It is a calibration, not a
 * measurement: override it with CLEVOCTL_TACH_K if you have a better anchor.
 */
#define TACH_K_DEFAULT 1000000u

unsigned fan_rpm_estimate(unsigned tach)
{
	const char *env = getenv("CLEVOCTL_TACH_K");
	unsigned long k = TACH_K_DEFAULT;

	if (env && *env) {
		char *end;
		unsigned long v = strtoul(env, &end, 0);

		if (!*end && v > 1000 && v < 100000000ul)
			k = v;
	}
	if (!tach)
		return 0;
	return (unsigned)((k + tach / 2) / tach);
}

void fan_default_duty_percent(uint8_t raw, unsigned *pct)
{
	*pct = ((unsigned)raw * 100u + 127u) / 255u;
}

/* ------------------------------------------------------------------ */
/* raw curve backup / restore (byte exact, so nothing is lost)         */
/* ------------------------------------------------------------------ */

int fan_curve_save(struct dchu *d, const char *path)
{
	struct fan_state st;
	FILE *f;
	int i, j;

	if (fan_read_state(d, &st))
		return -1;
	f = fopen(path, "w");
	if (!f) {
		fprintf(stderr, "clevoctl: cannot write %s\n", path);
		return -1;
	}
	fprintf(f, "# clevoctl fan curve backup (raw EC units)\n");
	fprintf(f, "# fan  T1 D1 T2 D2 T3 D3 T4 D4\n");
	for (i = 0; i < FAN_MAX_FANS; i++) {
		fprintf(f, "fan%d", i + 1);
		for (j = 0; j < 4; j++)
			fprintf(f, " %u %u", st.table[i].t[j], st.table[i].d[j]);
		fprintf(f, "\n");
	}
	fclose(f);
	printf("fan curve saved to %s (mode stays %s)\n", path,
	       fan_mode_name(st.mode_raw) ? fan_mode_name(st.mode_raw) : "?");
	return 0;
}

int fan_curve_load(struct dchu *d, const char *path)
{
	struct fan_state st;
	struct fan_table t[FAN_MAX_FANS];
	char line[256];
	FILE *f;
	int have[FAN_MAX_FANS] = { 0, 0, 0 };
	int i, seen = 0;

	if (fan_read_state(d, &st))
		return -1;
	for (i = 0; i < FAN_MAX_FANS; i++)
		t[i] = st.table[i];

	f = fopen(path, "r");
	if (!f) {
		fprintf(stderr, "clevoctl: cannot read %s\n", path);
		return -1;
	}
	while (fgets(line, sizeof(line), f)) {
		unsigned v[9];
		char name[16];

		if (line[0] == '#' || line[0] == '\n')
			continue;
		if (sscanf(line, "%15s %u %u %u %u %u %u %u %u", name,
			   &v[0], &v[1], &v[2], &v[3], &v[4], &v[5], &v[6],
			   &v[7]) != 9)
			continue;
		if (sscanf(name, "fan%d", &i) != 1 || i < 1 || i > FAN_MAX_FANS)
			continue;
		i--;
		t[i].t[0] = v[0]; t[i].d[0] = v[1];
		t[i].t[1] = v[2]; t[i].d[1] = v[3];
		t[i].t[2] = v[4]; t[i].d[2] = v[5];
		t[i].t[3] = v[6]; t[i].d[3] = v[7];
		have[i] = 1;
		seen++;
	}
	fclose(f);
	if (!seen) {
		fprintf(stderr, "clevoctl: %s holds no fan curve lines\n", path);
		return -1;
	}
	if (fan_write_table(d, &st, have[0] ? &t[0] : NULL,
			    have[1] ? &t[1] : NULL, have[2] ? &t[2] : NULL))
		return -1;
	if (d->dry_run)
		return 0;
	if (fan_set_mode(d, FAN_CUSTOM)) {
		fprintf(stderr, "clevoctl: table written but mode switch failed\n");
		return -1;
	}
	printf("fan curve restored from %s, mode -> custom\n", path);
	return 0;
}
