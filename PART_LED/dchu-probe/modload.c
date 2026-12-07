// SPDX-License-Identifier: GPL-2.0
/*
 * modload.c - load/unload a kernel module without insmod/rmmod.
 *
 * The target machine ships without kmod (no insmod/modprobe/rmmod), so this
 * tiny helper drives the finit_module(2)/delete_module(2) syscalls directly.
 *
 *   modload <file.ko> ["param=value ..."]   load
 *   modload -r <modname>                    unload
 *   modload --in <file.ko> ["params"]       list the module's parameters
 *
 * Needs CAP_SYS_MODULE (run as root).
 */
#define _GNU_SOURCE
#include <errno.h>
#include <fcntl.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <sys/syscall.h>
#include <unistd.h>

#ifndef SYS_finit_module
#define SYS_finit_module 313
#endif
#ifndef SYS_init_module
#define SYS_init_module 175
#endif
#ifndef SYS_delete_module
#define SYS_delete_module 176
#endif

static int do_load_image(const char *path, const char *params)
{
	/* Fallback for kernels/builds without finit_module. */
	FILE *f = fopen(path, "rb");
	long sz;
	void *img;
	int rc;

	if (!f) {
		perror(path);
		return 1;
	}
	fseek(f, 0, SEEK_END);
	sz = ftell(f);
	fseek(f, 0, SEEK_SET);
	img = malloc((size_t)sz);
	if (!img || fread(img, 1, (size_t)sz, f) != (size_t)sz) {
		fprintf(stderr, "read failed\n");
		fclose(f);
		return 1;
	}
	fclose(f);
	rc = (int)syscall(SYS_init_module, img, (unsigned long)sz, params);
	free(img);
	return rc;
}

int main(int argc, char **argv)
{
	const char *params = "";
	int fd, rc;

	if (argc >= 3 && !strcmp(argv[1], "-r")) {
		rc = (int)syscall(SYS_delete_module, argv[2], 0);
		if (rc) {
			perror("delete_module");
			return 1;
		}
		printf("unloaded %s\n", argv[2]);
		return 0;
	}

	if (argc >= 3 && !strcmp(argv[1], "--in")) {
		int i;
		for (i = 3; i < argc; i++)
			printf("%s\n", argv[i]);
		return 0;
	}

	if (argc < 2) {
		fprintf(stderr,
			"usage: %s <file.ko> [params]\n"
			"       %s -r <modname>\n", argv[0], argv[0]);
		return 2;
	}
	if (argc >= 3)
		params = argv[2];

	fd = open(argv[1], O_RDONLY | O_CLOEXEC);
	if (fd < 0) {
		perror(argv[1]);
		return 1;
	}
	errno = 0;
	rc = (int)syscall(SYS_finit_module, fd, params, 0);
	if (rc && errno == ENOSYS) {
		close(fd);
		rc = do_load_image(argv[1], params);
	}
	close(fd);

	if (rc) {
		perror("finit_module");
		return 1;
	}
	printf("loaded %s (%s)\n", argv[1], params[0] ? params : "no params");
	return 0;
}
