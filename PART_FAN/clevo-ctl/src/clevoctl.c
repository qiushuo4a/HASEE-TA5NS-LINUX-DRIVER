// SPDX-License-Identifier: GPL-2.0
/*
 * clevoctl.c - command line front end.
 */
#include <ctype.h>
#include <errno.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <time.h>
#include <unistd.h>

#include "clevoctl.h"

#define DEFAULT_DEV "/dev/clevo_kbd"

static const char *dev_path = DEFAULT_DEV;
static int dry_run;

static void usage(FILE *f)
{
	fprintf(f,
"usage: clevoctl [options] <command>\n"
"\n"
"options:\n"
"  -d PATH        transport device (default " DEFAULT_DEV ")\n"
"  -n, --dry-run  print what would be written, change nothing\n"
"  -h, --help     this text\n"
"\n"
"fan:\n"
"  fan status                 转速 / 占空比 / 温度 / 当前模式 / 风扇曲线\n"
"  fan monitor [MS]           持续刷新（默认 1000 ms，Ctrl-C 退出）\n"
"  fan mode auto|max|maxq|custom|turbo\n"
"                             风扇工作模式（auto=EC 自动曲线, max=满速,\n"
"                             maxq=最安静, custom=用 fan curve 的表,\n"
"                             turbo=强冷）\n"
"  fan offset PERCENT         全曲线占空比偏置 0..100（0=不偏置）\n"
"  fan curve                  显示当前曲线\n"
"  fan curve save FILE        把当前曲线按原始字节备份到文件\n"
"  fan curve load FILE        从备份文件恢复曲线（并切 custom）\n"
"  fan curve set [--cpu T:D,T:D] [--gpu T:D,T:D]\n"
"                             设置自定义曲线（温度:占空比百分比），\n"
"                             写入后自动切到 custom 模式\n"
"  fan reset                  恢复出厂风扇表（EC 默认）\n"
"  fan dust [run|status]      风扇除尘（满速反转若干秒）\n"
"\n"
"perf:\n"
"  perf                       显示当前性能模式（固件侧 + OS 侧）\n"
"  perf quiet|powersave|performance|entertainment\n"
"                             切换系统性能调度模式（固件 + intel_pstate EPP）\n"
"                             --no-os  只改固件，不动 EPP\n"
"\n"
"boot / 开机重放（SysV、systemd 都适用）:\n"
"  apply                      按 /etc/clevoctl/{perf,curve,fanmode} 重放设置\n"
"  boot enable|disable|status 管理 /etc/rc.local 挂钩（无 update-rc.d 时用）\n"
"\n"
"misc:\n"
"  info                       机器 / 风扇 / 支持特性概览\n"
"  dump                       原始 PK0C / PK0D / PK11 十六进制\n"
"  raw FN [VALUE]             直接发一条 _DSM 调用（逃生口）\n");
}

/* ------------------------------------------------------------------ */

static void print_curve(int idx, const struct fan_table *t)
{
	unsigned p1, p2, p3, p4;
	static const char *const names[FAN_MAX_FANS] = { "CPU", "GPU", "FAN3" };

	fan_default_duty_percent(t->d[0], &p1);
	fan_default_duty_percent(t->d[1], &p2);
	fan_default_duty_percent(t->d[2], &p3);
	fan_default_duty_percent(t->d[3], &p4);
	printf("  %-4s  %3u°C->%3u%%   %3u°C->%3u%%   %3u°C->%3u%%   %3u°C->%3u%%\n",
	       names[idx], t->t[0], p1, t->t[1], p2, t->t[2], p3, t->t[3], p4);
}

