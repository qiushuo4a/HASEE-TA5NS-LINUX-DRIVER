// SPDX-License-Identifier: GPL-2.0
/*
 * perf.c - system performance-mode switching.
 *
 * Two halves, because on Windows this setting is half firmware and half OS:
 *
 *  1. firmware (\_SB.DCHU.SCMD case 0x19, sub command 25)
 *     payload = application mode 0..3; the AML maps it through
 *
 *         Name (APPM, Buffer(4) { 0x02, 0x03, 0x01, 0x00 })
 *
 *     writes EC FBUF = APPM[mode] with FCMD 0xD8, sets CPCM = mode and
 *     raises the BIOS notify (PRM0=0x11) so the firmware re-programs its
 *     thermal / power tables.  This is what actually changes fan behaviour,
 *     PL1/PL2 and the EC thermal policy.
 *
 *  2. OS power policy.  Clevo's Windows build also switches the Windows power
 *     plan / EnergyStar flag / PCIe ASPM state.  On Linux the equivalent knob
 *     is intel_pstate's energy_performance_preference, which we drive here.
 *
 * Reading the current mode back is done with the same EC command the ACPI
 * hotkey handler (_Q5D) uses: FCMD 0xD8, FDAT 0, result in FBUF.  The EC
 * reports its own code which is mapped back through
 *
 *         Name (ECPM, Buffer(4) { 0x03, 0x02, 0x00, 0x01 })
 */
#include <errno.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <sys/stat.h>
#include <sys/types.h>
#include <unistd.h>

#include "clevoctl.h"

static const uint8_t ecpm[4] = ECPM_BYTES;

static const char *const mode_display[] = {
	"quiet",	/* 0 静音 */
	"powersave",	/* 1 省电 */
	"performance",	/* 2 性能 */
	"entertainment",/* 3 娱乐 */
};

const char *perf_mode_name(int mode)
{
	if (mode < 0 || mode > 3)
		return "unknown";
	return mode_display[mode];
}

int perf_mode_parse(const char *s, enum perf_mode *out)
{
	if (!strcmp(s, "quiet") || !strcmp(s, "silent")) {
		*out = PERF_QUIET;
		return 0;
	}
	if (!strcmp(s, "powersave") || !strcmp(s, "powersaving") ||
	    !strcmp(s, "saver")) {
		*out = PERF_POWERSAVE;
		return 0;
	}
	if (!strcmp(s, "performance") || !strcmp(s, "perf") ||
	    !strcmp(s, "turbo")) {
		*out = PERF_PERFORMANCE;
		return 0;
	}
	if (!strcmp(s, "entertainment") || !strcmp(s, "balanced") ||
	    !strcmp(s, "normal")) {
		*out = PERF_ENTERTAINMENT;
		return 0;
	}
	return -1;
}

int perf_set_ec(struct dchu *d, enum perf_mode mode)
{
	if ((int)mode < 0 || (int)mode > 3) {
		fprintf(stderr, "clevoctl: performance mode out of range\n");
		return -EINVAL;
	}
	if (d->dry_run) {
		printf("dry-run: SCMD(perf_mode=%d) APPM=0x%02x\n",
		       (int)mode, (int)(uint8_t[]){ 0x02, 0x03, 0x01, 0x00 }[mode]);
		return 0;
	}
	return dchu_scmd(d, SCMD_PERF_MODE, (uint32_t)mode);
}

int perf_get_ec(struct dchu *d, int *app_mode)
{
	uint8_t o[6];
	int rc = dchu_ec_xact(d, EC_FCMD_PERF_MODE_GET, 0, 0, 0, 0, 0, o);

	if (rc)
		return rc;
	if (d->dry_run) {
		*app_mode = -1;
		return 0;
	}
	/* FBUF holds the EC side code 0..3 */
	if (o[2] > 3) {
		*app_mode = -1;
		return 0;
	}
	*app_mode = ecpm[o[2]];
	return 0;
}

/* ------------------------------------------------------------------ */
/* OS side: intel_pstate energy performance preference                 */
/* ------------------------------------------------------------------ */

static const char *epp_for(enum perf_mode m)
{
	switch (m) {
	case PERF_QUIET:		return "power";
	case PERF_POWERSAVE:		return "power";
	case PERF_PERFORMANCE:		return "performance";
	case PERF_ENTERTAINMENT:
	default:			return "balance_performance";
	}
}

static int write_file(const char *path, const char *text)
{
	FILE *f = fopen(path, "w");
	int rc = 0;

	if (!f)
		return -errno;
	if (fputs(text, f) < 0)
		rc = -EIO;
	if (fclose(f) < 0)
		rc = -EIO;
	return rc;
}

static int read_file(const char *path, char *buf, size_t len)
{
	FILE *f = fopen(path, "r");
	size_t n;

	if (!f)
		return -1;
	n = fread(buf, 1, len - 1, f);
	fclose(f);
	if (!n)
		return -1;
	buf[n] = 0;
	while (n && (buf[n - 1] == '\n' || buf[n - 1] == '\r'))
		buf[--n] = 0;
	return 0;
}

/* ------------------------------------------------------------------ */
/* last-applied mode, purely for display                              */
/* ------------------------------------------------------------------ */

#define STATE_DIR  "/etc/clevoctl"
#define STATE_FILE STATE_DIR "/perf"

int perf_state_save(int mode)
{
	char path[160] = STATE_FILE;
	char text[24];
	enum perf_mode m;

	if (mode < 0 || mode > 3)
		return -1;
	/* store the name so the SysV init script can replay it verbatim */
	snprintf(text, sizeof(text), "%s\n", perf_mode_name(mode));
	if (write_file(path, text) == 0)
		return 0;
	if (mkdir(STATE_DIR, 0755) == 0 || errno == EEXIST)
		return write_file(path, text) == 0 ? 0 : -1;
	(void)m;
	return -1;
}

int perf_state_load(int *mode)
{
	char buf[32];
	enum perf_mode m;
	char *end;
	long v;

	if (read_file(STATE_FILE, buf, sizeof(buf)) < 0)
		return -1;
	if (perf_mode_parse(buf, &m) == 0) {
		*mode = (int)m;
		return 0;
	}
	v = strtol(buf, &end, 0);
	if (end == buf || (*end && *end != '\n'))
		return -1;
	if (v < 0 || v > 3)
		return -1;
	*mode = (int)v;
	return 0;
}

int perf_apply_os(enum perf_mode mode, int verbose)
{
	const char *want = epp_for(mode);
	char path[160], cur[64];
	int cpu, applied = 0, rc = 0;

	for (cpu = 0; cpu < 256; cpu++) {
		snprintf(path, sizeof(path),
			 "/sys/devices/system/cpu/cpu%d/cpufreq/"
			 "energy_performance_preference", cpu);
		if (access(path, W_OK) != 0) {
			if (cpu == 0) {
				if (verbose)
					fprintf(stderr, "clevoctl: no writable "
						"energy_performance_preference "
						"(intel_pstate not active?)\n");
				return -ENOTSUP;
			}
			break;
		}
		if (!read_file(path, cur, sizeof(cur)) && !strcmp(cur, want))
			continue;
		if (write_file(path, want) < 0) {
			rc = -EIO;
			break;
		}
		applied++;
	}
	if (verbose)
		printf("os: energy_performance_preference=%s on %d cpu(s)\n",
		       want, applied);
	return rc;
}
