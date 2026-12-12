# 神舟控制中心 · Hasee Control Center

将本工作区的 `PART_FAN/clevo-ctl` 与 `PART_LED/clevo-led` 合并为一个轻量 GTK4 应用，同时提供统一命令行。版本 **2.0.1**，GPL-2.0。原有项目和逆向资料保留原样，新代码全部在此目录。

## 提供的功能

- 四档固件性能模式：静音 `quiet`、省电 `powersave`、性能 `performance`、娱乐 `entertainment`；同步 Linux CPU EPP/Pstate，支持仅改固件。
- 预览并修改 Intel Pstate（max/min 百分比、Turbo、EPP），用户数值在界面和服务端双重安全钳位；切换性能模式时按预设覆写 Pstate。
- CPU/GPU 风扇温度、占空比、tach 原始计数和**估计** RPM；自动、满速、常规、强冷模式及 0–100% 正向风量偏置。
- 键盘背光开关、四档亮度、RGB/HEX 颜色、系统颜色选择器、颜色预设、固件灯效与分区颜色。
- 普通用户运行 GUI 和 CLI。小型 root 服务负责固定的硬件操作；原始 ACPI 设备不对普通用户开放。
- 可选开机恢复，按「性能 → 风扇模式 → 偏置 → 灯光」顺序应用。默认关闭，不会在首次安装时下发风扇或灯光默认值。
- 两个 Debian 包：统一应用与 DKMS 驱动源码。内核升级后由 DKMS 为新内核重新编译。
- `clevoctl`、`ledctl` 兼容入口，主要日常子命令保持可用。新脚本推荐使用 `hasee-control`。

![GTK4 概览页](docs/gui-overview.png)

[性能与 Pstate 页](docs/gui-performance.png) · [键盘灯光与颜色选择器](docs/gui-led.png)

## 安装（Debian 13 / 兼容 Debian 系统）

将 `dist/` 中两个 `.deb` 放在同一目录，执行：

```sh
sudo apt install linux-headers-amd64
sudo apt install ./clevo-kbd-dkms_2.0.0_all.deb ./hasee-control-center_2.0.1_all.deb
```

**管理员权限只用于安装软件、模块和服务。日常使用不需要 sudo。** 安装后从应用菜单打开「神舟控制中心」，或执行：

```sh
hasee-control-center
hasee-control status
hasee-control perf performance
hasee-control pstate                   # 查看 Intel Pstate
hasee-control pstate preview --max 70 --min 15
hasee-control pstate set --max 70 --min 15 --no-turbo off --epp performance
hasee-control fan mode auto
hasee-control fan offset 10
hasee-control led color 121 184 232
hasee-control led bright 3
hasee-control led off
```

缺少运行内核的头文件时，安装精确版本 `linux-headers-$(uname -r)` 后运行 `sudo dkms autoinstall`。使用非 Debian 内核时，安装其发行版对应的 headers 包。DKMS 不保证未来不兼容的内核 API 永远无需修改；它负责按内核版本构建，而不是复用旧 `.ko`。

安装程序支持 systemd 与 SysV init。详细安装、升级、卸载和排查见 [安装与维护](docs/INSTALL.md)。虚拟机中没有笔记本 EC/ACPI，出现「硬件暂不可用」是预期情况，不能据此判断真机驱动失效。

## 普通用户权限

本机**活动桌面会话**通过 polkit 的 `org.reahasee.control-center.control` 策略直接获得控制权限，无需以 root 运行 GUI，也不要求每次输入密码。

对于 SSH、没有可用 polkit 活动会话的轻量桌面，或需要长期后台控制的用户，由管理员显式授权：

```sh
sudo usermod -aG hasee-control "$USER"
# 然后重新登录，再运行 hasee-control。
```

组成员可控制本机风扇、性能与灯光；不要随意加入不受信任的账号。设备 `/dev/clevo_kbd` 仍为 `0600 root:root`，内核原始 ioctl 另要求 `CAP_SYS_ADMIN`。命令行通过后台服务的白名单 API 操作，不靠 setuid、全局 sudoers 放行、任意 shell 或开放 ACPI 设备权限。读取状态不需要写控制授权。

## GTK4 界面

以原生 GTK4 控件分三页显示：**概览**、**性能与风扇**、**键盘灯光**。未应用的编辑不会被自动刷新覆盖。调整选项后点击右上角「应用更改」；刷新每 2.5 秒进行一次，拖动滑块不会连续向 EC 写入。后台轮询与用户操作使用独立工作线程，轮询不会吞掉第一次「应用更改」；状态图标只在真正应用时短暂显示。

- 温度、占空比和风扇模式来自固件读回。
- 性能页提供 Pstate 预览：max/min 滑块、Turbo 开关、EPP 下拉。安全范围为 max 10–100%、min 5–max%；服务端还会再次钳位并读回。部分平台会施加更高的下限（本机 CNH5S 实测最低 17%），此时操作成功并显示“内核进一步调整”的提示，而不是报失败。
- 切换性能模式会把 Pstate 覆写为预设：静音 40/5/禁 Turbo/power，节能 60/8/禁 Turbo/power，娱乐 90/10/Turbo/balance_performance，性能 100/20/Turbo/performance。手动 Pstate 设置会在性能模式切换时被覆盖，这是刻意的模式语义。
- RPM 采用 `1000000 / tach` 的原项目估计公式，界面标记为估计值，尚无精确转速标定。
- **LED 颜色/亮度没有硬件读回接口**，只展示上次成功应用并保存的设置，首次使用显示「尚未设置」。通过 Fn 热键或其他程序改变灯光后，该记录可能与实际状态不同。
- 固件模式切换会同时改变风扇策略，因此应用多项设置时先设置性能、再设置风扇。
- 无硬件或服务未启动时显示诊断，绝不自动切换成模拟数据。

