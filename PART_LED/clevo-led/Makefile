# clevo-led - keyboard backlight control for Clevo/Insyde DCHU machines
#
#   make            build the kernel module and the ledctl tool
#   make install    install module + tool + modprobe/udev glue (as root)
#
# KDIR may be overridden:  make KDIR=/lib/modules/$(uname -r)/build

KDIR ?= /lib/modules/$(shell uname -r)/build
PWD  := $(shell pwd)

obj-m += clevo_kbd.o

all: module ledctl

module:
	$(MAKE) -C $(KDIR) M=$(PWD)/kernel modules

ledctl: src/ledctl.c kernel/clevo_kbd.h
	$(CC) -O2 -Wall -Wextra -o ledctl src/ledctl.c

install: all
	install -D -m 644 kernel/clevo_kbd.ko /lib/modules/$(shell uname -r)/extra/clevo_kbd.ko
	depmod -a || true
	install -D -m 755 ledctl /usr/local/bin/ledctl
	install -D -m 644 modprobe.d/clevo_kbd.conf /etc/modprobe.d/clevo_kbd.conf

clean:
	$(MAKE) -C $(KDIR) M=$(PWD)/kernel clean
	rm -f ledctl

.PHONY: all module clean install
