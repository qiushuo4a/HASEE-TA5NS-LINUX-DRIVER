/*
 * selftest.c - offline verification of the reconstructed protocol.
 *
 * The tests run the whole stack in dry-run mode, so no LED hardware and no
 * hidraw node are required.  They assert the exact byte sequences the vendor
 * Windows DLLs produce, which is the only thing that can be checked without a
 * real machine.
 *
 * SPDX-License-Identifier: MIT
 */
#define _GNU_SOURCE
#include "ledkbd.h"
#include "keymap.h"

#include <stdio.h>
#include <string.h>

static int failures;
static int checks;

static void expect(int cond, const char *what)
{
	checks++;
	if (!cond) {
		printf("FAIL  %s\n", what);
		failures++;
	}
}

static void expect_report(const struct ledkbd_dev *dev, size_t idx,
			  const char *what, const unsigned char *want, size_t len)
{
	const struct ledkbd_report *r;

	checks++;
	if (idx >= dev->captured_count) {
		printf("FAIL  %s: only %zu reports captured\n", what,
		       dev->captured_count);
		failures++;
		return;
	}
	r = &dev->captured[idx];
	if (r->len != len || memcmp(r->data, want, len) != 0) {
		size_t i;
		printf("FAIL  %s\n      want:", what);
		for (i = 0; i < len; i++)
			printf(" %02X", want[i]);
		printf("\n      got :");
		for (i = 0; i < r->len; i++)
			printf(" %02X", r->data[i]);
		printf("\n");
		failures++;
		return;
	}
	printf("ok    %s\n", what);
}

static void test_transport_shape(void)
{
	struct ledkbd_dev dev;

	ledkbd_dev_init(&dev);
	expect(ledkbd_perkey_init(&dev) == LEDKBD_OK,
	       "perkey init works without hardware (dry-run)");
	expect(dev.report_len == LEDKBD_PERKEY_REPORT_LEN,
	       "per-key feature report is 16 bytes");
	expect(dev.commit == 0, "dry-run never sets the commit flag");
	expect(dev.fd == -1, "dry-run never opens a file descriptor");

	ledkbd_dev_init(&dev);
	expect(ledkbd_lightbar_init(&dev) == LEDKBD_OK,
	       "light bar init works without hardware (dry-run)");
	expect(dev.report_len == LEDKBD_LIGHTBAR_REPORT_LEN,
	       "light-bar feature report is 64 bytes");
}

/* Everything the vendor DLLs send starts with report id 0xCC. */
static void test_report_id(void)
{
	struct ledkbd_dev dev;
	size_t i;

	ledkbd_dev_init(&dev);
	ledkbd_perkey_init(&dev);
	ledkbd_set_key(&dev, 0x21, 1, 2, 3);
	ledkbd_set_brightness(&dev, 2, 1);
	ledkbd_set_effect(&dev, LEDKBD_MODE_WAVE, 0, 0, 0, 0);

	expect(dev.captured_count == 3, "three reports captured");
	for (i = 0; i < dev.captured_count; i++) {
		expect(dev.captured[i].data[0] == LEDKBD_REPORT_ID,
		       "every report starts with report id 0xCC");
		expect(dev.captured[i].len == LEDKBD_PERKEY_REPORT_LEN,
		       "every per-key report is 16 bytes");
	}
}

/*
 * Byte-level checks against the decompiled vendor code:
 *
 *   SetLEDStatus(cmd, d0, d1, d2, d3)
 *       CC | cmd | d0 | d1 | d2 | d3 | 0 * 10
 */
static void test_set_key_bytes(void)
{
	struct ledkbd_dev dev;
	/* SetLEDStatus(1, 0x21, 0xFF, 0x00, 0x10) */
	static const unsigned char want[16] = {
		0xCC, 0x01, 0x21, 0xFF, 0x00, 0x10, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0
	};

	ledkbd_dev_init(&dev);
	ledkbd_perkey_init(&dev);
	ledkbd_set_key(&dev, 0x21, 0xFF, 0x00, 0x10);
	expect_report(&dev, 0, "SetLEDStatus(1, key, r, g, b)", want, sizeof(want));
}

