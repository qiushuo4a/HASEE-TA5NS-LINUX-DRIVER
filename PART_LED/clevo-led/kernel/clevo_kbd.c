// SPDX-License-Identifier: GPL-2.0
/*
 * clevo_kbd.c - Linux backend for the Clevo/Insyde DCHU keyboard backlight.
 *
 * The LED state of a "15 colour zone RGB" Clevo keyboard (Kb_Type = 6) lives
 * behind the ACPI method \_SB.DCHU._DSM:
 *
 *     _DSM( Buffer(16){uuid}, Integer(0), Integer(fn), Package{Buffer(256)} )
 *
 * with uuid 93f224e4-fbdc-4bbf-add6-db71bdc0afad and fn = 103 for the LED
 * command set.  The 32-bit LED command word is the FIRST four bytes of the
 * 256-byte payload; the firmware does
 *
 *     ARGP = DerefOf (Arg3[0]);
 *     CreateField (ARGP, 0, 0x20, BINT);
 *     ARGS = BINT;
 *
 * and then dispatches inside \_SB.DCHU.SCMD on the command prefix byte:
 *
 *     ARGS = PP BB RR GG      (little endian: GG RR BB PP)
 *       PP = 0xF0..0xF6  per-zone / lightbar / logo colour   (FCMD 0xCA)
 *       PP = 0xF4        brightness, BB = 47/95/143/191      (FCMD 0xCA)
 *       PP = 0xE0        enable mask                         (FCMD 0xC4)
 *       PP = 0x70/0x80/0x90/0xA0/0xB0/0x10/0x33   effects
 *
 * Everything the Windows driver does is reachable from here, so this module
 * only provides the transport: userspace decides what to send.
 *
 * Safety: this module never runs anything at load time and has no default
 * command.  All state is inside EC RAM and is lost on reboot.
 */

#include <linux/acpi.h>
#include <linux/fs.h>
#include <linux/miscdevice.h>
#include <linux/module.h>
#include <linux/slab.h>
#include <linux/uaccess.h>

#include "clevo_kbd.h"

/* 93f224e4-fbdc-4bbf-add6-db71bdc0afad */
static const u8 dchu_uuid[16] = {
	0xe4, 0x24, 0xf2, 0x93, 0xdc, 0xfb, 0xbf, 0x4b,
	0xad, 0xd6, 0xdb, 0x71, 0xbd, 0xc0, 0xaf, 0xad
};

#define DCHU_DEV_PATH "\\_SB.DCHU"

static int do_dsm(struct clevo_kbd_io *r)
{
	acpi_handle h;
	struct acpi_buffer out = { ACPI_ALLOCATE_BUFFER, NULL };
	union acpi_object arg[4];
	union acpi_object inner;
	union acpi_object pkg;
	struct acpi_object_list params;
	u8 *buf;
	acpi_status st;
	int ret = 0;

	if (r->extra_len > CLEVO_KBD_MAX_EXTRA)
		return -EINVAL;

	st = acpi_get_handle(NULL, DCHU_DEV_PATH, &h);
	if (ACPI_FAILURE(st))
		return -ENODEV;

	buf = kzalloc(CLEVO_KBD_PAYLOAD, GFP_KERNEL);
	if (!buf)
		return -ENOMEM;

	memcpy(buf, &r->value, sizeof(u32));
	if (r->extra_len)
		memcpy(buf + sizeof(u32), r->extra, r->extra_len);

	/* Arg3 must be a Package holding one 256-byte Buffer, not a flat
	 * Buffer: the firmware indexes Arg3[0] and reads offset 0 of it. */
	inner.type = ACPI_TYPE_BUFFER;
	inner.buffer.length = CLEVO_KBD_PAYLOAD;
	inner.buffer.pointer = buf;
	pkg.type = ACPI_TYPE_PACKAGE;
	pkg.package.count = 1;
	pkg.package.elements = &inner;

	arg[0].type = ACPI_TYPE_BUFFER;
	arg[0].buffer.length = sizeof(dchu_uuid);
	arg[0].buffer.pointer = (u8 *)dchu_uuid;
	arg[1].type = ACPI_TYPE_INTEGER;
	arg[1].integer.value = 0;
	arg[2].type = ACPI_TYPE_INTEGER;
	arg[2].integer.value = r->cmd;
	arg[3] = pkg;

	params.count = 4;
	params.pointer = arg;

	st = acpi_evaluate_object(h, "_DSM", &params, &out);
	r->acpi_status = (u32)st;
	r->out_len = 0;
	r->ret = 0;

	if (ACPI_SUCCESS(st) && out.pointer) {
		union acpi_object *o = out.pointer;
		if (o->type == ACPI_TYPE_INTEGER) {
			r->ret = (u32)o->integer.value;
		} else if (o->type == ACPI_TYPE_BUFFER) {
			r->out_len = min_t(u32, o->buffer.length, CLEVO_KBD_OUT_MAX);
			memcpy(r->out, o->buffer.pointer, r->out_len);
		}
	} else {
		ret = ACPI_SUCCESS(st) ? -EIO : -EIO;
	}

	kfree(out.pointer);
	kfree(buf);
	return ret;
}

static long clevo_kbd_ioctl(struct file *f, unsigned int cmd, unsigned long arg)
{
	struct clevo_kbd_io r;
	long ret;

	if (cmd != CLEVO_KBD_IOC_SEND)
		return -ENOTTY;
	if (copy_from_user(&r, (void __user *)arg, sizeof(r)))
		return -EFAULT;

	ret = do_dsm(&r);
	if (ret)
		return ret;

	if (copy_to_user((void __user *)arg, &r, sizeof(r)))
		return -EFAULT;
	return 0;
}

static const struct file_operations clevo_kbd_fops = {
	.owner		= THIS_MODULE,
	.unlocked_ioctl	= clevo_kbd_ioctl,
	.compat_ioctl	= clevo_kbd_ioctl,
};

static struct miscdevice clevo_kbd_misc = {
	.minor	= MISC_DYNAMIC_MINOR,
	.name	= "clevo_kbd",
	.fops	= &clevo_kbd_fops,
	.mode	= 0600,
};

static int __init clevo_kbd_init(void)
{
	acpi_handle h;

	if (ACPI_FAILURE(acpi_get_handle(NULL, DCHU_DEV_PATH, &h))) {
		pr_info("clevo_kbd: %s not present, not a DCHU machine\n",
			DCHU_DEV_PATH);
		return -ENODEV;
	}
	pr_info("clevo_kbd: found %s\n", DCHU_DEV_PATH);
	return misc_register(&clevo_kbd_misc);
}

static void __exit clevo_kbd_exit(void)
{
	misc_deregister(&clevo_kbd_misc);
}

module_init(clevo_kbd_init);
module_exit(clevo_kbd_exit);

MODULE_LICENSE("GPL");
MODULE_AUTHOR("Rea-Hasee reverse engineering");
MODULE_DESCRIPTION("Clevo/Insyde DCHU keyboard backlight transport (/dev/clevo_kbd)");
