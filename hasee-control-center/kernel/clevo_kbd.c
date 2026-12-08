// SPDX-License-Identifier: GPL-2.0
/*
 * Clevo/Insyde DCHU transport, derived from PART_LED/clevo-led.
 *
 * Keep the legacy module name, device and ioctl ABI.  The raw transport can
 * address arbitrary firmware commands: only a CAP_SYS_ADMIN broker may use
 * it.  The broker, not the kernel device, exposes user-facing policy.
 */
#include <linux/acpi.h>
#include <linux/capability.h>
#include <linux/compat.h>
#include <linux/fs.h>
#include <linux/miscdevice.h>
#include <linux/module.h>
#include <linux/mutex.h>
#include <linux/slab.h>
#include <linux/uaccess.h>

#include "clevo_kbd.h"

/* Serialize all DCHU ACPI transactions across every open file descriptor.
 * This is a driver-wide mutex, not ACPICA's firmware global lock: acquiring
 * that lock before evaluating AML which uses it can deadlock the firmware.
 */
static DEFINE_MUTEX(dchu_acpi_mutex);

/* 93f224e4-fbdc-4bbf-add6-db71bdc0afad, in ACPI UUID byte order. */
static const u8 dchu_uuid[16] = {
	0xe4, 0x24, 0xf2, 0x93, 0xdc, 0xfb, 0xbf, 0x4b,
	0xad, 0xd6, 0xdb, 0x71, 0xbd, 0xc0, 0xaf, 0xad
};
#define DCHU_DEV_PATH "\\_SB.DCHU"

/* Caller holds dchu_acpi_mutex; r's output and unused bytes start at zero. */
static int do_dsm(struct clevo_kbd_io *r)
{
	acpi_handle h;
	struct acpi_buffer out = { ACPI_ALLOCATE_BUFFER, NULL };
	union acpi_object arg[4] = {};
	union acpi_object inner = {};
	union acpi_object pkg = {};
	struct acpi_object_list params;
	__le32 value = cpu_to_le32(r->value);
	u8 *buf;
	acpi_status st;
	int ret = 0;

	st = acpi_get_handle(NULL, DCHU_DEV_PATH, &h);
	if (ACPI_FAILURE(st))
		return -ENODEV;

	buf = kzalloc(CLEVO_KBD_PAYLOAD, GFP_KERNEL);
	if (!buf)
		return -ENOMEM;
	memcpy(buf, &value, sizeof(value));
	memcpy(buf + sizeof(value), r->extra, r->extra_len);

	/* The firmware indexes Arg3[0], so it needs Package { Buffer(256) }. */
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
	params.count = ARRAY_SIZE(arg);
	params.pointer = arg;

	st = acpi_evaluate_object(h, "_DSM", &params, &out);
	r->acpi_status = (u32)st;
	if (ACPI_SUCCESS(st) && out.pointer) {
		union acpi_object *o = out.pointer;

		if (o->type == ACPI_TYPE_INTEGER) {
			r->ret = (u32)o->integer.value;
		} else if (o->type == ACPI_TYPE_BUFFER) {
			if (o->buffer.length && !o->buffer.pointer) {
				ret = -EIO;
			} else {
				r->out_len = min_t(u32, o->buffer.length,
						     CLEVO_KBD_OUT_MAX);
				if (r->out_len)
					memcpy(r->out, o->buffer.pointer, r->out_len);
			}
		} else {
			ret = -EIO;
		}
	} else {
		ret = -EIO;
	}
	kfree(out.pointer);
	kfree(buf);
	return ret;
}

static long clevo_kbd_ioctl(struct file *f, unsigned int cmd, unsigned long arg)
{
	struct clevo_kbd_io input;
	struct clevo_kbd_io r;
	long ret;

	if (cmd != CLEVO_KBD_IOC_SEND)
		return -ENOTTY;
	/* Do not allow a chmod, ACL or an inherited fd to bypass the broker. */
	if (!capable(CAP_SYS_ADMIN))
		return -EPERM;
	if (copy_from_user(&input, (void __user *)arg, sizeof(input)))
		return -EFAULT;
	if (input.extra_len > CLEVO_KBD_MAX_EXTRA)
		return -EINVAL;

	/* Copy only inputs into a zeroed reply, including zeroed ABI padding.
	 * Neither caller-supplied output nor uninitialized stack bytes can leak.
	 */
	memset(&r, 0, sizeof(r));
	r.cmd = input.cmd;
	r.value = input.value;
	r.extra_len = input.extra_len;
	memcpy(r.extra, input.extra, input.extra_len);

	if (mutex_lock_interruptible(&dchu_acpi_mutex))
		return -ERESTARTSYS;
	ret = do_dsm(&r);
	mutex_unlock(&dchu_acpi_mutex);
	if (ret)
		return ret;
	if (copy_to_user((void __user *)arg, &r, sizeof(r)))
		return -EFAULT;
	return 0;
}

static const struct file_operations clevo_kbd_fops = {
	.owner = THIS_MODULE,
	.unlocked_ioctl = clevo_kbd_ioctl,
#ifdef CONFIG_COMPAT
	.compat_ioctl = compat_ptr_ioctl,
#endif
};

static struct miscdevice clevo_kbd_misc = {
	.minor = MISC_DYNAMIC_MINOR,
	.name = "clevo_kbd",
	.fops = &clevo_kbd_fops,
	.mode = 0600,
};

static int __init clevo_kbd_init(void)
{
	acpi_handle h;

	/* Fixed-width legacy ABI: 532 bytes, command 0xc2144b01 on Linux. */
	BUILD_BUG_ON(sizeof(struct clevo_kbd_io) != 532);
	if (ACPI_FAILURE(acpi_get_handle(NULL, DCHU_DEV_PATH, &h))) {
		pr_info("clevo_kbd: %s not present; not a DCHU machine\n",
			DCHU_DEV_PATH);
		return -ENODEV;
	}
	pr_info("clevo_kbd: found %s, broker-only transport 2.0.0\n", DCHU_DEV_PATH);
	return misc_register(&clevo_kbd_misc);
}

static void __exit clevo_kbd_exit(void)
{
	misc_deregister(&clevo_kbd_misc);
}
module_init(clevo_kbd_init);
module_exit(clevo_kbd_exit);
MODULE_LICENSE("GPL");
MODULE_AUTHOR("Rea-Hasee reverse engineering contributors");
MODULE_DESCRIPTION("Clevo/Insyde DCHU privileged transport for Hasee Control Center");
MODULE_VERSION("2.0.0");
