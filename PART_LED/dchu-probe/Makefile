# Build the DCHU probe module against the running kernel's headers.
#
# The target machine ships full kernel headers under
# /lib/modules/$(uname -r)/build but has no distro kbuild wrapper, so the
# standard "make -C $(KDIR) M=$PWD modules" rule is enough.

KDIR ?= /lib/modules/$(shell uname -r)/build
PWD  := $(shell pwd)

obj-m += dchu_probe.o

all: module modload

module:
	$(MAKE) -C $(KDIR) M=$(PWD) modules

modload: modload.c
	$(CC) -O2 -o modload modload.c

clean:
	$(MAKE) -C $(KDIR) M=$(PWD) clean
	rm -f modload

.PHONY: all module clean
