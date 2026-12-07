# ledkbd — Hasee / Clevo 逐键 RGB 键盘的 Linux 控制 demo

本目录是 `07_ControlCenter`（Control Center 3.0 / Keyboard `KB_Perkey_3.32.0.0`）
中键盘灯光功能的 Linux 重新实现。

**不需要内核模块，也不需要 ACPI 驱动。** 厂商的 Windows 组件最终是通过
USB HID **Feature Report** 操作 LED 控制器的，Linux 上只要能拿到
`/dev/hidrawN` 就能完成全部功能。

```
ledkbd list                 # 打印逆向得到的 118 个按键 LED 索引
ledkbd info                 # 读 MCU 固件版本 / 布局类型
ledkbd off                  # 关灯
ledkbd bright 3 2           # 亮度级别 3、速度 2
ledkbd set Esc 255 0 0      # 单个按键
ledkbd set 0x21 0 255 0     # 单个 LED 索引（十六进制也可）
ledkbd keys 255 0 0         # 整块键盘同色
ledkbd effect wave-adv --param 3 --color 0,255,128
ledkbd lightbar 176 1 4 255 0 0
```

## 安全设计：默认 dry-run

**默认不会向硬件写入任何数据。** 所有命令都会把"将要发送的报文"打印出来：

```
$ ./ledkbd set Esc 255 0 0
dry-run: 1 report(s) that WOULD be sent:
  #00 SET len=16 : CC 01 00 FF 00 00 00 00 00 00 00 00 00 00 00 00
(re-run with --commit to really send them)
```

只有在加 `--commit` 时才会真正打开设备并发送 `HIDIOCSFEATURE`。
在没有该硬件的机器上，`make check` 与所有不带 `--commit` 的命令都能正常运行，
因此本 demo 可以完整地在任意 Linux 上验证协议实现。

## 构建与测试

```sh
make            # 生成 ./ledkbd 与 ./ledkbd-selftest
make check      # 离线协议自检（不需要硬件）
make demo       # 打印若干命令会发送的报文
```

`make check` 校验的是**逐字节**的报文内容，这些期望值直接来自反编译结果，
所以它检验的是"实现是否忠实于厂商协议"，而不是"键盘是否亮"。

## 在真机上使用

1. 确认设备存在：

   ```sh
   grep -H . /sys/class/hidraw/hidraw*/device/uevent | grep 048D
   # 期望看到 HID_ID=0003:0000048D:00008910   （逐键 RGB）
   #         以及 HID_ID=0003:0000048D:00008297 （灯条）
   ```

2. 给 hidraw 节点放权限（否则只有 root 能用）：

   ```sh
   sudo cp udev/99-hasee-ledkbd.rules /etc/udev/rules.d/
   sudo udevadm control --reload-rules && sudo udevadm trigger
   ```

3. 先读一下状态，再动灯：

   ```sh
   ./ledkbd --commit info
   ./ledkbd --commit bright 2 2
   ```

如果 `info` 打印的是 `no/unknown`、固件版本也不合理，说明报文格式和这台机器
不匹配，请**先不要再发 `--commit` 写操作**，把 `/dev/hidrawN` 的 report
descriptor 贴出来再对照（见下文"报告描述符"）。

## 代码结构

| 文件 | 作用 |
| --- | --- |
| `include/ledkbd.h` | 公共 API，命名刻意对应 `perkey_api.dll` / `LineLEDAPI.dll` 的导出符号 |
| `src/ledkbd.c` | 设备发现、报告描述符解析、HID Feature Report 收发、命令表 |
| `src/keymap.h` | 从 `LedKeyboardSetting` 的 XAML 里还原出的 118 个按键 → LED 索引映射 |
| `src/ledkbd-cli.c` | 命令行前端 |
| `src/selftest.c` | 离线协议自检 |
| `udev/99-hasee-ledkbd.rules` | hidraw 权限规则 |

### 与原生 DLL 的对应关系

| Windows 导出 | 本 demo |
| --- | --- |
| `perkey_api.dll!InitPerkeyIo` | `ledkbd_perkey_init()` |
| `perkey_api.dll!SetLEDStatus` | `ledkbd_perkey_set()` |
| `perkey_api.dll!GetLedData` | `ledkbd_perkey_get()` |
| `LineLEDAPI.dll!InitLineLEDIo` | `ledkbd_lightbar_init()` |
| `LineLEDAPI.dll!SetLightBarData62` | `ledkbd_lightbar_set62()` |

## 报告描述符

驱动不硬编码报文长度，而是读 HID report descriptor，按 HID 1.11 §6.2.2
算出 `FeatureReportByteLength`：

```
FeatureReportByteLength(id) = ceil(Σ(report_size × report_count) / 8) + 1
```

（有 Report ID 时 +1。）这样即使某个 BIOS 版本把载荷加长了也能工作；
解析失败时才退回厂商 DLL 里的实测值（逐键 16 字节、灯条 64 字节）。

`make check` 里有针对该解析器的单元测试。

## 未实现的部分

* **`InsydeDCHU.dll` 的 ACPI/AppSettings 层**（把亮度/模式/逐键静态颜色写进
  固件，使 BIOS 开机动画与 EC 恢复同一套设置）。它经 `ACPI\CLV0001` /
  `AcpiBridge.sys` 的私有 IOCTL 通信，Linux 无法加载该驱动，因此没有实现。
  好消息是：实时灯效完全走 HID 通道，不依赖这一层。
  若需要持久化，见 `../逆向报告.md` 里完整的 page/offset 映射表。
* `perkey_api.dll!SetLEDStatusAll` —— 导出存在，但官方 UI 从不调用，
  载荷布局无法从调用点确定，故未使用（本 demo 改为逐键下发，与 UI 一致）。
* `HKKbdFltr.sys` / `HKClipSvc.exe`（Fn 热键 Filter 驱动）与灯光无关，未涉及。

## 许可

本目录代码为独立实现（MIT）。逆向结论来自对随附 Windows 二进制的静态分析，
详见 `../逆向报告.md`。