static int cmd_fan_status(struct dchu *d)
{
	struct fan_state st;
	const char *mname;
	unsigned pct;
	int i, rc = fan_read_state(d, &st);

	if (rc) {
		fprintf(stderr, "clevoctl: cannot read fan state (%d)\n", rc);
		return 1;
	}
	mname = fan_mode_name(st.mode_raw);
	printf("fans: %d   mode: %s (raw 0x%02x)\n",
	       st.fan_count, mname ? mname : "?", st.mode_raw);
	printf("  %-4s %6s %6s %6s %7s\n", "", "duty", "temp", "tach", "rpm~");
	for (i = 0; i < st.fan_count && i < FAN_MAX_FANS; i++) {
		static const char *const n[FAN_MAX_FANS] = { "CPU", "GPU", "F3" };

		fan_default_duty_percent(st.duty[i], &pct);
		printf("  %-4s %5u%% %5u°C %6u %7u\n", n[i], pct, st.temp[i],
		       st.tach[i], fan_rpm_estimate(st.tach[i]));
	}
	printf("curve:\n");
	for (i = 0; i < st.fan_count && i < FAN_MAX_FANS; i++)
		print_curve(i, &st.table[i]);
	return 0;
}

static int cmd_fan_monitor(struct dchu *d, int interval_ms)
{
	struct fan_state st;
	unsigned pct;
	int i;

	for (;;) {
		if (fan_read_state(d, &st)) {
			fprintf(stderr, "clevoctl: read failed\n");
			return 1;
		}
		printf("\033[H\033[2J");
		printf("clevoctl fan monitor   (Ctrl-C to stop)\n\n");
		printf("  mode: %s (raw 0x%02x)\n\n",
		       fan_mode_name(st.mode_raw) ? fan_mode_name(st.mode_raw) : "?",
		       st.mode_raw);
		for (i = 0; i < st.fan_count && i < FAN_MAX_FANS; i++) {
			static const char *const n[FAN_MAX_FANS] = { "CPU", "GPU", "F3" };

			fan_default_duty_percent(st.duty[i], &pct);
			printf("  %-3s duty %3u%%  %3u°C  rpm~%5u\n",
			       n[i], pct, st.temp[i],
			       fan_rpm_estimate(st.tach[i]));
		}
		fflush(stdout);
		usleep((useconds_t)interval_ms * 1000);
	}
}

static int cmd_fan_mode(struct dchu *d, const char *name)
{
	enum fan_mode m;
	struct fan_state st;

	if (fan_mode_parse(name, &m)) {
		fprintf(stderr, "clevoctl: unknown fan mode '%s'\n", name);
		return 2;
	}
	if (fan_set_mode(d, m)) {
		fprintf(stderr, "clevoctl: set fan mode failed\n");
		return 1;
	}
	if (!dry_run && !fan_read_state(d, &st))
		printf("fan mode -> %s (raw 0x%02x)\n", name, st.mode_raw);
	return 0;
}

static int cmd_fan_offset(struct dchu *d, const char *arg)
{
	unsigned percent, raw;
	char *end;

	percent = (unsigned)strtoul(arg, &end, 0);
	if (*end || percent > 100) {
		fprintf(stderr, "clevoctl: offset takes 0..100 (percent)\n");
		return 2;
	}
	raw = (percent * 255u + 50u) / 100u;
	if (fan_set_offset(d, raw)) {
		fprintf(stderr, "clevoctl: set fan offset failed\n");
		return 1;
	}
	if (!dry_run)
		printf("fan offset -> %u%% (EC raw %u)\n", percent, raw);
	return 0;
}

/* parse "55:45,75:85" into T:D pairs, duty in percent */
static int parse_curve(const char *s, struct fan_table *base, struct fan_table *out)
{
	char buf[128];
	char *tok, *save = NULL;
	int n = 0;

	*out = *base;
	snprintf(buf, sizeof(buf), "%s", s);
	for (tok = strtok_r(buf, ",", &save); tok; tok = strtok_r(NULL, ",", &save)) {
		unsigned t, d;
		char *e;

		if (n >= 2) {
			fprintf(stderr, "clevoctl: at most two points (T:D,T:D)\n");
			return -1;
		}
		t = (unsigned)strtoul(tok, &e, 0);
		if (*e != ':') {
			fprintf(stderr, "clevoctl: bad point '%s', want T:D\n", tok);
			return -1;
		}
		d = (unsigned)strtoul(e + 1, &e, 0);
		if (*e || t == 0 || t > 100 || d > 100) {
			fprintf(stderr, "clevoctl: point out of range '%s'\n", tok);
			return -1;
		}
		out->t[1 + n] = (uint8_t)t;
		out->d[1 + n] = (uint8_t)((d * 255u + 50u) / 100u);
		n++;
	}
	if (!n) {
		fprintf(stderr, "clevoctl: empty curve\n");
		return -1;
	}
	return 0;
}

