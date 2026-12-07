# SPDX-License-Identifier: GPL-2.0
#
# clevoctl - Clevo / Insyde DCHU fan + performance mode control
#
PREFIX ?= /usr/local
BINDIR ?= $(PREFIX)/bin

CC      ?= cc
CFLAGS  ?= -O2 -g
CFLAGS  += -std=gnu11 -Wall -Wextra -Wno-unused-parameter
CPPFLAGS += -Iinclude
LDLIBS  += -lm

OBJS = src/dchu.o src/fan.o src/perf.o src/clevoctl.o

all: clevoctl

clevoctl: $(OBJS)
	$(CC) $(CFLAGS) -o $@ $(OBJS) $(LDLIBS)

src/%.o: src/%.c include/clevoctl.h
	$(CC) $(CFLAGS) $(CPPFLAGS) -c -o $@ $<

install: clevoctl
	install -d $(DESTDIR)$(BINDIR)
	install -m 0755 clevoctl $(DESTDIR)$(BINDIR)/clevoctl

uninstall:
	rm -f $(DESTDIR)$(BINDIR)/clevoctl

clean:
	rm -f clevoctl $(OBJS)

.PHONY: all install uninstall clean
