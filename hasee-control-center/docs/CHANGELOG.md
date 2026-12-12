# 变更记录

## 2.0.1（当前）

- 修复窗口标题栏中常驻旋转的 `Gtk.Spinner` 被误认为“设置图标”的问题；现在只在真正执行应用/刷新时短暂显示。
- 修复第一次点击“应用更改”可能被后台状态轮询吞掉的问题：轮询与用户操作改为独立工作线程，应用不再等待轮询结束。
- 新增 Intel Pstate 状态、预览、安全钳位与修改：max 10–100%、min 5–max%，Turbo 与 EPP 可设置；内核强制平台下限时作为有效钳位提示并保存实际值。
- 性能模式切换按预设覆写 Pstate：静音 40/5/禁 Turbo/power，节能 60/8/禁 Turbo/power，娱乐 90/10/Turbo/balance_performance，性能 100/20/Turbo/performance。
- 键盘灯光页新增 GTK4 颜色选择器（`Gtk.ColorDialogButton`），与 HEX 输入和预设色块双向同步。
- 界面分为“概览”“性能与风扇”“键盘灯光”三页；性能、Pstate、风扇集中在性能页。
- 修复升级时旧 `__pycache__` 因源码 mtime/大小相同而被误用的问题；安装脚本清理包内缓存并刷新源码 mtime。
- 新增 32 项后端/固件/IPC/Pstate 回归测试，以及 GTK4 分页、颜色选择器、轮询竞态和首次点击测试。

## 2.0.0

- 合并 clevo-ctl 与 clevo-led，提供统一 CLI 与 GTK4 GUI。
- 通过 root 后台服务和 Unix socket 实现普通用户控制；原始 ACPI 设备保持 root + CAP_SYS_ADMIN。
- DKMS、systemd/SysV、polkit、Debian 双包与兼容入口。
