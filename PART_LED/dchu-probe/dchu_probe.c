// SPDX-License-Identifier: GPL-2.0
/*
 * dchu_probe.c - evaluate \_SB.DCHU._DSM with the *correct* payload ABI.
 *
 * Root cause of earlier failures (found by decompiling acpibridge.sys
 * FUN_140006000 and re-reading DSDT \_SB.DCHU.SCMD):
 *
 *   The driver builds the 4th _DSM argument as an ACPI_METHOD_ARGUMENT with
 *   Type = 4 (PACKAGE_EX), DataLength = 260.  Those 260 bytes ARE a nested
 *   ACPI_METHOD_ARGUMENT:
 *
 *       02 00 00 01   ->  Type = 2 (BUFFER), DataLength = 0x0100 = 256
 *       <256 bytes>   ->  the caller's payload
 *
 *   So at the AML level:
 *       Arg3      = Package { Buffer(256) }
 *       Arg3[0]   = Buffer(256)
 *       ARGP      = DerefOf(Arg3[0])            -- the buffer itself
 *       BINT      = CreateField(ARGP, 0, 0x20)  -- first 4 data bytes
 *       ARGS      = BINT
 *
 *   i.e. the 32-bit command word lives at **payload offset 0**, and the
 *   "02 00 00 01" seen in the DLL/IOCTL is an ACPI object header, not data.
 *
 *   Passing a flat Buffer(260) instead makes Arg3[0] == byte 0x02, ARGS == 2
 *   forever, which lands in SCMD's Local7==0 branch (FDAT=3, FCMD=0xC2) and
 *   silently does nothing useful - exactly the "ack 0x67 but no light"
 *   symptom recorded in 真机测试记录.md.
 */

#include <linux/acpi.h>
#include <linux/kernel.h>
#include <linux/module.h>
#include <linux/string.h>

/* 93f224e4-fbdc-4bbf-add6-db71bdc0afad */
static const u8 dchu_uuid[16] = {
	0xe4, 0x24, 0xf2, 0x93, 0xdc, 0xfb, 0xbf, 0x4b,
	0xad, 0xd6, 0xdb, 0x71, 0xbd, 0xc0, 0xaf, 0xad
};

static int cmd = -1;
module_param(cmd, int, 0444);
MODULE_PARM_DESC(cmd, "_DSM function index (103 = SCMD keyboard LED), -1 = none");

static uint value;
module_param(value, uint, 0444);
MODULE_PARM_DESC(value, "32-bit SCMD argument, e.g. 0xF0RRGGBB prefix<<24 | B<<16 | R<<8 | G");

/* extra payload bytes starting at [4], hex string, optional */
static char *extra = "";
module_param(extra, charp, 0444);
MODULE_PARM_DESC(extra, "hex bytes placed at payload[4..] (optional)");

/* if set, evaluate this ACPI path instead (e.g. \_SB.PC00.LPCB.EC.ECOK) */
static char *path = "";
module_param(path, charp, 0444);
MODULE_PARM_DESC(path, "ACPI object path to read instead of issuing a _DSM command");

#define PAYLOAD_LEN 256

static int hexval(char c)
{
	if (c >= '0' && c <= '9') return c - '0';
	if (c >= 'a' && c <= 'f') return c - 'a' + 10;
	if (c >= 'A' && c <= 'F') return c - 'A' + 10;
	return -1;
}

static int parse_hex(const char *s, u8 *out, int max)
{
	int n = 0;
	while (s && *s && n < max) {
		int hi, lo;
		while (*s == ' ' || *s == ':' || *s == ',') s++;
		if (!*s) break;
		hi = hexval(s[0]);
		lo = s[1] ? hexval(s[1]) : -1;
		if (hi < 0 || lo < 0) break;
		out[n++] = (u8)((hi << 4) | lo);
		s += 2;
	}
	return n;
}

static void read_path(const char *p)
{
	acpi_handle h;
	struct acpi_buffer out = { ACPI_ALLOCATE_BUFFER, NULL };
	acpi_status st;

	st = acpi_get_handle(NULL, (acpi_string)p, &h);
	if (ACPI_FAILURE(st)) {
		pr_info("dchu_probe: get_handle(%s) failed 0x%x\n", p, st);
		return;
	}
	st = acpi_evaluate_object(h, NULL, NULL, &out);
	if (ACPI_FAILURE(st)) {
		pr_info("dchu_probe: evaluate(%s) failed 0x%x\n", p, st);
		return;
	}
	if (out.pointer) {
		union acpi_object *o = out.pointer;
		if (o->type == ACPI_TYPE_INTEGER)
			pr_info("dchu_probe: %s = 0x%llx (%llu)\n", p,
				o->integer.value, o->integer.value);
		else if (o->type == ACPI_TYPE_BUFFER)
			pr_info("dchu_probe: %s = Buffer(%u)\n", p,
				o->buffer.length);
		else
			pr_info("dchu_probe: %s = type %d\n", p, o->type);
		kfree(out.pointer);
	}
}

