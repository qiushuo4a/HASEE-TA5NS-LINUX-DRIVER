# clevo-led —— Clevo / Insyde DCHU 键盘背光 Linux 控制程序

在神舟 CNH5S(HASEE CNH5S,Insyde BIOS 1.07.11THZX5,键盘 `Kb_Type = 6`)上
**实测可用**:改颜色、开关灯、四档亮度。

```
$ sudo insmod kernel/clevo_kbd.ko
$ sudo ./ledctl status
$ sudo ./ledctl color 0 255 0     # 全键盘绿色
$ sudo ./ledctl bright 4          # 最亮
$ sudo ./ledctl off
```

---

## 1. 为什么以前点不亮(关键突破)

之前的尝试一直"命令返回 ack,但灯不亮"。根因不在固件、不在 EC 闸门,
而在 **`_DSM` 第 4 个参数的 ACPI 类型**。

把 `acpibridge.sys!FUN_140006000` 反编译出来看到,Windows 驱动实际构造的是:

```
Arg3 = ACPI_METHOD_ARGUMENT{ Type = 4 (PACKAGE_EX), DataLength = 260 }
         └───────────── 这 260 字节本身又是一个嵌套参数 ─────────────┐
           02 00 00 01   -> Type = 2 (BUFFER), DataLength = 0x0100 = 256
           <256 字节>   -> 真正的调用方数据
```

也就是说,在 AML 眼里:

```
Arg3    = Package { Buffer(256) }
Arg3[0] = Buffer(256)                  ← 嵌套的一层
ARGP    = DerefOf (Arg3[0])
BINT    = CreateField (ARGP, 0, 0x20)
ARGS    = BINT                          ← 真正的 32 位命令字
```

**结论:命令字在载荷的 `[0..3]`,而 `02 00 00 01` 是 ACPI 对象头,不是数据前缀。**

如果像之前那样直接传扁平的 `Buffer(260)`,固件拿到的 `Arg3[0]` 是字节 `0x02`,
`ARGS` 恒等于 `2`,于是永远走进 `SCMD` 里 `Local7 == 0` 那条分支
(`FDAT=3, FBUF=0, FCMD=0xC2`),返回 `0x67` 让调用方以为成功,但什么也没设置。
**这正好解释了"被 ack 却不生效"的全部现象。**

另一个被排除的假设:`ECOK`。实测 `\_SB.PC00.LPCB.EC.ECOK = 1`,
EC 闸门一直是开着的,不是它的问题。

## 2. 命令字编码(从 DSDT `\_SB.DCHU.SCMD` 直接读出)

函数索引 `103`(`0x67`)进入键盘灯处理器,32 位命令字 = `PP BB RR GG`:

| 高字节 `PP` | 作用 | 低 24 位 |
| --- | --- | --- |
| `0xF0`/`0xF1`/`0xF2` | 分区颜色(左/中/右) | `BB RR GG` |
| `0xF3` | 灯条颜色 | `BB RR GG` |
| `0xF6` | Logo 颜色 | `BB RR GG` |
| `0xF4` | 亮度 | `BB` = 47 / 95 / 143 / **0=关灯** |
| `0xE0` | 各区使能掩码 | bit12+bit16..18 |
| `0x70`/`0x80`/`0x90`/`0xA0`/`0xB0`/`0x10`/`0x33` | 随机/舞动/节奏/闪烁/波浪/呼吸/循环 | — |

颜色字节序是 **B 在高位、R 在中位、G 在低位**:`0xF0BBRRGG`。

固件侧对应的 EC 事务(AML 原文推导):

```
0xF0..0xF2  ->  FCMD=0xCA, FDAT=(3+zone), FBUF=B, FBF1=R, FBF2=G
0xF4        ->  FCMD=0xCA, FDAT=0x06,     FBUF=level
0xE0        ->  FCMD=0xC4, FDAT=0x0C,     FBUF=enable_mask
```

## 3. 这台机器的真实硬件

`Kb_Type = 6` 表示"RGB15Color",但**物理上只有一整块统一颜色的背光**,
官方 Windows 驱动也只给固定几种颜色 + 亮度。所以:

* `color R G B` 会把同一个颜色写到三个分区,**效果就是整块键盘变色**;
* `zone` 子命令在这种硬件上没有可见区别(保留给真正的分区键盘);
* 亮度四档(47/95/143/191),`0xF4000000` 即关灯。

