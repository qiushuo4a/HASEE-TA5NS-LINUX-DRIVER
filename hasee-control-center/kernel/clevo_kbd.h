/* SPDX-License-Identifier: GPL-2.0 */
#ifndef CLEVO_KBD_H
#define CLEVO_KBD_H

#include <linux/ioctl.h>
#include <linux/types.h>

#define CLEVO_KBD_PAYLOAD	256
#define CLEVO_KBD_MAX_EXTRA	252
#define CLEVO_KBD_OUT_MAX	256

/* Legacy ABI: intentionally identical to PART_LED/clevo-led/kernel/clevo_kbd.h.
 * Do not pack, reorder or resize: sizeof=532, output starts at offset 264.
 */
struct clevo_kbd_io {
	__u32 cmd;
	__u32 value;
	__u16 extra_len;
	__u8  extra[CLEVO_KBD_MAX_EXTRA];
	__u32 acpi_status;
	__u32 ret;
	__u32 out_len;
	__u8  out[CLEVO_KBD_OUT_MAX];
};

#define CLEVO_KBD_IOC_MAGIC	'K'
#define CLEVO_KBD_IOC_SEND	_IOWR(CLEVO_KBD_IOC_MAGIC, 1, struct clevo_kbd_io)

#endif /* CLEVO_KBD_H */