static int cmd_fan_curve_set(struct dchu *d, const char *cpu, const char *gpu)
{
	struct fan_state st;
	struct fan_table ct, gt;

	if (fan_read_state(d, &st)) {
		fprintf(stderr, "clevoctl: cannot read current fan table\n");
		return 1;
	}
	ct = st.table[0];
	gt = st.table[1];

	if (cpu && parse_curve(cpu, &st.table[0], &ct))
		return 2;
	if (gpu && parse_curve(gpu, &st.table[1], &gt))
		return 2;

	if (fan_write_table(d, &st, cpu ? &ct : NULL, gpu ? &gt : NULL, NULL)) {
		fprintf(stderr, "clevoctl: writing fan table failed\n");
		return 1;
	}
	if (dry_run) {
		printf("dry-run: would also set fan mode custom\n");
		return 0;
	}
	if (fan_set_mode(d, FAN_CUSTOM)) {
		fprintf(stderr, "clevoctl: curve written but mode switch failed\n");
		return 1;
	}
	printf("custom curve applied, fan mode -> custom\n");
	if (!fan_read_state(d, &st))
		for (int i = 0; i < st.fan_count && i < FAN_MAX_FANS; i++)
			print_curve(i, &st.table[i]);
	return 0;
}

static int cmd_fan_dust(struct dchu *d, const char *sub)
{
	int running;

	if (!sub || !strcmp(sub, "status")) {
		if (fan_dust_status(d, &running))
			return 1;
		printf("dust removal: %s\n", running ? "running" : "idle");
		return 0;
	}
	if (!strcmp(sub, "run")) {
		if (fan_dust_run(d))
			return 1;
		if (!dry_run)
			printf("dust removal started (EC controls duration)\n");
		return 0;
	}
	fprintf(stderr, "clevoctl: fan dust takes 'run' or 'status'\n");
	return 2;
}

/* ------------------------------------------------------------------ */

static int cmd_perf(struct dchu *d, int argc, char **argv)
{
	int ec_mode = -1, saved = -1, os = 1;
	enum perf_mode want;
	int i;

	if (argc == 0) {
		perf_get_ec(d, &ec_mode);
		if (ec_mode >= 0)
			printf("firmware: %s (APPM path)\n", perf_mode_name(ec_mode));
		else
			printf("firmware: unavailable\n");
		if (!perf_state_load(&saved))
			printf("last set: %s\n", perf_mode_name(saved));
		return 0;
	}
	for (i = 0; i < argc; i++) {
		if (!strcmp(argv[i], "--no-os"))
			os = 0;
		else if (perf_mode_parse(argv[i], &want) == 0)
			break;
		else {
			fprintf(stderr, "clevoctl: unknown perf mode '%s'\n", argv[i]);
			return 2;
		}
	}
	if (i == argc) {
		fprintf(stderr, "clevoctl: no mode given\n");
		return 2;
	}

	if (perf_set_ec(d, want)) {
		fprintf(stderr, "clevoctl: firmware rejected the mode\n");
		return 1;
	}
	if (!dry_run) {
		perf_state_save((int)want);
		printf("performance mode -> %s\n", perf_mode_name((int)want));
	}
	if (os)
		perf_apply_os(want, 1);
	return 0;
}

/* ------------------------------------------------------------------ */
/* apply: replay /etc/clevoctl config (used by rc.local, init.d, systemd) */
/* ------------------------------------------------------------------ */

#define CONF_DIR "/etc/clevoctl"

static int read_conf(const char *name, char *buf, size_t len)
{
	char path[128];
	FILE *f;

	snprintf(path, sizeof(path), CONF_DIR "/%s", name);
	f = fopen(path, "r");
	if (!f)
		return -1;
	if (!fgets(buf, (int)len, f)) {
		fclose(f);
		return -1;
	}
	fclose(f);
	buf[strcspn(buf, "\r\n")] = 0;
	return 0;
}