/* Issue _DSM(uuid, 0, cmd, Package{ Buffer(256) }) */
static int issue_dsm(int fn, u32 val, const char *extra_hex)
{
	acpi_handle h;
	struct acpi_buffer out = { ACPI_ALLOCATE_BUFFER, NULL };
	union acpi_object arg[4];
	union acpi_object inner;
	union acpi_object pkg;
	struct acpi_object_list params;
	u8 *buf;
	int i, n;
	acpi_status st;

	buf = kzalloc(PAYLOAD_LEN, GFP_KERNEL);
	if (!buf)
		return -ENOMEM;

	/* the command word lives at payload offset 0 */
	memcpy(buf, &val, sizeof(u32));
	n = parse_hex(extra_hex, buf + 4, PAYLOAD_LEN - 4);
	pr_info("dchu_probe: payload[0..7] = %02x %02x %02x %02x %02x %02x %02x %02x (extra %d bytes)\n",
		buf[0], buf[1], buf[2], buf[3], buf[4], buf[5], buf[6], buf[7], n);

	/* Arg3 = Package { Buffer(256) } */
	inner.type = ACPI_TYPE_BUFFER;
	inner.buffer.length = PAYLOAD_LEN;
	inner.buffer.pointer = buf;
	pkg.type = ACPI_TYPE_PACKAGE;
	pkg.package.count = 1;
	pkg.package.elements = &inner;

	arg[0].type = ACPI_TYPE_BUFFER;
	arg[0].buffer.length = sizeof(dchu_uuid);
	arg[0].buffer.pointer = (u8 *)dchu_uuid;
	arg[1].type = ACPI_TYPE_INTEGER;
	arg[1].integer.value = 0;		/* revision */
	arg[2].type = ACPI_TYPE_INTEGER;
	arg[2].integer.value = (u64)fn;		/* function index */
	arg[3] = pkg;				/* payload package */

	params.count = 4;
	params.pointer = arg;

	st = acpi_get_handle(NULL, "\\_SB.DCHU", &h);
	if (ACPI_FAILURE(st)) {
		pr_info("dchu_probe: \\_SB.DCHU not found 0x%x\n", st);
		kfree(buf);
		return -ENODEV;
	}

	st = acpi_evaluate_object(h, "_DSM", &params, &out);
	pr_info("dchu_probe: _DSM(%d, 0x%08x) status=0x%x\n", fn, val, st);

	if (ACPI_SUCCESS(st) && out.pointer) {
		union acpi_object *o = out.pointer;
		if (o->type == ACPI_TYPE_INTEGER)
			pr_info("dchu_probe:   -> Integer 0x%llx\n", o->integer.value);
		else if (o->type == ACPI_TYPE_BUFFER) {
			pr_info("dchu_probe:   -> Buffer(%u): %02x %02x %02x %02x %02x %02x %02x %02x\n",
				o->buffer.length,
				o->buffer.length > 0 ? o->buffer.pointer[0] : 0,
				o->buffer.length > 1 ? o->buffer.pointer[1] : 0,
				o->buffer.length > 2 ? o->buffer.pointer[2] : 0,
				o->buffer.length > 3 ? o->buffer.pointer[3] : 0,
				o->buffer.length > 4 ? o->buffer.pointer[4] : 0,
				o->buffer.length > 5 ? o->buffer.pointer[5] : 0,
				o->buffer.length > 6 ? o->buffer.pointer[6] : 0,
				o->buffer.length > 7 ? o->buffer.pointer[7] : 0);
		}
		kfree(out.pointer);
	}

	(void)i;
	kfree(buf);
	return ACPI_SUCCESS(st) ? 0 : -EIO;
}

static int __init dchu_probe_init(void)
{
	pr_info("dchu_probe: loaded (cmd=%d value=0x%08x path='%s')\n",
		cmd, value, path);

	if (path[0])
		read_path(path);

	if (cmd >= 0)
		return issue_dsm(cmd, value, extra);

	return 0;
}

static void __exit dchu_probe_exit(void)
{
	pr_info("dchu_probe: unloaded\n");
}

module_init(dchu_probe_init);
module_exit(dchu_probe_exit);

MODULE_LICENSE("GPL");
MODULE_AUTHOR("Rea-Hasee reverse engineering");
MODULE_DESCRIPTION("Clevo/Insyde DCHU _DSM evaluator with nested-package payload ABI");