static void test_clear_bytes(void)
{
	struct ledkbd_dev dev;
	/* ClearColor() -> SetLEDStatus(0, 12, 0, 0, 0) */
	static const unsigned char want[16] = {
		0xCC, 0x00, 0x0C, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0
	};

	ledkbd_dev_init(&dev);
	ledkbd_perkey_init(&dev);
	ledkbd_clear_all(&dev);
	expect_report(&dev, 0, "clear all -> 00 0C", want, sizeof(want));
}

static void test_brightness_bytes(void)
{
	struct ledkbd_dev dev;
	/* Brightness level 3 -> value 6; speed 2. SetLEDStatus(9, 6, 2, 0, 0) */
	static const unsigned char want[16] = {
		0xCC, 0x09, 0x06, 0x02, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0
	};

	ledkbd_dev_init(&dev);
	ledkbd_perkey_init(&dev);
	ledkbd_set_brightness(&dev, 3, 2);
	expect_report(&dev, 0, "brightness level 3 -> 09 06 02", want, sizeof(want));

	/* level 0 is the documented "off" packet: SetLEDStatus(9, 0, 0, 0, 0) */
	ledkbd_dev_init(&dev);
	ledkbd_perkey_init(&dev);
	ledkbd_set_brightness(&dev, 0, 0);
	static const unsigned char off[16] = { 0xCC, 0x09, 0, 0, 0, 0, 0, 0,
					       0, 0, 0, 0, 0, 0, 0, 0 };
	expect_report(&dev, 0, "brightness off -> 09 00", off, sizeof(off));
}

