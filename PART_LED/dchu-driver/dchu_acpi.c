// SPDX-License-Identifier: GPL-2.0
/*
 * dchu_acpi.c - minimal ACPI bridge to the Clevo/Insyde DCHU interface.
 *
 * Reverse engineered from the Windows stack shipped with "Control Center 3.0":
 *
 *   LedKeyboardSetting.exe
 *     -> InsydeDCHU.dll   SetDCHU_Data(cmd, buf, len) / GetDCHU_Data_Buffer(cmd, buf)
 *          IOCTL 0x322400  { uuid[16]; u32 0; u32 "_DSM"; u32 cmd;
 *                            u16 0x0104; u32 0x01000002; u8 data[256]; }
 *     -> AcpiBridge.sys   FUN_140006000 builds:
 *                            _DSM( Buffer(uuid,16), Integer(0), Integer(cmd),
 *                                  Buffer(260) )
 *          where Buffer(260) = [02 00 00 01][ 256 bytes of caller data ]
 *     -> \_SB.DCHU._DSM   (DSDT, UUID 93f224e4-fbdc-4bbf-add6-db71bdc0afad)
 *
 * The firmware then dispatches on the function index (cmd):
 *   cmd  4,7,12,13,14,17 -> CC30()      (EC transaction tables PK04..PK11)
 *   cmd  2                -> CPKG()
 *   cmd  3                -> OCWR()
 *   cmd  <GCMD list>      -> GCMD()
 *   cmd  <SCMD list>      -> SCMD()     (this is where 39 / 103 live)
 *
 * SAFETY
 *   Default cmd=0 is NOT in any dispatch list, so the AML falls through to its
 *   default branch and returns Buffer(0x80000002) without touching the EC.
 *   That makes a plain "insmod" a completely harmless plumbing test.
 *   Any other cmd value reaches the EC command mailbox - do not use those
 *   without understanding the payload.
 */

#include <linux/acpi.h>
#include <linux/kernel.h>
#include <linux/module.h>
#include <linux/string.h>
#include <linux/slab.h>

/* 93f224e4-fbdc-4bbf-add6-db71bdc0afad, verified byte-identical to
 * InsydeDCHU.dll:0x18021d238 and to the DSDT \_SB.DCHU._DSM buffer. */
static const u8 dchu_uuid[16] = {
	0xe4, 0x24, 0xf2, 0x93, 0xdc, 0xfb, 0xbf, 0x4b,
	0xad, 0xd6, 0xdb, 0x71, 0xbd, 0xc0, 0xaf, 0xad
};

#define DCHU_BUFLEN 260	/* 4 byte prefix + 256 byte caller payload */

static int cmd = 0;
module_param(cmd, int, 0644);
MODULE_PARM_DESC(cmd, "_DSM function index (Windows SetDCHU_Data 'command'); 0 = harmless");

static char *payload = "";
module_param(payload, charp, 0644);
MODULE_PARM_DESC(payload, "hex bytes for the 256 byte buffer");

/*
 * The Windows stack always prefixes the 256 byte payload with 02 00 00 01 and
 * puts the caller's data at offset 4.  Set prefix=0 to place the data at
 * offset 0 instead, which A/B tests how the firmware actually indexes it.
 */
static int prefix = 1;
module_param(prefix, int, 0644);
MODULE_PARM_DESC(prefix, "1 = data at buffer[4] after 02 00 00 01 (Windows layout), 0 = data at buffer[0]");

static void dump_obj(const char *tag, const union acpi_object *o)
{
	char line[128];
	int i, n = 0;

	if (!o) {
		pr_info("dchu: %s = <null>\n", tag);
		return;
	}
	pr_info("dchu: %s type=%u\n", tag, o->type);
	if (o->type == ACPI_TYPE_INTEGER) {
		pr_info("dchu: %s integer=0x%llx\n", tag, o->integer.value);
		return;
	}
	if (o->type != ACPI_TYPE_BUFFER)
		return;
	pr_info("dchu: %s buffer len=%u\n", tag, o->buffer.length);
	for (i = 0; i < o->buffer.length; i++) {
		n += scnprintf(line + n, sizeof(line) - n, "%02X ",
			       o->buffer.pointer[i]);
		if ((i % 24) == 23 || i == o->buffer.length - 1) {
			pr_info("dchu: %s [%3d] %s\n", tag, i - (i % 24), line);
			n = 0;
			line[0] = '\0';
		}
	}
}

