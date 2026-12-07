# Makefile for the Hasee/Clevo per-key LED Linux demo.
#
#   make            build ./ledkbd and ./ledkbd-selftest
#   make check      run the offline protocol self-test (no hardware needed)
#   make demo       print the reports a few commands would send
#   make install    install the udev rule + binary (needs root)

CC      ?= cc
CFLAGS  ?= -O2 -g
CFLAGS  += -std=c11 -Wall -Wextra -Wno-unused-parameter -Iinclude -Isrc
LDFLAGS ?=

BIN     := ledkbd
TEST    := ledkbd-selftest
COMMON  := src/ledkbd.c

all: $(BIN) $(TEST)

$(BIN): $(COMMON) src/ledkbd-cli.c include/ledkbd.h src/keymap.h
	$(CC) $(CFLAGS) -o $@ $(COMMON) src/ledkbd-cli.c $(LDFLAGS)

$(TEST): $(COMMON) src/selftest.c include/ledkbd.h src/keymap.h
	$(CC) $(CFLAGS) -o $@ $(COMMON) src/selftest.c $(LDFLAGS)

check: $(TEST)
	./$(TEST)

demo: $(BIN)
	@echo "== off ==";                        ./$(BIN) off
	@echo; echo "== bright 3 2 ==";           ./$(BIN) bright 3 2
	@echo; echo "== set Esc red ==";          ./$(BIN) set 0 255 0 0
	@echo; echo "== effect wave-adv 3 ==";    ./$(BIN) effect wave-adv --param 3 --color 0,255,128
	@echo; echo "== lightbar 176 (static) =="; ./$(BIN) lightbar 176 1 4 255 0 0

install: $(BIN)
	install -Dm755 $(BIN) /usr/local/bin/$(BIN)
	install -Dm644 udev/99-hasee-ledkbd.rules /etc/udev/rules.d/99-hasee-ledkbd.rules
	@echo "reload udev rules: udevadm control --reload-rules && udevadm trigger"

clean:
	rm -f $(BIN) $(TEST)

.PHONY: all check demo install clean
