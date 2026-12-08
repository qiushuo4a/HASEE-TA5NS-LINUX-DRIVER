# SPDX-License-Identifier: GPL-2.0-only
PYTHON ?= python3
KDIR ?= /lib/modules/$(shell uname -r)/build
PROJECT := $(abspath $(dir $(lastword $(MAKEFILE_LIST))))

.PHONY: all deb check kernel help
all: deb

deb:
	$(PYTHON) "$(PROJECT)/packaging/build_deb.py"

check:
	$(PYTHON) "$(PROJECT)/packaging/build_deb.py" --check

kernel:
	$(MAKE) -C "$(KDIR)" M="$(PROJECT)/kernel" modules

help:
	@printf '%s\n' 'make deb: build the application and DKMS Debian packages' 'make check: validate package inputs without installing' 'make kernel [KDIR=/path/to/headers]: compile the transport module'
