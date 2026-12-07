# PART_FAN —— HASEE / Clevo 风扇调度 + 系统性能模式（Linux）

输入：`07_ControlCenter/`（ControlCenter 3.0 安装包里的风扇、节能、FnKey 组件）
+ 键盘灯项目 `PART_LED/` 打通的 `\_SB.DCHU._DSM` 传输层
产出：一个纯用户态程序 `clevoctl`（风扇曲线 / 风扇模式 / 四档系统性能模式），
以及一份从 Windows 二进制 + DSDT 反推出来的完整协议说明。

## 文档

| 文件 | 内容 |
| --- | --- |
| [`clevo-ctl/README.md`](clevo-ctl/README.md) | **建议从这里开始**：协议推导（`_DSM` 分发表、`PK0C/PK0D/PK0E` 载荷、`SCMD` 子命令、EC 寄存器）、用法、坑、安全说明 |
| [`真机测试记录.md`](真机测试记录.md) | 在 HASEE CNH5S 上的实测原始记录（含两次失败的读数解读与一个写坏的曲线） |

## 一句话结论

风扇和性能模式**没有**自己的新通道，全部复用键盘灯那条 `_DSM`：

| 功能 | 入口 | 实测 |
| --- | --- | --- |
| 风扇转速 / 占空比 / 温度 | `_DSM(fn=12)` → `PK0C` | ✅ 占空比温度准确，转速寄存器是**倒数**（见下） |
| 风扇模式 | `SCMD(121, sub=1, mode)` | ✅ `max` 实测明显变响，回读 `0x10` |
| 自定义风扇曲线 | `_DSM(fn=14)` → `PK0E` | ✅ 写入后回读一致，可逐字节备份/还原 |
| 系统性能模式（静音/省电/性能/娱乐） | `SCMD(121, sub=25, mode)` | ✅ 四档往返，固件回读 + EPP 同步 |

最大的三个反直觉发现：

1. **`RPM1/RPM2/RPM3` 不是每分钟转数**，是 tach 周期计数：风扇越快数值越小
   （35% 占空比 → 989；100% → 414）。厂商 App 把它当 rpm 显示，在满速时会显示
   414，属于厂商侧读数缺陷。
2. **固件会把"性能模式"和"风扇模式"耦合**：切 `perf quiet` 后 EC 风扇模式会变成
   `0x80`，切 `performance` 变成 `0x08`。所以要先定 perf、再调 fan mode。
3. **性能模式不持久、风扇曲线持久**。完全关机实验：写 `performance` 后断电，
   开机回读是 `entertainment`；而用户的自定义风扇曲线逐字节保留。
   BIOS 那个 AppSettings 变量由 Insyde 专有驱动写，`_DSM` 里没有入口，
   且即使写了也没人应用（Windows 上靠 `dchuservice` 开机下发）。
   所以正确做法是 `/etc/clevoctl/perf` + SysV 开机脚本。

## 30 秒上手

```sh
sudo modprobe clevo_kbd            # 传输层（PART_LED 的 DKMS 包已装）
sudo clevoctl fan status           # 占空比 / 温度 / tach / rpm~ / 曲线
sudo clevoctl fan mode max         # 满速
sudo clevoctl perf performance     # 性能模式（固件 + intel_pstate EPP）
```

安装：`sudo dpkg -i clevo-ctl/dist/clevo-ctl_1.0.0_amd64.deb`
（依赖 `clevo-kbd`）。

## 目录

```
PART_FAN/
├── README.md                  ← 本文件
├── 真机测试记录.md             真机实测原始记录
├── clevo-ctl/                 ← 交付物
│   ├── README.md              协议推导 + 用法（主文档）
│   ├── include/clevoctl.h     协议常量与 ioctl 契约
│   ├── src/                   dchu.c / fan.c / perf.c / clevoctl.c
│   ├── systemd/               开机恢复服务
│   ├── packaging/build-deb.sh 一键出 .deb
│   └── dist/                  构建好的 clevo-ctl_1.0.0_amd64.deb（Debian 上构建）
└── work/                      分析过程与中间产物（不属交付物）
    ├── extracted/             解包的 fanspeedsetting / energysave / fnkey / cc30
    ├── decomp/                ilspycmd 反编译出的 C#
    ├── probe/                 真机探针与测试脚本
    └── dist/                  上传用的源码包、Debian 构建产物
```

## 分析边界

**分析机（本项目所在机器）**：没有装任何驱动、没有动系统包；`ilspycmd` 用
`PART_LED/tools/dotnet-tools` 里的本地安装，`HOME`/`TMPDIR` 由
`PART_LED/dsenv.sh` 重定向到工作目录。

**测试机（SSH 连的 HASEE CNH5S，`xian@192.168.137.2`）**：所有写入都经用户
同意，且**先提问让其观察、再执行、再确认结果**。写入只落 EC RAM。

* 用户原有的风扇曲线在实验前用 `fan curve save` 做了字节备份，
  实验后 `fan curve load` 还原并 `diff` 验证**完全一致**；
* 性能模式测试结束后已还原为出厂的 `entertainment`；
* 最终状态：`fan mode auto (0x02)` + `perf entertainment` + EPP `balance_performance`。

## 一个重要限制

`fan mode custom`（EC `0x04`）在本机会**积分发散**：温度不变，占空比以约
0.8%/s 匀速上涨直到顶满，换任何曲线都一样。而且 `auto` 不读 `PK0E` 写的表。
所以**自定义风扇曲线这条路在本机走不通**，只能用 `fan offset` 叠加偏置
或在 BIOS 里改。详见 [`真机测试记录.md`](真机测试记录.md) §10。

## 主要未决项

1. `rpm~` 的标定常数（`1e6`）只有体感锚点，可用 `CLEVOCTL_TACH_K` 覆盖。
2. `maxq`（应用值 5）在本机写入后回读仍为 `0x02`，即该机型不支持。
3. ~~负载对比没做出温差~~ —— **已解决**：原因是 `/etc/rc.local` 里 `no_turbo=1`
   把 CPU 锁在基频。放开 turbo 后同一负载下 `quiet` 2501MHz/54°C vs
   `performance` 4100MHz/75°C，模式差异非常明确。
4. BIOS `WriteAppSettings` 不可达（专有驱动私有 IOCTL），已用 SysV 开机脚本代替。
5. 除尘功能只做了最小实现，未做听感验证。
