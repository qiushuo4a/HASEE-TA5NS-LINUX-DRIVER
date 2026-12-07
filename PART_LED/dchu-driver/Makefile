# Out-of-tree probe module for the Clevo/Insyde DCHU ACPI interface.
#
#   make            build dchu_acpi.ko + modload
#   make load       load with cmd=0 (harmless: the AML's default branch)
#   make unload     unload
#   make probe17    read-only query: _DSM(17) - keyboard capabilities
#   make probe13    read-only query: _DSM(13) - keyboard type / palette
#   make dmesg      show the module's output
#
# Requires kernel headers; on Debian: apt install linux-headers-$(uname -r)

KDIR ?= /lib/modules/$(shell uname -r)/build
PWD  := $(shell pwd)

ccflags-y += -Wall

obj-m := dchu_acpi.o

all: module modload

module:
	@test -d $(KDIR) || { echo "missing kernel headers at $(KDIR)"; exit 1; }
	$(MAKE) -C $(KDIR) M=$(PWD) modules

modload: modload.c
	$(CC) -O2 -Wall -o $@ $<

load: all
	./modload dchu_acpi.ko "cmd=0"

probe13: all
	-./modload -r dchu_acpi
	./modload dchu_acpi.ko "cmd=13"
	-dmesg | tail -20

probe17: all
	-./modload -r dchu_acpi
	./modload dchu_acpi.ko "cmd=17"
	-dmesg | tail -20

unload:
	-./modload -r dchu_acpi

dmesg:
	-dmesg | tail -30

clean:
	-$(MAKE) -C $(KDIR) M=$(PWD) clean
	rm -f modload

.PHONY: all module load unload probe13 probe17 dmesg clean
