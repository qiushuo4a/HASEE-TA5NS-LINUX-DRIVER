/* SPDX-License-Identifier: GPL-2.0 */
#ifndef CLEVO_KBD_H
#define CLEVO_KBD_H

#include <linux/ioctl.h>
#include <linux/types.h>

#define CLEVO_KBD_PAYLOAD	256	/* Buffer size the firmware indexes */
#define CLEVO_KBD_MAX_EXTRA	252	/* payload after the 32-bit command */
#define CLEVO_KBD_OUT_MAX	256

/*
 * One request.  value is the 32-bit LED command word the firmware reads from
 * payload[0..3]; extra/extra_len are optional bytes for payload[4..].
 * On return: acpi_status is raw ACPICA status, ret the integer the AML
 * returned (SCMD echoes its function index, e.g. 0x67 for 103), out/out_len
 * the buffer for the read-only function indices.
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
