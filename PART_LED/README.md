# Hasee / Clevo Control Center 3.0 —— 键盘灯光逆向 + Linux demo

输入：`07_ControlCenter/`（ControlCenter 3.0 v3.55 安装包）
产出：一份完整分析 + 两个 Linux 实现（逐键 RGB 用户态程序、ACPI/DCHU 探针模块）

## 文档

| 文件 | 内容 |
| --- | --- |
| [`项目说明.md`](项目说明.md) | **建议从这里开始**：全过程叙述——分析思路、每步判断依据、走过的弯路、复盘 |
| [`逆向报告.md`](逆向报告.md) | Windows 侧静态分析技术细节：HID 协议命令表、灯条、ACPI 寄存器映射 |
| [`真机测试记录.md`](真机测试记录.md) | 在 HASEE CNH5S 上的实测原始记录（含失败过程） |
| [`linux-demo/README.md`](linux-demo/README.md) | 逐键 RGB demo 的用法、构建、部署与安全说明 |

## 一句话结论

键盘灯光有**两条互不相干的通道**：

| 键盘类型 | 通道 | Linux 现状 |
| --- | --- | --- |
| **逐键 RGB**（`048D:8910`） | USB HID Feature Report | ✅ 纯用户态 `/dev/hidraw` 即可 |
| **灯条**（`048D:8297`） | USB HID Feature Report | ✅ 同上 |
| **分区 / 单色 RGB** | ACPI `\_SB.DCHU._DSM` → EC | ✅ **已打通并在真机点亮** |

安装包里的 `Keyboard.appxbundle` 只覆盖第一条（逐键）。
被测试的 HASEE CNH5S 是第三条（15 色分区），所以逐键 demo 在那台机器上
没有对应硬件——这是硬件差异，不是程序缺陷。

## 30 秒上手

```sh
cd linux-demo
make            # 编译（无 warning）
make check      # 离线协议自检 —— 43 项断言，不需要硬件
./ledkbd list   # 打印逆向得到的 118 个按键 → LED 索引
make demo       # 看看每条命令"会"发出的报文
```

默认 **dry-run**：只打印将要发送的 feature report，不打开设备。
真正写入需要显式 `--commit`，因此本 demo 可以安全地在任意机器上验证。

```
$ ./ledkbd set Esc 255 0 0
dry-run: 1 report(s) that WOULD be sent:
  #00 SET len=16 : CC 01 00 FF 00 00 00 00 00 00 00 00 00 00 00 00
(re-run with --commit to really send them)
```

### ACPI 键盘灯（本机/本测试机这条通道）

```sh
cd clevo-led
make                     # 内核模块 + ledctl
sudo insmod kernel/clevo_kbd.ko
sudo ./ledctl status     # Kb_Type = 6
sudo ./ledctl color 0 255 0
sudo ./ledctl bright 4
sudo ./ledctl off
```

## 目录

```
.
├── 项目说明.md              ← 全过程叙述（主文档）
├── 逆向报告.md              Windows 侧技术细节
├── 真机测试记录.md          真机实测记录
├── linux-demo/              ← 交付物①：逐键 RGB 的 Linux 实现
│   ├── Makefile             make / make check / make demo / make install
│   ├── include/ledkbd.h     公共 API，命名对应 perkey_api.dll 导出
│   ├── src/ledkbd.c         设备发现、report descriptor 解析、HID 收发、命令表
│   ├── src/keymap.h         从 XAML 还原的 118 键映射（自动生成）
│   ├── src/ledkbd-cli.c     命令行
│   ├── src/selftest.c       离线协议自检
│   └── udev/                hidraw 权限规则
├── clevo-led/               ← 交付物③：ACPI/DCHU 键盘灯（真机点亮）
│   ├── kernel/clevo_kbd.c   唯一的 _DSM 传输层（嵌套 Package 载荷）
│   ├── kernel/clevo_kbd.h   ioctl 结构，内核/用户态共用
│   ├── src/ledctl.c         命令行：color / bright / on / off / raw
│   ├── debian/              Debian 包控制文件与 dkms.conf
│   ├── packaging/           一键出 .deb（DKMS 包，跟内核解耦）
│   ├── dist/                构建好的 clevo-kbd_1.0.0_amd64.deb
│   └── README.md            协议推导、用法、内核绑定说明
├── dchu-probe/              探针模块（本次定位根因用的最小版本）
│   ├── dchu_probe.c         cmd/value 参数 + 任意 ACPI 路径读取
│   └── Makefile
├── dchu-driver/             ← 交付物②：ACPI/DCHU 探针
│   ├── dchu_acpi.c          最小 _DSM 求值模块（cmd / payload / prefix 参数）
│   ├── modload.c            finit_module 加载器（目标机无 insmod）
│   ├── dchu.sh              status / bright / on / off / color / zone / raw
│   └── Makefile
├── dsenv.sh                 .NET 工具的环境包装（HOME/TMPDIR 全指向工作目录）
├── tools/dotnet-tools/      ilspycmd（本地安装，未动系统）
├── decompiled/kb/           LedKeyboardSetting.exe 反编译出的 C#（17 MB）
├── extracted/               解包结果
│   ├── payload/             unshield 解出的 217 个安装文件
│   └── appx/kb_x64/CC/      Keyboard.appx 展开后的 native/托管模块
├── acpi/                    从目标机取回的 DSDT / SSDT 与诊断输出
├── evidence/                REA 分析证据包
└── 07_ControlCenter/        原始安装包（未修改）
```

## 分析与测试边界

**分析机（本项目所在机器）**：全程未做任何硬件操作。

* 没有安装或加载任何驱动；
* 没有使用 pacman / 系统 pip，`.NET` 工具用
  `dotnet tool install --tool-path tools/dotnet-tools` 装在工作目录内，
  再由 `dsenv.sh` 把 `HOME` / `TMPDIR` / `XDG_RUNTIME_DIR` 重定向到工作目录；
* `linux-demo` 默认不打开 `/dev/hidraw`，`--commit` 才是唯一写路径。

**测试机（SSH 连的 HASEE CNH5S）**：在用户明确授权后做过真机测试。

* 逐键 demo 只做了只读探测（发现设备不存在，未发送任何报文）；
* ACPI 部分加载过自建探针模块，向 `_DSM(103/39)` 发过若干条写入；
* 模块已卸载，`lsmod` 干净；写入不落盘，**重启即恢复原状**。

## 主要未决项

1. `InitPerkeyIo` 里的 `0xff89` 立即数含义未确证（推断为 usage page 过滤）；
   demo 用 report descriptor 解析规避，不依赖它。
2. ~~分区 RGB 的 `_DSM(103)` 写入被固件 ack 但不生效~~ —— **已解决**
   （2026-12-01）：载荷必须是嵌套 `Package{Buffer(256)}`，
   见 [`clevo-led/README.md`](clevo-led/README.md) 与
   [真机测试记录.md](真机测试记录.md) §6。真机已验证改色/开关/亮度。
3. 逐键 demo 尚未在任何真实逐键键盘上验证——本机与测试机都没有该硬件。
4. 灯条（`0xF3`）、Logo（`0xF6`）与效果模式编码已读出，本机无对应硬件，未实测。