static int cmd_apply(struct dchu *d)
{
	char buf[64];
	struct fan_state st;
	enum perf_mode pm;
	enum fan_mode fm;
	int did = 0;

	if (d->fd < 0 && !d->dry_run) {
		/* try to bring the transport up ourselves */
		if (system("modprobe clevo_kbd 2>/dev/null") != 0)
			fprintf(stderr, "clevoctl: modprobe clevo_kbd failed\n");
		if (dchu_open(d, dev_path, 0))
			return 1;
	}

	if (!read_conf("perf", buf, sizeof(buf))) {
		if (perf_mode_parse(buf, &pm) == 0) {
			if (perf_set_ec(d, pm) == 0) {
				printf("perf   -> %s\n", perf_mode_name((int)pm));
				did++;
			}
		} else {
			fprintf(stderr, "clevoctl: %s/perf holds '%s'\n",
				CONF_DIR, buf);
		}
	}

	if (!read_conf("curve", buf, sizeof(buf))) {
		char path[128];

		snprintf(path, sizeof(path), CONF_DIR "/curve");
		if (fan_curve_load(d, path) == 0) {
			printf("curve  -> %s\n", path);
			did++;
		}
	}

	if (!read_conf("fanmode", buf, sizeof(buf))) {
		if (fan_mode_parse(buf, &fm) == 0) {
			if (fan_set_mode(d, fm) == 0) {
				printf("fanmode-> %s\n", buf);
				did++;
			}
			if (fm == FAN_CUSTOM)
				fprintf(stderr,
					"clevoctl: warning: custom fan mode has been "
					"observed to ramp the fan without bound on "
					"CNH5S; 'auto' is the safe choice\n");
		} else {
			fprintf(stderr, "clevoctl: %s/fanmode holds '%s'\n",
				CONF_DIR, buf);
		}
	} else if (!d->dry_run && fan_set_mode(d, FAN_AUTO) == 0) {
		/* no fanmode file: never leave the EC in a self-ramping mode */
		printf("fanmode-> auto (default, no %s/fanmode)\n", CONF_DIR);
		did++;
	}

	if (!did)
		printf("nothing to apply (%s/{perf,curve,fanmode} absent)\n",
		       CONF_DIR);
	(void)st;
	return 0;
}

/* ------------------------------------------------------------------ */
/* boot: manage the rc.local hook on systems without update-rc.d      */
/* ------------------------------------------------------------------ */

#define RCLOCAL "/etc/rc.local"
#define RC_BEGIN "# BEGIN clevoctl"
#define RC_END   "# END clevoctl"
#define RC_LINE  "/usr/bin/clevoctl apply >/dev/null 2>&1 || true"

static int cmd_boot(int argc, char **argv)
{
	const char *action = argc ? argv[0] : "status";
	FILE *f = fopen(RCLOCAL, "r");
	char **lines = NULL;
	int n = 0, cap = 0, i, in = 0;
	int found_in = 0;

	if (!strcmp(action, "status")) {
		if (!f) {
			printf("%s: missing\n", RCLOCAL);
			return 0;
		}
		while (!feof(f)) {
			char b[512];

			if (!fgets(b, sizeof(b), f))
				break;
			if (strstr(b, RC_BEGIN))
				found_in = 1;
		}
		fclose(f);
		printf("rc.local hook: %s\n", found_in ? "enabled" : "disabled");
		return 0;
	}
	if (strcmp(action, "enable") && strcmp(action, "disable")) {
		fprintf(stderr, "clevoctl: boot takes enable|disable|status\n");
		return 2;
	}
	if (!f) {
		fprintf(stderr, "clevoctl: %s missing (create it first)\n", RCLOCAL);
		return 1;
	}
	while (!feof(f)) {
		char b[512];

		if (!fgets(b, sizeof(b), f))
			break;
		if (n == cap) {
			cap = cap ? cap * 2 : 64;
			lines = realloc(lines, cap * sizeof(*lines));
			if (!lines) {
				fclose(f);
				return 1;
			}
		}
		lines[n] = strdup(b);
		if (strstr(b, RC_BEGIN))
			found_in = 1;
		n++;
	}
	fclose(f);

	f = fopen(RCLOCAL, "w");
	if (!f) {
		fprintf(stderr, "clevoctl: cannot write %s\n", RCLOCAL);
		return 1;
	}
	for (i = 0; i < n; i++) {
		if (!strcmp(action, "disable") && strstr(lines[i], RC_BEGIN))
			in = 1;
		if (in) {
			if (strstr(lines[i], RC_END))
				in = 0;
			free(lines[i]);
			continue;
		}
		if (!strcmp(action, "enable") && !found_in &&
		    !strncmp(lines[i], "exit 0", 6)) {
			fprintf(f, RC_BEGIN " (managed by clevoctl)\n%s\n%s\n",
				RC_LINE, RC_END);
			found_in = 1;
		}
		fputs(lines[i], f);
		free(lines[i]);
	}
	if (!strcmp(action, "enable") && !found_in)
		fprintf(f, "\n" RC_BEGIN " (managed by clevoctl)\n%s\n%s\n",
			RC_LINE, RC_END);
	fclose(f);
	free(lines);

	if (!strcmp(action, "enable")) {
		printf("%s hook enabled\n", RCLOCAL);
		printf("config lives in %s/{perf,curve,fanmode}\n", CONF_DIR);
	} else {
		printf("%s hook removed\n", RCLOCAL);
	}
	return 0;
}