static void test_effect_bytes(void)
{
	struct ledkbd_dev dev;

	/* wave (basic)  -> SetLEDStatus(0, 4, 0, 0, 0) */
	static const unsigned char wave[16] = { 0xCC, 0x00, 0x04, 0, 0, 0,
						0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
	/* wave-adv sub-mode 3 -> SetLEDStatus(21, 0x74, 0, 0, 0) */
	static const unsigned char wave3[16] = { 0xCC, 0x15, 0x74, 0, 0, 0,
						 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
	/* wave-adv sub-mode 9 with colour -> SetLEDStatus(21, 0xA2, r, g, b) */
	static const unsigned char wave9[16] = { 0xCC, 0x15, 0xA2, 0x01, 0x02,
						 0x03, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
	/* breath custom colour -> SetLEDStatus(10, 0xAA, r, g, b) */
	static const unsigned char breath[16] = { 0xCC, 0x0A, 0xAA, 0x10, 0x20,
						  0x30, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
	/* snake-adv sub-mode 5 -> SetLEDStatus(22, 0xA2, r, g, b) */
	static const unsigned char snake5[16] = { 0xCC, 0x16, 0xA2, 0x04, 0x05,
						  0x06, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

	ledkbd_dev_init(&dev);
	ledkbd_perkey_init(&dev);
	ledkbd_set_effect(&dev, LEDKBD_MODE_WAVE, 0, 0, 0, 0);
	ledkbd_set_effect(&dev, LEDKBD_MODE_WAVE_ADV, 3, 0, 0, 0);
	ledkbd_set_effect(&dev, LEDKBD_MODE_WAVE_ADV, 9, 1, 2, 3);
	ledkbd_set_effect(&dev, LEDKBD_MODE_BREATH, 1, 0x10, 0x20, 0x30);
	ledkbd_set_effect(&dev, LEDKBD_MODE_SNAKE_ADV, 5, 4, 5, 6);

	expect_report(&dev, 0, "effect wave -> 00 04", wave, sizeof(wave));
	expect_report(&dev, 1, "effect wave-adv 3 -> 15 74", wave3, sizeof(wave3));
	expect_report(&dev, 2, "effect wave-adv 9 -> 15 A2 rgb", wave9,
		      sizeof(wave9));
	expect_report(&dev, 3, "effect breath custom -> 0A AA rgb", breath,
		      sizeof(breath));
	expect_report(&dev, 4, "effect snake-adv 5 -> 16 A2 rgb", snake5,
		      sizeof(snake5));
}

static void test_scan_color_two_reports(void)
{
	struct ledkbd_dev dev;

	/* SetScanColorMode() emits one report per colour: 17 A1 .. / 17 A2 .. */
	static const unsigned char c1[16] = { 0xCC, 0x17, 0xA1, 0x11, 0x22, 0x33,
					      0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
	static const unsigned char c2[16] = { 0xCC, 0x17, 0xA2, 0x11, 0x22, 0x33,
					      0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

	ledkbd_dev_init(&dev);
	ledkbd_perkey_init(&dev);
	ledkbd_set_effect(&dev, LEDKBD_MODE_SCAN_COLOR, 1, 0x11, 0x22, 0x33);
	expect(dev.captured_count == 2, "scan colour emits two reports");
	expect_report(&dev, 0, "scan colour 1 -> 17 A1", c1, sizeof(c1));
	expect_report(&dev, 1, "scan colour 2 -> 17 A2", c2, sizeof(c2));
}

static void test_lightbar_bytes(void)
{
	struct ledkbd_dev dev;
	uint8_t data[62];
	/* SetLightBarData62(cmd, data): CC | cmd | data[0..] */
	static const unsigned char want[64] = {
		0xCC, 0xB0, 0x01, 0x01, 0xFF, 0x00, 0x00
	};

	ledkbd_dev_init(&dev);
	ledkbd_lightbar_init(&dev);

	memset(data, 0, sizeof(data));
	data[0] = 1;   /* "custom colour" variant */
	data[1] = 1;   /* speed */
	data[2] = 0xFF;
	data[3] = 0x00;
	data[4] = 0x00;
	ledkbd_lightbar_set62(&dev, 0xB0 /* static */, data);

	expect(dev.captured_count == 1, "one light-bar report captured");
	expect(dev.captured[0].len == 64, "light-bar report is 64 bytes");
	expect(dev.captured[0].data[0] == 0xCC, "light-bar report id 0xCC");
	expect(dev.captured[0].data[1] == 0xB0, "light-bar command byte");
	expect(memcmp(dev.captured[0].data, want, 7) == 0,
	       "light-bar payload starts at offset 2");
	expect_report(&dev, 0, "SetLightBarData62 -> CC B0 <62 bytes>", want,
		      sizeof(want));
}

static void test_arguments_rejected(void)
{
	struct ledkbd_dev dev;

	ledkbd_dev_init(&dev);
	ledkbd_perkey_init(&dev);

	expect(ledkbd_perkey_set(&dev, 1, 0, 0, 0, 0) == LEDKBD_OK,
	       "valid command accepted");
	expect(ledkbd_set_effect(&dev, LEDKBD_MODE_WAVE_ADV, 99, 0, 0, 0) ==
		       LEDKBD_ERR_ARG,
	       "out-of-range wave sub-mode rejected");
	expect(ledkbd_set_effect(&dev, LEDKBD_MODE_SNAKE_ADV, 99, 0, 0, 0) ==
		       LEDKBD_ERR_ARG,
	       "out-of-range snake sub-mode rejected");
	expect(ledkbd_perkey_get(&dev, 0x11, 1, NULL, 1) == LEDKBD_ERR_ARG,
	       "GetLedData rejects a NULL buffer");
}


/*
 * The relay only works if the feature report length is derived correctly, so
 * exercise the descriptor parser with the shapes ITE devices actually use.
 */
static void test_descriptor_parser(void)
{
	/* Vendor collection, report id 0xCC, 15 feature bytes -> 16 with the id. */
	static const unsigned char perkey_desc[] = {
		0x06, 0x00, 0xFF,        /* Usage Page (Vendor 0xFF00)      */
		0x09, 0x01,              /* Usage (1)                       */
		0xA1, 0x01,              /* Collection (Application)        */
		0x85, 0xCC,              /*   Report ID (0xCC)              */
		0x09, 0x02,              /*   Usage (2)                     */
		0x15, 0x00,              /*   Logical Minimum (0)           */
		0x26, 0xFF, 0x00,        /*   Logical Maximum (255)         */
		0x75, 0x08,              /*   Report Size (8)               */
		0x95, 0x0F,              /*   Report Count (15)             */
		0xB1, 0x02,              /*   Feature (Data,Var,Abs)        */
		0xC0                     /* End Collection                  */
	};
	/* Same but 63 feature bytes -> the 64-byte light-bar report. */
	static const unsigned char lightbar_desc[] = {
		0x06, 0x00, 0xFF, 0x09, 0x01, 0xA1, 0x01,
		0x85, 0xCC, 0x75, 0x08, 0x95, 0x3F, 0xB1, 0x02,
		0xC0
	};
	/* A descriptor that has no report id at all. */
	static const unsigned char plain_desc[] = {
		0x05, 0x01, 0x09, 0x06, 0xA1, 0x01,
		0x75, 0x08, 0x95, 0x08, 0x81, 0x02, 0xC0
	};

	expect(ledkbd_descriptor_feature_len(perkey_desc, sizeof(perkey_desc),
					     0xCC) == 16,
	       "descriptor parser: 15 feature bytes + id = 16");
	expect(ledkbd_descriptor_feature_len(lightbar_desc,
					     sizeof(lightbar_desc), 0xCC) == 64,
	       "descriptor parser: 63 feature bytes + id = 64");
	expect(ledkbd_descriptor_feature_len(perkey_desc, sizeof(perkey_desc),
					     0x01) == -1,
	       "descriptor parser: undeclared report id returns -1");
	expect(ledkbd_descriptor_feature_len(plain_desc, sizeof(plain_desc),
					     0xCC) == -1,
	       "descriptor parser: descriptor without ids returns -1");
	/*
	 * The input-only descriptor above declares no Feature item, so asking for
	 * report id 0 (the "no ids" case) must also fail.
	 */
	expect(ledkbd_descriptor_feature_len(plain_desc, sizeof(plain_desc),
					     0) == -1,
	       "descriptor parser: no Feature item -> -1");
}

static void test_keymap(void)
{
	int i, banks[8] = { 0 };
	int maxcode = 0;

	expect(LEDKBD_KEY_COUNT > 100, "key map is populated");
	for (i = 0; i < LEDKBD_KEY_COUNT; i++) {
		int c = ledkbd_keys[i].code;
		if (ledkbd_keys[i].code2 > maxcode)
			maxcode = ledkbd_keys[i].code2;
		if (c > maxcode)
			maxcode = c;
		banks[LEDKBD_KEY_BANK(c)]++;
	}
	expect(maxcode <= 191, "every LED index fits the (bank<<5)|col model");
	expect(banks[0] > 0 && banks[5] > 0, "keys span the first and last bank");
	printf("      key map: %d keys, %d banks, max index %d\n",
	       LEDKBD_KEY_COUNT, 6, maxcode);
}

int main(void)
{
	printf("ledkbd offline protocol self-test\n\n");
	test_transport_shape();
	test_report_id();
	test_set_key_bytes();
	test_clear_bytes();
	test_brightness_bytes();
	test_effect_bytes();
	test_scan_color_two_reports();
	test_lightbar_bytes();
	test_arguments_rejected();
	test_descriptor_parser();
	test_keymap();

	printf("\n%s: %d checks, %d failure%s\n",
	       failures ? "FAILED" : "ALL TESTS PASSED", checks, failures,
	       failures == 1 ? "" : "s");
	return failures ? 1 : 0;
}