独立演示（不访问硬件、无需服务）：

```sh
hasee-control-center --demo
hasee-control --demo status
hasee-control --demo --json led color 20 180 240
```

每次新的 CLI `--demo` 进程有独立内存状态，GUI 演示在该窗口生命周期内保留修改；演示不写入系统状态。

## CLI 参考

全局选项必须放在子命令前。`--json` 输出结构化数据，`--dry-run` 只校验并打印计划，**不访问硬件**。

```sh
hasee-control --help
hasee-control --json status
hasee-control monitor 2                  # 两秒一次，Ctrl-C 退出
hasee-control perf                      # 查看当前状态
hasee-control perf quiet --no-os        # 仅改固件，不动 EPP/Pstate
hasee-control fan mode auto             # auto|max|normal|turbo
hasee-control fan offset 20             # 正向增加20个百分点的占空比偏置
hasee-control led on
hasee-control led bright 4              # 1..4，严格验证范围
hasee-control led color 0 255 120
hasee-control led zone left 255 0 0
hasee-control led mode breath           # 固件/键盘支持时有效
hasee-control pstate preview --max 1 --min 200   # 只读预览，显示钳位结果
hasee-control pstate set --max 70 --min 15 --no-turbo off --epp performance
hasee-control boot enable               # 开机恢复上次成功设置
hasee-control boot disable
hasee-control boot status
hasee-control apply                     # 手动重放已保存设置
hasee-control --dry-run fan offset 15
```

进程退出码：`0` 成功，`1` 服务/权限/硬件/文件错误，`2` 参数无效或功能不支持，`3` 已获得状态但硬件不可用，`130` 用户中断。写入过程通信中断时结果可能未知，不会自动重试，请先刷新状态。

高级诊断和曲线备份：

```sh
hasee-control fan curve
hasee-control fan curve save curve-backup.json
hasee-control fan curve load curve-backup.json --expert
hasee-control fan curve set --cpu 60:50,80:90 --expert
hasee-control fan dust status
hasee-control fan dust run
hasee-control fan reset --expert
hasee-control dump
# 原始 ACPI 接口只给管理员保留；普通用户的 raw 请求由服务拒绝。
sudo hasee-control raw 13 0
```

备份写入发生在调用者权限内，不由 root 服务读写调用者提供的路径；`save` 不覆盖已有文件。新 JSON 备份和原 `clevoctl fan curve save` 的三风扇槽位文本备份均可读取。温度四点必须递增、占空比不得下降、首尾点必须匹配当前硬件。写曲线**不会自动切换到 custom**。

## 已知硬件限制

原项目只在 **HASEE CNH5S / Insyde BIOS 1.07.11THZX5 / Kb_Type=6** 上完成过硬件验证，新实现继承其协议结论：

1. `custom` 风扇模式会在温度稳定时持续升速，`maxq` 未被该机型采用。GUI 不提供这两个选项；CLI 显式 `--expert` 才允许尝试，且不会将它们加入开机恢复。正常使用选择自动/固件预设或风量偏置。
2. `auto` 不使用 PK0E 自定义表，因此不能将自定义曲线编辑描述为已实现可靠闭环调速。CLI 保留曲线备份/恢复和研究功能。
3. Kb_Type=6 的该台实测键盘只有整块统一颜色；分区和部分动画只对支持的硬件有可见效果。SCMD 确认接收不代表键盘一定支持相应灯效。
4. 固件性能模式重启后会复位；可显式启用开机恢复。曲线可能持久保存在固件中，因此写曲线前请备份。
5. 实体机验证见 [验证记录](docs/VALIDATION.md)；VMware 没有目标 ACPI `_SB.DCHU`，只能验证构建、权限和 GUI 逻辑，不能替代真机散热/灯光验证。

完整验证范围见 [验证记录](docs/VALIDATION.md)，架构和协议说明见 [开发文档](docs/DEVELOPMENT.md)，版本变化见 [变更记录](docs/CHANGELOG.md)。

## 从源码运行与构建

```sh
cd hasee-control-center
python3 -m venv --system-site-packages .venv
.venv/bin/python -c 'import gi; gi.require_version("Gtk", "4.0")'
PYTHONPATH=python .venv/bin/python -m hasee_control.gui --demo
PYTHONPATH=python .venv/bin/python -m unittest discover -s tests -v
python3 packaging/build_deb.py
```

PyGObject 复用发行版的 `python3-gi`，GTK4 使用系统库，不用 pip 编译整套 GTK。只需安装/构建 `.deb` 时不要求虚拟环境，也不要求在线 Python 包下载。项目开发 venv 位于此目录的 `.venv/`，不会进入安装包或源码发布压缩包。

目录结构：

```text
bin/                    CLI、GUI、clevoctl/ledctl 兼容入口
python/hasee_control/   IPC、授权服务、硬件协议、GTK4 界面
python/daemon.py        python -I 隔离启动的服务入口
kernel/                 保持旧 ioctl ABI 的 clevo_kbd 模块
packaging/              DKMS / Debian 构建和安装脚本
 data/                  桌面入口、图标、polkit、服务与设备规则
tests/                  参数边界、编码、持久化、IPC 与权限回归测试
docs/                   安装、开发、验证说明与演示截图
dist/                   两个 .deb、源码归档、校验和
```
