# 安装、升级与维护

## 依赖与安装

目标测试系统为 Debian 13 trixie amd64，Python 3.13、GTK 4.18、DKMS 3.2.2。应用不包含浏览器内核，不依赖 Electron 或 Web 服务。发行版必须有 Python 3.11+、PyGObject 和 GTK4；CLI/服务自身只使用 Python 标准库。

```sh
sudo apt install linux-headers-amd64
sudo apt install ./clevo-kbd-dkms_2.0.0_all.deb ./hasee-control-center_2.0.1_all.deb
```

应用包和内核源码包均为 `Architecture: all`：用户态是 Python，内核模块在安装目标机通过 DKMS 构建，因此没有夹带绑定开发机内核的预编译 `.ko`。实际协议针对本仓库逆向出的 Clevo/Insyde 机器，不表示任意架构或任意笔记本均受支持。

本地开发机没有安装新系统驱动和服务；构建及安装测试在用户授权的 VMware 虚拟机内完成。SSH 凭据不写入源码、文档、安装包或源码归档。

## 从旧项目升级

新应用替换 `clevo-ctl` 和 `clevo-kbd` 两个旧包，安装后提供新的 `clevoctl`、`ledctl` 兼容入口。原始源码和历史 `.deb` 保留在上级的 `PART_FAN/` 与 `PART_LED/`，不改写它们。

- 旧 `/etc/clevoctl/` 配置保留，不自动把未校验的旧曲线切换进新的开机恢复。
- 旧 `/etc/rc.local` 与用户其他启动设置保留。请检查其中是否有旧 `clevoctl apply` 挂钩。新 `clevoctl apply` 兼容入口遵循新服务的开机恢复开关，关闭时不下发设置；新 `hasee-control apply` 为用户主动的手动恢复。
- 新状态位于 `/var/lib/hasee-control/state.json`，默认关闭开机恢复。先通过新界面/CLI 设置需要的性能、风扇和灯光，再启用恢复。
- 升级可能遇到旧包自身的卸载脚本卸载旧模块；新包不会强行卸载正在使用的模块。已经加载的旧内核代码不会因为磁盘上替换模块而自动更新。**完成旧版本迁移后建议重启一次**。
- `/usr/local/bin` 如果有用户以前手动安装的同名 CLI，它可能遮蔽 `/usr/bin` 中的新入口。用 `command -v clevoctl ledctl` 检查；新入口都可通过 `/usr/bin/clevoctl`、`/usr/bin/ledctl` 明确调用。

旧曲线备份仍可导入，但要显式使用 `--expert`，且新版本不自动切 `custom`。日常使用不建议启用该模式。

## 启动服务

systemd：

```sh
sudo systemctl status hasee-control.service
sudo systemctl restart hasee-control.service
journalctl -u hasee-control.service -b
```

SysV init：

```sh
sudo service hasee-control status
sudo service hasee-control restart
```

安装器会按目标 init 系统启用服务。服务在没有 ACPI 节点时也会运行，允许普通用户得到硬件诊断，而不是因模块加载失败反复崩溃。

## Intel Pstate

性能页可查看并修改 `max_perf_pct`、`min_perf_pct`、`no_turbo` 与 EPP。界面和服务端都会钳位：

- `max_perf_pct`：10–100；
- `min_perf_pct`：5–max；
- 写入时按内核要求调整顺序，写回后读回。

某些 CPU 会由内核强制更高的下限（本机 CNH5S 实测为 17%）。此时请求仍视为成功，状态中会显示“内核/固件进一步调整了 Pstate”的提示，并保存实际生效值。其他电源管理程序也可能随后覆盖；刷新状态会显示真实读数。

切换性能模式会用预设覆写 Pstate。只想改固件时使用 `hasee-control perf <模式> --no-os`。SSH 用户如需 GUI/CLI 写入，仍需按“授权规则”显式加入 `hasee-control` 组；Pstate 预览属于只读操作。

