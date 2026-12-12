# 验证记录

验证日期：2026-12-08（2.0.1 更新）。此文档随交付更新，区分模拟测试、系统测试和真实硬件测试。

## 本地软件验证

开发机：Arch Linux x86_64，Linux 7.3.7-arch1-1，Python 3.14，GTK4 4.24。为项目创建 `.venv`，通过 `--system-site-packages` 复用发行版 PyGObject；不安装宿主驱动、服务或系统包。

- 原有两个项目和历史驱动包保持原样。
- Python 协议/固件编码/状态文件/IPC/CLI 回归测试使用标准库 unittest。
- 测试覆盖 532 字节 ioctl ABI、tach 大端解析、LED 颜色字节序与亮度低字节、四性能模式、曲线偏移和斜率、固定端点及全部区间校验、保持安全风扇模式、恢复顺序、无效输入零写入、权限拒绝、消息上限、缺硬件诊断、状态文件原子保存和旧 LED CLI 入口。
- `--demo` 是显式的内存后端；真实设备不存在时不会自动使用演示数据。
- 2.0.1 增加 Pstate 状态/预览/钳位/写回测试、内核下限有效钳位测试、GUI 分页/颜色选择器/首次点击竞态测试。GUI 测试模拟“状态轮询正在进行”时点击应用，验证第一次点击即被接受。

## Debian VMware 验证环境

用户指定的虚拟机：172.16.7.4，Debian 13 trixie x86_64，Python 3.13.5，GTK4 4.18.6，DKMS 3.2.2，SysV init。运行内核 6.12.118+deb13-amd64，同时安装了 6.12.107+deb13-amd64 的 headers。原先安装有 clevo-kbd/clevo-ctl 1.0.0。

为无头 GUI/构建验证安装了 xvfb、pkg-config（及发行版解析出的相关依赖）。使用系统 SSH 工具访问，凭据不写入交付物。

VMware 完成 2.0.0 初始安装、权限检查与无硬件诊断；DKMS 为 6.12.107 与 6.12.118 构建安装。2.0.1 的升级、Pstate 与真实硬件验证在实体机完成；驱动保持 2.0.0，因此应用升级不需要重启。

## 实体机 HASEE CNH5S（2.0.1）

通过 SSH 在实体机验证：

- 运行 2.0.1 应用包，服务与 `/dev/clevo_kbd` 正常；GUI 在真实 X11 会话截图中正确显示真实风扇读数、键盘上次设置、Pstate 当前值。
- `pstate preview --max 1 --min 100` 只读返回安全钳位 max 10/min 10，没有写入。
- `pstate set --max 70 --min 15 --no-turbo off --epp performance` 实际写入并读回：no_turbo 0、max 70、min 17、EPP performance。内核把 min 15 提升到该平台下限 17，程序将其作为“内核/固件进一步调整”提示，而非失败。
- 已恢复原值：no_turbo 1、max 100、min 17、EPP power。
- 验证性能模式覆写 Pstate：`perf performance` 后读到 no_turbo 0、max 100、min 20、EPP performance；`perf powersave` 后读到 no_turbo 1、max 60、min 17（内核下限）、EPP power。随后恢复原 Pstate。
- 最终安装包重新安装成功，服务报告 2.0.1；旧版 GUI 进程需要关闭重开才能加载新界面。
- 升级过程中发现并修复了旧 pyc 被误用的问题：安装脚本清理包拥有的 `__pycache__` 并刷新源码 mtime；2.0.1 服务确认报告新版本。

实体机验证只使用了应用包与只读 GUI 截图；未在 GUI 中执行需要 polkit 的写入（写入路径已通过同服务的 root CLI 验证）。风扇/灯光实际控制仍建议由用户在真机上做一次回归。

## 无法由虚拟机证明的事项

VMware 的 DMI 为 VMware20,1，**没有 `_SB.DCHU` 或 `/dev/clevo_kbd`**。因此：

- DKMS 编译/安装成功不等于真实 EC 操作成功。
- 在该 VM 加载模块返回 ENODEV 是预期，不应隐藏或描述为已经完成硬件验证。
- 真实风扇转速、声音、温度变化、灯光显示、Fn键联动和固件模式效果仍须在目标 HASEE CNH5S 上验收。
- 硬件协议依据原项目对 CNH5S 的实测结论；本次新 Python 实现和权限架构的软件测试不代替新版本真机回归。

## 真机验收建议

安装并重启后，以普通用户依次查询状态、将性能设置为期望档位、切自动/满速后恢复自动、设置小幅正偏置并还原，再测试静态RGB、1–4档亮度、开关灯。确认GUI与CLI一致，之后才显式启用开机恢复。不要把 `custom` 曲线模式当作日常功能。该步骤没有在无EC的VM内伪造执行结果。