static int __init dchu_init(void)
{
	acpi_handle handle;
	acpi_status st;
	struct acpi_object_list arglist;
	union acpi_object args[4];
	struct acpi_buffer retbuf = { ACPI_ALLOCATE_BUFFER, NULL };
	union acpi_object *ret = NULL;
	u8 *buf;
	int rc = 0;

	st = acpi_get_handle(NULL, "\\_SB.DCHU", &handle);
	if (ACPI_FAILURE(st)) {
		pr_err("dchu: \\_SB.DCHU not found (%s) - not a Clevo/Insyde DCHU machine\n",
		       acpi_format_exception(st));
		return -ENODEV;
	}
	pr_info("dchu: found \\_SB.DCHU, calling _DSM with cmd=%d\n", cmd);

	buf = kzalloc(DCHU_BUFLEN, GFP_KERNEL);
	if (!buf)
		return -ENOMEM;

	int base = 0;

	if (prefix) {
		/* The Windows stack always prefixes the 256 byte payload with this. */
		buf[0] = 0x02;
		buf[1] = 0x00;
		buf[2] = 0x00;
		buf[3] = 0x01;
		base = 4;
	}

	if (payload && payload[0]) {
		const char *p = payload;
		int n = 0;

		while (*p && n < 256) {
			unsigned int v;

			if (sscanf(p, "%2x", &v) != 1)
				break;
			buf[base + n++] = (u8)v;
			p += 2;
			if (*p == ' ' || *p == ',')
				p++;
		}
		pr_info("dchu: payload %d byte(s) at buffer[%d]\n", n, base);
	}

	args[0].type = ACPI_TYPE_BUFFER;
	args[0].buffer.length = 16;
	args[0].buffer.pointer = (u8 *)dchu_uuid;
	args[1].type = ACPI_TYPE_INTEGER;
	args[1].integer.value = 0;	/* _DSM revision, as AcpiBridge.sys sends */
	args[2].type = ACPI_TYPE_INTEGER;
	args[2].integer.value = (u64)cmd;
	args[3].type = ACPI_TYPE_BUFFER;
	args[3].buffer.length = DCHU_BUFLEN;
	args[3].buffer.pointer = buf;

	arglist.count = 4;
	arglist.pointer = args;

	st = acpi_evaluate_object(handle, "_DSM", &arglist, &retbuf);
	ret = retbuf.pointer;
	if (ACPI_FAILURE(st)) {
		pr_err("dchu: _DSM failed: %s\n", acpi_format_exception(st));
		rc = -EIO;
		goto out;
	}

	dump_obj("_DSM", ret);

	/* AcpiBridge.sys expects a {u32 sig; u32 len; u8 data[]} reply and
	 * checks the signature for 0x426f6541.  Report what we actually got so
	 * the remaining unknowns in the reply layout are visible, not assumed. */
	if (ret && ret->type == ACPI_TYPE_BUFFER && ret->buffer.length >= 8) {
		const u8 *p = ret->buffer.pointer;
		u32 sig, len;

		memcpy(&sig, p, 4);
		memcpy(&len, p + 4, 4);
		pr_info("dchu: reply sig=0x%08x len=%u (driver expects sig 0x426f6541)\n",
			sig, len);
	}

out:
	kfree(buf);
	kfree(retbuf.pointer);
	return rc;
}

static void __exit dchu_exit(void)
{
	pr_info("dchu: unloaded\n");
}

module_init(dchu_init);
module_exit(dchu_exit);

MODULE_LICENSE("GPL");
MODULE_DESCRIPTION("Clevo/Insyde DCHU _DSM probe (reverse engineered)");
MODULE_AUTHOR("REA analysis");