## 授权规则

策略文件允许本机 active 桌面会话直接控制，并拒绝 inactive/非本机会话默认写控制。读取有限的温度/状态和已保存设置信息不需要该授权。Linux Unix socket 的 `SO_PEERCRED` 提供客户端 UID/GID/PID，用户不能通过 JSON 指定身份；polkit 校验使用 PID、进程启动时间和 UID 三元组。

需要 SSH/headless 控制时，管理员执行：

```sh
sudo usermod -aG hasee-control xian
```

重新登录后测试。该组不是 sudo 组，只授权服务中预定义的风扇、性能和灯光操作，不能发送原始 ACPI、写任意文件或执行命令。取消授权可执行 `sudo gpasswd -d xian hasee-control`。

GUI 应以普通用户运行，`sudo hasee-control-center` 会被拒绝。CLI 允许管理员诊断，但日常无需 sudo。

## DKMS 与内核升级

```sh
sudo dkms status
uname -r
sudo dkms autoinstall
modinfo clevo_kbd
ls -l /dev/clevo_kbd
```

正确状态应显示 `clevo-kbd/2.0.0` 已为运行内核安装，应用版本为 `2.0.1`，且设备为 `root:root 0600`。不要通过 `chmod 666 /dev/clevo_kbd`、添加 uaccess 原始 ACPI 权限或 setuid 解决 GUI 权限，统一服务已提供普通用户接口。

模块只在 `_SB.DCHU` 存在时注册设备。VMware 不提供该方法，`modprobe clevo_kbd` 返回 `No such device` 属于预期。DKMS 构建成功与硬件加载成功是两项不同结果。

如果启用 Secure Boot，按发行版 DKMS 签名流程登记 MOK 并重启确认；构建成功但签名不被接受时，模块仍无法加载。不要为了加载模块而盲目关闭系统安全机制。

DKMS 为安装了对应 headers 的每个目标内核构建。未来内核 API 发生破坏性变化时仍可能需要源代码适配；请检查构建日志，不要只看 `.deb` 是否安装成功。

## 排查

| 现象 | 检查与处理 |
| --- | --- |
| 后台服务未运行 | 查看对应 init 的服务状态；SysV 日志及 systemd journal；不要以 root 打开 GUI |
| `/dev/clevo_kbd` 不存在 | 查看 `dkms status`、内核 headers、`modprobe clevo_kbd` 与内核日志；确认目标机有 DCHU ACPI |
| 当前会话无控制权限 | 本机活动桌面 polkit 是否可识别；SSH/headless 用户需显式加入 `hasee-control` 组 |
| 性能切换后风扇模式变化 | 固件自身会耦合修改风扇模式；先设置性能，再设置风扇模式 |
| EPP 未提供/写入失败 | 固件模式可能已经生效；查看状态中的 warnings，检查 pstate 驱动以及其他电源管理程序是否覆盖 EPP |
| 灯光状态与界面不一致 | 界面仅显示上次应用设置，Fn 热键或其他程序修改无法读回；主动重新应用期望设置 |
| 命令通信超时 | 操作可能已生效，先刷新/查询状态；客户端不会自动重试写入 |
| 动态灯效或分区无变化 | Kb_Type=6 的该台 CNH5S 实测只有统一颜色；菜单保留固件功能不代表所有键盘支持 |

## 卸载

```sh
sudo apt remove hasee-control-center clevo-kbd-dkms
```

先停止统一服务再移除驱动；程序包的维护脚本负责服务和 DKMS 生命周期。移除软件不会替你改变当前固件风扇或灯光状态。需要恢复自动调度时在卸载前执行 `hasee-control fan mode auto`，按需恢复性能模式和偏置。手动创建的旧配置、用户曲线备份和源代码不会由应用擅自删除。`apt purge` 用于清除 Debian 管理的配置，状态保留/清理策略请以本版本维护脚本及验证记录为准。