static void hexdump(const char *label, const uint8_t *b, unsigned len)
{
	unsigned i, j;

	printf("%s\n", label);
	for (i = 0; i < len; i += 16) {
		printf("  %04x:", i);
		for (j = 0; j < 16 && i + j < len; j++)
			printf(" %02x", b[i + j]);
		printf("\n");
	}
}

static int cmd_info(struct dchu *d)
{
	struct fan_state st;
	uint32_t v;
	int i;

	if (!fan_read_state(d, &st)) {
		printf("fans           : %d\n", st.fan_count);
		printf("fan mode       : %s (raw 0x%02x)\n",
		       fan_mode_name(st.mode_raw) ? fan_mode_name(st.mode_raw) : "?",
		       st.mode_raw);
		for (i = 0; i < st.fan_count && i < FAN_MAX_FANS; i++)
			printf("fan%d           : %5u rpm~ %3u°C\n", i + 1,
			       fan_rpm_estimate(st.tach[i]), st.temp[i]);
	}
	if (!dchu_get_int(d, 0x10, &v))
		printf("GCMD 0x10      : 0x%08x\n", v);
	if (!dchu_get_int(d, 0x60, &v))
		printf("GCMD 0x60      : 0x%08x\n", v);
	if (!dchu_get_int(d, 0x63, &v))
		printf("GCMD 0x63      : 0x%08x\n", v);
	return 0;
}

static int cmd_dump(struct dchu *d)
{
	uint8_t b[CLEVO_KBD_OUT_MAX];

	if (!dchu_package(d, DCHU_FN_FANTELEM, b))
		hexdump("PK0C fan telemetry (fn 12)", b, 0x20);
	if (!dchu_package(d, DCHU_FN_FANCONF, b))
		hexdump("PK0D fan/keyboard config (fn 13)", b, 0x30);
	if (!dchu_package(d, DCHU_FN_SUPPORT, b))
		hexdump("PK11 feature support (fn 17)", b, 0x20);
	return 0;
}

static int cmd_raw(struct dchu *d, int argc, char **argv)
{
	struct clevo_kbd_io r;
	uint32_t fn, value = 0;
	int rc;

	if (argc < 1) {
		fprintf(stderr, "clevoctl: raw FN [VALUE]\n");
		return 2;
	}
	fn = (uint32_t)strtoul(argv[0], NULL, 0);
	if (argc > 1)
		value = (uint32_t)strtoul(argv[1], NULL, 0);
	if (d->dry_run) {
		printf("dry-run: _DSM(%u, 0x%08x)\n", fn, value);
		return 0;
	}
	rc = dchu_call(d, fn, value, NULL, 0, &r);
	if (rc) {
		fprintf(stderr, "clevoctl: ioctl failed (%d)\n", rc);
		return 1;
	}
	printf("acpi_status=0x%x ret=0x%08x out_len=%u\n",
	       r.acpi_status, r.ret, r.out_len);
	if (r.out_len)
		hexdump("out:", r.out, r.out_len < 64 ? r.out_len : 64);
	return 0;
}

