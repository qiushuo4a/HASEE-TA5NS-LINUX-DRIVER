# 开发说明

## 架构

```text
普通用户 GTK4 GUI / hasee-control / clevoctl / ledctl
          │ 有上限的 JSON line / Unix socket
          ▼
/run/hasee-control/control.sock
  SO_PEERCRED → UID/GID/PID → polkit active 会话或显式 hasee-control 组
          │ 参数白名单、类型/范围/额外字段验证、单个串行硬件锁
          ▼
Python root 服务 → 固定 sysfs EPP / 原始 ioctl
          ▼
/dev/clevo_kbd (0600 root, CAP_SYS_ADMIN)
          ▼
clevo_kbd.ko (DKMS, mutex) → _SB.DCHU._DSM → 固件 EC
```

GUI/CLI 不直接加载模块、不创建 root 子进程、不调用用户提供的 shell、不持有 sudo 密码。root 服务用 `python3 -I` 启动，忽略 `PYTHONPATH`、用户 site-packages 和当前工作目录的导入，入口仅加入安装目录。

Python 标准库实现结构校验、Unix IPC、状态文件、策略检查和 ioctl；只有 GUI 需要 PyGObject/GTK4。服务不是网络服务器，没有 TCP 监听。

## 模块职责

- `protocol.py`：公共操作名、必需/允许字段、严格布尔/整数范围、RGB/模式/曲线校验。客户端和服务都验证；客户端验证不代替服务检查。
- `transport.py`：保持旧 532 字节 ioctl 结构，真实驱动和明确 opt-in 的内存演示实现。
- `core.py`：协议编码、固件读回、CPU EPP/Pstate、设置原子保存和按顺序恢复。不接受客户端文件路径。
  Pstate 用户输入在服务端钳位，写入顺序避免 intel_pstate 拒绝 max < min；内核强制下限作为“有效钳位”记录，不当作失败。
- `daemon.py`：socket、有界消息/并发、真实对端身份、polkit、串行硬件操作和进程锁。
- `client.py`：普通用户 IPC；响应中断时不重发操作，明确报告结果未知。
- `cli.py`：统一/兼容命令、JSON 输出、仅在用户进程中读写曲线备份。
- `gui.py`：原生 GTK4，单后台工作线程与主线程 GLib 更新；轮询不覆盖未应用编辑。

## 通信契约

请求单行 UTF-8 JSON，最大 32768 字节：

```json
{"op":"fan.offset","args":{"percent":20}}
```

成功：`{"ok":true,"data":{...}}`；失败：`{"ok":false,"error":{"code":"permission","message":"..."}}`。一条连接只接受一个请求；不允许客户端指定 UID 或服务器文件路径。客户端默认超时 15 秒，每次连接不重试，服务最多同时处理 16 个客户端连接并串行执行核心操作。

公共操作：`status`、`perf.set`、`pstate.preview`、`pstate.set`、`fan.mode`、`fan.offset`、`led.set`、`led.zone`、`fan.curve.export/import/set`、`fan.reset`、`fan.dust.run/status`、`settings.restore`、`restore`、`dump`。`pstate.preview` 是只读预览；`pstate.set` 与其他写入一样需要本机活动会话或显式组授权。`raw` 仅 root 对端可调用，普通用户即使拥有控制组也不能使用。

状态读包含当前固件模式、遥测和上次应用记录。`led.hardware_readback=false`，LED 颜色/亮度绝不包装成固件实时读回。`fan.offset_source=last_applied` 同样表示记录，`applied_this_session` 可供调用者区别服务本次启动是否已下发。

## 继承的固件协议

源自上级两个项目的逆向结果，UUID 为 `93f224e4-fbdc-4bbf-add6-db71bdc0afad`。`_DSM` 第四参数必须是包含 256 字节 Buffer 的一元素 Package；32 位 command word 是该 Buffer 最前四字节，不带 Windows ACPI 对象头。