## 4. 构建与安装

```sh
make                 # 编内核模块 + ledctl
sudo make install    # 装到 /lib/modules/$(uname -r)/extra 与 /usr/local/bin
sudo modprobe clevo_kbd
sudo ledctl color 255 0 0
```

依赖:目标机需要内核头文件(`/lib/modules/$(uname -r)/build`)。

## 5. 安全性

* 模块加载时不发任何命令,只有显式 ioctl 才会写 ECM;
* 所有状态都在 EC RAM 里,**重启即恢复**;
* `ledctl raw <cmd> <value>` 是逃生口,可以发任意函数索引做实验。

## 6. 文件

```
clevo-led/
├── kernel/clevo_kbd.c     内核模块:唯一的 _DSM 传输层
├── kernel/clevo_kbd.h     ioctl 结构,内核/用户态共用
├── src/ledctl.c           命令行
├── Makefile               make / make install
└── modprobe.d/            modprobe 配置
```

---

## 7. Debian 打包与内核版本

### 7.1 会不会绑内核?

| 部件 | 绑定内核吗 | 说明 |
| --- | --- | --- |
| `ledctl`(用户态) | ❌ 不绑 | 只依赖我们自己模块的 ioctl 结构,与内核版本无关 |
| `clevo_kbd.ko`(内核模块) | ✅ **绑死** | 模块里有 vermagic |

实测本机构建出来的模块头:

```
vermagic: 6.12.107+deb13-amd64 SMP preempt mod_unload modversions
```

**所以直接把 `.ko` 拷到别的内核上会 `Invalid module format`。**
（这也是为什么不能给你一个"预编译好"的裸模块。)

### 7.2 解决办法:DKMS 包

`.deb` 里装的是**源码**(`/usr/src/clevo-kbd-1.0.0/`),由 DKMS 在每次安装
新内核时自动重编。内核升级 → `dkms_autoinstaller` 触发 → 为新内核编译安装,
无需人工干预。

`dkms.conf` 里 `AUTOINSTALL="yes"`,所以新内核装好后会自动为它构建。

### 7.3 构建 .deb

```sh
cd clevo-led
./packaging/build-deb.sh          # 产物在 dist/clevo-kbd_<ver>_amd64.deb
```

只需要 `gcc` 和 `dpkg-deb`(任意 Debian/Ubuntu 机器都行,不必是目标机)。

### 7.4 安装

```sh
sudo dpkg -i clevo-kbd_1.0.0_amd64.deb
# 或者有依赖未满足时:
sudo apt install -f
```

装完会:注册到 DKMS → 为当前内核编译安装 → 自动 `modprobe clevo_kbd`。
设备节点 `/dev/clevo_kbd` 出现即成功。

```sh
sudo ledctl color 255 255 255
sudo ledctl bright 3
```

卸载:`sudo dpkg -r clevo-kbd`(会先 rmmod,再从 DKMS 注销,不留残留)。

### 7.5 内核更新后为什么还能用

| 前提 | 说明 |
| --- | --- |
| 装了对应内核的头文件 | Debian 上装 `linux-headers-amd64` 即可,新内核会自动带 `linux-headers-<ver>`;缺了 DKMS 就编不出来 |
| 没开模块签名强制 | 若启用了 Secure Boot 且内核 `CONFIG_MODULE_SIG_FORCE=y`,自己编的模块要先做 MOK 签名,否则加载被拒 |
| ACPI 表没变 | UUID 和函数索引来自 BIOS,只要 BIOS 不换,用户态协议不用改 |

> 一句实话:DKMS 只解决"内核版本"这一层。如果哪天 BIOS 升级导致
> `\_SB.DCHU` 不再存在,模块会拒绝加载(而不是乱写),用
> `ledctl raw` 重新摸函数索引即可。

### 7.6 完全不想碰内核模块的话

还有一条纯用户态的路(未实现,留作备选):内核自带 `ec_sys`
(`CONFIG_ACPI_EC_DEBUGFS`),`modprobe ec_sys write_support=1` 后可以
直接读写 EC 的 `FCMD/FDAT/FBUF/FBF1/FBF2` 这几个寄存器,
复现 AML 里那几条 EC 事务即可,不需要任何外部模块。
代价是要自己处理 EC 时序和锁,所以本次交付选了语义更忠实的 `_DSM` 路线。