/* ------------------------------------------------------------------ */

int main(int argc, char **argv)
{
	struct dchu d;
	const char *cmd;
	int rc = 0, i = 1;

	while (i < argc && argv[i][0] == '-') {
		if (!strcmp(argv[i], "-d") && i + 1 < argc) {
			dev_path = argv[++i];
		} else if (!strcmp(argv[i], "-n") || !strcmp(argv[i], "--dry-run")) {
			dry_run = 1;
		} else if (!strcmp(argv[i], "-h") || !strcmp(argv[i], "--help")) {
			usage(stdout);
			return 0;
		} else {
			fprintf(stderr, "clevoctl: bad option '%s'\n", argv[i]);
			usage(stderr);
			return 2;
		}
		i++;
	}
	if (i >= argc) {
		usage(stderr);
		return 2;
	}
	cmd = argv[i++];

	if (dchu_open(&d, dev_path, dry_run))
		return 1;

	if (!strcmp(cmd, "info")) {
		rc = cmd_info(&d);
	} else if (!strcmp(cmd, "dump")) {
		rc = cmd_dump(&d);
	} else if (!strcmp(cmd, "raw")) {
		rc = cmd_raw(&d, argc - i, argv + i);
	} else if (!strcmp(cmd, "fan")) {
		const char *sub = i < argc ? argv[i++] : "status";

		if (!strcmp(sub, "status"))
			rc = cmd_fan_status(&d);
		else if (!strcmp(sub, "monitor"))
			rc = cmd_fan_monitor(&d, i < argc ? atoi(argv[i]) : 1000);
		else if (!strcmp(sub, "mode"))
			rc = i < argc ? cmd_fan_mode(&d, argv[i]) : (usage(stderr), 2);
		else if (!strcmp(sub, "offset"))
			rc = i < argc ? cmd_fan_offset(&d, argv[i]) : (usage(stderr), 2);
		else if (!strcmp(sub, "curve")) {
			if (i < argc && !strcmp(argv[i], "save")) {
				rc = i + 1 < argc
				     ? (fan_curve_save(&d, argv[i + 1]) ? 1 : 0)
				     : (usage(stderr), 2);
			} else if (i < argc && !strcmp(argv[i], "load")) {
				rc = i + 1 < argc
				     ? (fan_curve_load(&d, argv[i + 1]) ? 1 : 0)
				     : (usage(stderr), 2);
			} else if (i < argc && !strcmp(argv[i], "set")) {
				const char *cpu = NULL, *gpu = NULL;

				i++;
				while (i < argc) {
					if (!strcmp(argv[i], "--cpu") && i + 1 < argc)
						cpu = argv[++i];
					else if (!strcmp(argv[i], "--gpu") && i + 1 < argc)
						gpu = argv[++i];
					else {
						fprintf(stderr, "clevoctl: bad curve option '%s'\n",
							argv[i]);
						rc = 2;
						goto out;
					}
					i++;
				}
				rc = cmd_fan_curve_set(&d, cpu, gpu);
			} else {
				rc = cmd_fan_status(&d);
			}
		} else if (!strcmp(sub, "reset")) {
			rc = fan_table_reset(&d) ? 1 : 0;
			if (!rc && !dry_run)
				printf("fan table restored to firmware default\n");
		} else if (!strcmp(sub, "dust")) {
			rc = cmd_fan_dust(&d, i < argc ? argv[i] : NULL);
		} else {
			fprintf(stderr, "clevoctl: unknown fan sub command '%s'\n", sub);
			rc = 2;
		}
	} else if (!strcmp(cmd, "perf")) {
		rc = cmd_perf(&d, argc - i, argv + i);
	} else if (!strcmp(cmd, "apply")) {
		rc = cmd_apply(&d);
	} else if (!strcmp(cmd, "boot")) {
		rc = cmd_boot(argc - i, argv + i);
	} else {
		fprintf(stderr, "clevoctl: unknown command '%s'\n", cmd);
		usage(stderr);
		rc = 2;
	}

out:
	dchu_close(&d);
	return rc;
}