- FN12 / PK0C：tach 在 `[2+2n]` 两字节**大端**；占空比 `[0x10+3n]`，温度 `[0x12+3n]`。
- FN13 / PK0D：风扇数量 `[12]`，风扇模式 `[14]`，键盘类型 `[15]`，四点曲线 `[16+8n]`，温度/占空比交错。
- FN121：高字节为子命令。风扇模式 sub1、偏置 sub14、性能 sub25、出厂曲线 sub34、除尘 sub41。
- 性能模式应用值 quiet=0、powersave=1、performance=2、entertainment=3；写入后通过 FN4 受限 `FCMD=0xD8, FDAT=0` 事务读回。
- LED FN103：颜色 `0xFzBBRRGG`；亮度 `0xF40000xx`，xx 分别是 0/47/95/143/191。实际沿用原工具的已验证**低字节**编码，关灯使用亮度0；使能掩码 `0xE0071000`。
- 曲线 FN14：前两字节留0，四点仅中间两点可写，三个斜率用原始占空比差/温度差乘16，四舍五入并按小端16位编码。校验全部三个区间及固定端点，写后读回，不自动切 custom。

原模块 ABI：`sizeof(struct clevo_kbd_io)=532`，`acpi_status` 偏移264，`out` 偏移276，ioctl `0xC2144B01`。新驱动维持结构不变，因此协议不依赖某一个编译时内核版本。原始传输增加 CAP_SYS_ADMIN 和 mutex，避免普通用户任意发送固件命令。

## 设置与恢复

状态为服务拥有的 `/var/lib/hasee-control/state.json`，schema1。新增 `pstate_custom` 保存手动 Pstate 配置；性能模式切换会清除它，恢复时先套用模式预设再套用手动配置（如果存在）。临时文件在同目录以0600创建，写入并 fsync 后 `os.replace`，再同步目录。服务启动先校验内容；格式损坏、不支持的值、不稳定的 custom/maxq 模式会导致放弃自动恢复并给出诊断。

`restore_enabled` 默认 false。显式启用后，重启服务或开机会恢复成功保存的性能、风扇模式、正向偏置、灯光。性能的 `--no-os` 选择也保留，避免恢复时意外覆盖 EPP。固件性能切换会修改风扇策略，因此必须先设置性能。高级 custom/maxq 尝试不会进入持久恢复配置。

保存的是全系统硬件设置，多用户界面共享同一套设备；不是每个桌面的独立配置。程序会报告部分失败或无法确认的写入，不做可能增加硬件写次数的自动回滚/重发。

## 本地开发

```sh
python3 -m venv --system-site-packages .venv
PYTHONPATH=python .venv/bin/python -m unittest discover -s tests -v
PYTHONPATH=python .venv/bin/python -m hasee_control.gui --demo --smoke-test
python3 packaging/build_deb.py
```

无头 GTK 测试可在 Debian 上使用 `xvfb-run -a env GSK_RENDERER=cairo ...`。系统 `python3-gi`、`gir1.2-gtk-4.0` 是运行依赖；不要在普通 venv 中盲目 pip 安装 PyGObject 来代替发行版 GI 库。项目 venv 通过 `--system-site-packages` 复用它们。

构建器只装配文件和调用 `dpkg-deb`，不需要root，不在构建过程中加载模块或安装系统服务。DKMS 的编译及安装属于目标机安装阶段。维护脚本的服务启动支持 systemd 与 SysV；SysV 通过单独 helper 校验 PID、命令行与进程锁，避免陈旧 pidfile 误杀其他 Python 进程。systemd 单元在 `ProtectKernelTunables=yes` 下额外放行 `/sys/devices/system/cpu/intel_pstate`。安装脚本会清理旧版本的 `__pycache__` 并刷新源码 mtime，避免时间戳与文件大小相同的旧 pyc 在升级后被误用。

## 验证边界

模拟后端用于确定性协议/界面/状态测试，不会因真实硬件失效自动启用。单元测试覆盖编码、字节序、参数越界、曲线斜率/安全模式、持久化和无授权写入。虚拟机验证实际 Debian 安装、系统服务、普通用户访问与 DKMS 编译。只有目标笔记本上可验证温度、风扇声音、LED效果、Fn键和真实电源策略。
