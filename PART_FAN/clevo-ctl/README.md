# clevo-ctl —— Clevo / Insyde DCHU 风扇曲线 + 系统性能模式（Linux）

在神舟 CNH5S（HASEE CNH5S，Insyde BIOS 1.07.11THZX5，`FANQ = 2` 双风扇）上
**实测可用**：读风扇转速/占空比/温度、切风扇工作模式、写自定义风扇曲线、
备份/还原风扇曲线、风扇除尘、切四档系统性能模式（并联动 Linux 侧 EPP）。

```
$ sudo clevoctl fan status          # 占空比 / 温度 / 转速 / 当前模式 / 曲线
$ sudo clevoctl fan mode max        # 满速（实测风扇明显变响）
$ sudo clevoctl fan mode auto
$ sudo clevoctl perf performance    # 固件热策略 + intel_pstate EPP
$ sudo clevoctl perf quiet
```

纯用户态。内核侧复用键盘灯项目里那个通用传输层 `clevo_kbd.ko`
（`/dev/clevo_kbd`），本程序不新增内核模块。

---

## 1. 传输层：一条 `_DSM` 通吃

Windows 侧 `InsydeDCHU.dll` 只导出六个函数：

```
GetDCHU_Data_Integer  GetDCHU_Data_Buffer  SetDCHU_Data
SetDCHU_DataEx        ReadAppSettings      WriteAppSettings
```

前四个是同一个 ACPI 入口的不同包装（这一段已由键盘灯项目打通）：

```
\_SB.DCHU._DSM( Buffer(16){93f224e4-fbdc-4bbf-add6-db71bdc0afad},
                revision, FN, Package{ Buffer(256) } )
```

`FN` 决定走哪条 AML 分支（DSDT 原文）：

| `FN` 取值 | 落到哪个方法 | 用途 |
| --- | --- | --- |
| `0x01,0x05,0x06,0x08,0x09,0x0a,0x10,0x12,0x32…` | `GCMD` | 读 32 位值 |
| `0x13…0x79`（共 39 个） | `SCMD` | 写，低 32 位是命令字 |
| `0x04,0x07,0x0c,0x0d,0x0e,0x11` | `CC30` | 包收发（`PK04/PK07/PK0C/PK0D/PK0E/PK11`） |
| `0x02` / `0x03` | `CPKG` / `OCWR` | 事件包 / 超频写 |

`SCMD` 的命令字是 **`SS DD DD DD`**：高字节为子命令，低 24 位为参数。
`PK04` 是"原始 EC 事务信箱"：载荷 `[0]=1`，`[1..5]=FDAT,FBUF,FBF1..FBF3`，
`[6]=FCMD`，`[7]=重复次数`；返回 `[0..5]` 是事务后的六个 EC 寄存器。

于是**所有风扇/性能功能都不需要新内核代码**，用户态按表发调用即可。

---

## 2. 风扇遥测：`FN 12`（`PK0C`）

`PK0C` 直接把 EC 寄存器搬进 256 字节缓冲：

| 偏移 | 含义 | EC 字段 |
| --- | --- | --- |
| `[0x02]` word | 风扇1 tach | `RPM1` @EC RAM `0xD0` |
| `[0x04]` word | 风扇2 tach | `RPM2` @`0xD2` |
| `[0x06]` word | 风扇3 tach | `RPM3` @`0xE0` |
| `[0x10]` | 风扇1 占空比 0..255 | `DUT1` @`0xCE` |
| `[0x12]` | 风扇1 温度 °C |  |
| `[0x13]` / `[0x15]` | 风扇2 占空比 / 温度 | `DUT2` @`0xCF` |
| `[0x16]` / `[0x18]` | 风扇3 占空比 / 温度 |  |

### 2.1 关键坑：`RPM*` 不是 RPM，是 tach 周期计数

厂商 App 里 `Fan_CPU.rpm = array[3] + (array[2] << 8)`（**大端**，而 ACPI
`CreateWordField` 是**小端**，所以直接按小端读会得到 `0xC303` 这种垃圾值）。

但即使按大端读，它在"满速"时反而变小：

| 实测场景 | 占空比 | 该 word（大端） |
| --- | --- | --- |
| `fan mode auto` | 35% (`0x59`) | 989 |
| 自定义曲线上抬过程 | 36→40% | 989 → 873（单调下降） |
| `fan mode max` | 100% (`0xFF`) | **414** |

耳朵证实满速时风扇确实明显变快，所以这个 word 是**转速的倒数**（tach 周期）。
八点采样显示 `speed ∝ duty` 且 `word ∝ 1/speed`，关系干净。

因此本程序：

* `duty` / `temp` 是**直接读寄存器**，诚实可靠；
* `tach` 原样输出；
* `rpm~` 是**换算估计**：`rpm ≈ 1 000 000 / tach`
  （把 35% 占空比换算成 ~1011 rpm，与"平时很安静"的体感一致）。
  这是标定值不是测量值，可用环境变量覆盖：`CLEVOCTL_TACH_K=1500000`。

> 这条结论与厂商 App 冲突：如果厂商 UI 真把这个 word 当 rpm 显示，它在满速时
> 会显示 414。属于厂商侧的读数缺陷，不影响控制通路。

---

## 3. 风扇配置：`FN 13`（`PK0D`）

| 偏移 | 含义 |
| --- | --- |
| `[0x0C]` | 风扇数量 `FANQ`（本机 **2**） |
| `[0x0E]` | 当前风扇模式（EC 侧编码，见 §5） |
| `[0x10+8n]` | 第 n 个风扇的四点曲线 `T1 D1 T2 D2 T3 D3 T4 D4`（°C / 0..255） |

本机原始曲线（用户此前手工调成很消极的曲线）：

```
CPU  40°C→35%   60°C→48%   80°C→88%   100°C→100%
GPU  40°C→35%   60°C→50%   80°C→100%   95°C→100%
```

---

## 4. 写自定义曲线：`FN 14`（`PK0E`）

EC 只接受四个点里的中间两个（`T1/D1`、`T4/D4` 由 EC 守住），另外要三个斜率辅助量：

```
payload[0x02] F1T2  [0x03] F1D2  [0x04] F1T3  [0x05] F1D3
payload[0x06] F2T2  …（同理三风扇）
payload[0x0e] F1R1  [0x10] F1R2  [0x12] F1R3   （16 位小端）
payload[0x14] F2R1  [0x16] F2R2  [0x18] F2R3
payload[0x1a] F3R1  [0x1c] F3R2  [0x1e] F3R3
```

斜率按厂商公式（占空比用 0..255 原值）：

```
R12 = round((D2 - D1) / (T2 - T1) * 16)
```

### 4.1 两个必须记住的偏移坑

1. 传输层把 32 位 `value` 放在 `payload[0..3]`，所以 `T2/D2` 得从 **`value` 的
   第 3、4 字节**送出去，`payload[0..1]` 必须留 0。一开始按 `[2]` 算会把整张表
   写偏两个字节（曲线写花），现场修过一次。
2. 厂商 `Write_WMI14` 里 `R12` 的高低字节是**反的**（写时高字节在前，读时低字节
   在前），属于厂商 bug。本程序按 `F1R1 = W101` 小端语义写，与回读一致。

---

## 5. 风扇模式：`SCMD(121, sub=1, mode)`

`\_SB.DCHU.SCMD` 把应用层的 mode 映射成 EC 代码写进 `FCMD 0xD7 / FDAT`：

| 应用值 | EC 代码 | 名称 | 说明 |
| --- | --- | --- | --- |
| 0 | `0x02` | `auto` | EC 按自己存的曲线调 |
| 1 | `0x10` | `max` | 满速（实测明显变响） |
| 2 | `0x08` | `normal` | EC 侧"标准" |
| 5 | `0x01` | `maxq` | 最安静（本机写入后回读仍是 `0x02`，即**不支持**） |
| 6 | `0x04` | `custom` | 用 `PK0E` 写入的那张表 —— **本机实测会发散，勿用**（见 §5.1） |
| 7 | `0x40` | `turbo` | 强冷 |
| — | `0x80` | `silent` | EC 自己设的，出现在性能模式=quiet 时 |

`PK0D[0x0E]` 回读的是 **EC 代码**，不是应用值（写 1 回读 `0x10`，已验证）。

### 5.1 ⚠️ `custom` 在本机会发散

实测（温度全程平在 43°C）：

| 模式 | 60 秒内占空比 | 结论 |
| --- | --- | --- |
| `custom` + 任意曲线 | 35% → 41% → 48% → 55%…，约 +0.8%/s | **积分发散，直至顶满** |
| `auto` | 收敛并稳定在 36–38% | 正常 |

与曲线内容无关（换成用户原曲线同样发散）。硬件"一键强冷"按一下再关掉
会让风扇立刻降下来又慢慢爬，因为那个动作复位了 EC 的控制状态。

另外 `auto` **不读** `PK0E` 写的表（写 45°C→95% 的极端表，`auto` 下仍只衰减到
49%），所以"自定义曲线"这条路在本机不通：

| 手段 | 可用性 |
| --- | --- |
| `fan mode auto` | ✅ 稳定，用 BIOS/EC 内部曲线 |
| `fan mode custom` + 写表 | ❌ 控制器发散 |
| `fan offset N` | ✅ 线性叠加、可逆 |

因此 `apply` 在没有 `fanmode` 配置时会强制 `auto`，不会把 EC 留在 `custom`。

**可能的原因**：厂商 App 在选 `custom` 时除了写 `PK0E` 表，还会
`SetAPPData(4, 0, 256, ...)` 把同一张表同步进 BIOS AppSettings
（见 `FanSpeedInfo.SetFanInfo`），并 `SetAPPData(4,5)=6`。其中
`WriteAppSettings` 走的是 Insyde 驱动私有 IOCTL（§8.1），Linux 无法复现。
也就是说 EC 的 `custom` 控制器可能依赖那份 AppSettings 状态才能闭环，
缺了它就变成开环积分。这条尚未验证，但与本机现象一致。

其余子命令：

| 子命令 | 作用 | 落点 |
| --- | --- | --- |
| `1` | 风扇模式 | `FCMD 0xD7 / FDAT` |
| `14` | 全局占空比偏置 0..255（线性叠加，实测 20% ≈ +20 个百分点） | `EC.GFOF` @`0xE7` |
| `34` | 恢复出厂风扇表 | |
| `40` | 除尘计划 | |
| `41` | 立即除尘 | |
| `25` | **系统性能模式** | 见 §6 |

---

## 6. 系统性能模式：`SCMD(121, sub=25, mode)`

`\_SB.DCHU.SCMD` 的 `case 0x19`：

```
Local2 = mode & 0x7F
if (Local2 < 4):
    EC.APRD = 1
    EC.FDAT = 1
    EC.FBUF = APPM[Local2]        # APPM = { 0x02, 0x03, 0x01, 0x00 }
    EC.FCMD = 0xD8
    CPCM = Local2                 # 记录应用层模式
    DTTF = (arg & 0x80) ? 1 : 0   # CPU 动态加速（DTT）
    notify(PRM0=0x11)             # 让固件重编热/功耗表
```

四档（名字沿用厂商 UI）：

| 模式 | 值 | APPM → EC | 观感 |
| --- | --- | --- | --- |
| `quiet` 静音 | 0 | `0x02` | 最安静，重载会顿 |
| `powersave` 省电 | 1 | `0x03` | |
| `performance` 性能 | 2 | `0x01` | 热策略最激进 |
| `entertainment` 娱乐 | 3 | `0x00` | 厂商默认值 |

**回读**用与 ACPI 热键 `_Q5D` 完全相同的路子（`PK04` 原始 EC 事务）：
`FCMD 0xD8, FDAT 0`，结果在 `FBUF`，再经
`ECPM = {0x03, 0x02, 0x00, 0x01}` 映射回应用层模式。
实测四档往返全部正确（性能↔静音↔省电↔娱乐）。

### 6.1 固件是半套，OS 是另外半套

Windows 上 `FnKey.exe` 的 `OnChangePowerMode` 除了写 EC，还会切 Windows 电源
计划 / EnergyStar 标志 / PCIe ASPM。Linux 上对应的旋钮是
`intel_pstate` 的 `energy_performance_preference`，本程序一并处理：

| 模式 | EPP |
| --- | --- |
| quiet / powersave | `power` |
| entertainment | `balance_performance` |
| performance | `performance` |

只想动固件、不动 OS：`sudo clevoctl perf quiet --no-os`。

### 6.2 固件会把两者耦合起来

实测：切 `perf` 模式后，EC 的风扇模式会**跟着变**：

```
perf performance  -> fan mode 0x08 normal
perf quiet        -> fan mode 0x80 silent
perf powersave    -> fan mode 0x02 auto
perf entertainment-> fan mode 0x02 auto
```

所以推荐顺序是**先定 perf，再调 fan mode**；反过来调会被下一次 perf 切换覆盖。

---

## 7. 用法

```
clevoctl [选项] <命令>

选项  -d PATH 运输设备（默认 /dev/clevo_kbd）  -n/--dry-run 只说不动

fan status                 占空比/温度/tach/rpm~ + 当前模式 + 四点曲线
fan monitor [MS]           持续刷新（默认 1000ms）
fan mode auto|max|maxq|custom|turbo
fan offset PERCENT         整条曲线占空比偏置 0..100
fan curve                  显示曲线（= fan status 的曲线部分）
fan curve set [--cpu T:D,T:D] [--gpu T:D,T:D]
                           写自定义曲线（温度:占空比百分比），自动切 custom
fan curve save FILE        把当前曲线按原始字节备份
fan curve load FILE        从备份恢复（字节精确），自动切 custom
fan reset                  恢复出厂风扇表

perf                       看当前模式（固件回读 + 上次设定）
perf quiet|powersave|performance|entertainment [--no-os]

apply                      按 /etc/clevoctl/{perf,curve,fanmode} 重放
boot enable|disable|status 管理 /etc/rc.local 开机挂钩（无 update-rc.d 时）

info / dump / raw FN [VALUE]
```

### 7.1 典型用法

```sh
# 1) 先备份你现在这张曲线（强烈建议）
sudo clevoctl fan curve save /etc/clevoctl/curve

# 2) 想要激进散热：60°C 起就上 60%，80°C 顶满
sudo clevoctl fan curve set --cpu 60:60,80:100 --gpu 60:60,80:100

# 3) 回到你自己那张
sudo clevoctl fan curve load /etc/clevoctl/curve

# 4) 临时满速
sudo clevoctl fan mode max

# 5) 性能模式
sudo clevoctl perf performance     # 追求响应
sudo clevoctl perf quiet           # 追求安静
```

`fan curve set` 走百分比接口，`127/255` 这类边界会四舍五入差 1 个 LSB；
要**字节精确**请用 `fan curve save/load`。

### 7.2 开机重放（SysV 与 systemd 都支持）

EC 状态**掉电即失**（实测见 §8），所以模式需要每次开机重放一次。

包同时安装两种开机方式，`postinst` 按运行环境自动选：

| 环境 | 机制 | 实测 |
| --- | --- | --- |
| SysV（MX / antiX / Devuan） | `/etc/init.d/clevoctl` + `update-rc.d` → `S02clevoctl` | ✅ 自动建链 |
| systemd | `clevoctl.service` | — |
| 两者都没有 | `clevoctl boot enable` 写 `/etc/rc.local` 挂钩 | ✅ 带标记块 |

三者最终都只是调用同一个原语：

```
clevoctl apply        # 重放 /etc/clevoctl/{perf,curve,fanmode}
```

配置目录：

| 文件 | 内容 | 例 |
| --- | --- | --- |
| `/etc/clevoctl/perf` | 性能模式名 | `entertainment` |
| `/etc/clevoctl/curve` | `fan curve save` 的原始字节备份 | — |
| `/etc/clevoctl/fanmode` | 风扇模式（可选，最后应用） | `auto` |

`apply` 的顺序是 **perf → curve → fanmode**，因为写曲线会切到 `custom`，
而风扇模式的优先级应该最高。

### 7.3 toram / 只读根文件系统

目标机的根是 `toram` + aufs RAM 覆盖层
（`upperdir=/live/aufs-ram/upper`），**任何安装都只在本次开机内有效**，
重启全部消失 —— 包括本程序和 DKMS 模块。这是设计前提，不是缺陷：

* 程序运行时**不要求可写状态目录**：`perf_state_save` 失败只影响
  `last set:` 这行显示，`apply` 在没有配置文件时打印一行提示就退出；
* `apply` 会自己 `modprobe clevo_kbd`，不需要外部脚本先加载模块；
* 真正的持久化只有一条路：**开放写入 → 装包 → 写配置 → 重制镜像**。

重制流程（已验证）：

```sh
sudo dpkg -i clevo-kbd_1.0.0_amd64.deb      # DKMS 模块（内核升级会自动重编）
sudo dpkg -i clevo-ctl_1.0.0_amd64.deb      # 本程序 + 开机脚本
sudo clevoctl fan curve save /etc/clevoctl/curve
echo entertainment | sudo tee /etc/clevoctl/perf
echo auto          | sudo tee /etc/clevoctl/fanmode
sudo /etc/init.d/clevoctl start             # 立刻验证一次
```


---

## 8. 掉电持久性：一个白盒实验

争论"要不要写 BIOS"，先得知道哪些东西本来就会留。

**做法**：把性能模式写成 `performance` → 完全关机 → 开机 → 重读。
（热重启不够，EC RAM 可能不掉，所以必须断电。）

**结果**：

| 状态 | 关机前 | 开机后 |
| --- | --- | --- |
| 系统性能模式 | `performance`（固件回读确认） | **`entertainment`** |
| 风扇模式 | `normal` (0x08) | **`auto`** (0x02) |
| 风扇曲线 | 用户自定义（消极曲线） | **原样保留** ✅ |

**结论**：

1. **性能模式不持久**。EC 上电固定回到 `entertainment`。
2. **风扇曲线持久**。它在 BIOS/EC 的 NVRAM 里，POST 时由固件装入。
3. 所以"把模式写进 BIOS"这件事，即使做到，也**没人会去应用它** ——
   Windows 上是由 `dchuservice` / `FnKey.exe` 在开机时读取 BIOS 变量再下发的，
   Linux 上没有这个服务，固件自己不会用。写变量 ≠ 生效。
4. 而且 `entertainment` 本来就是上电默认值 —— 如果目标就是"平衡/娱乐"，
   **什么都不用做**。

### 8.1 为什么 `WriteAppSettings` 做不到

BIOS 那个变量由 Insyde 的 `acpibridge.sys`（Acpi Bridge Driver 1.0.0.7）
用私有 IOCTL 写（驱动里有 `AppSettings` 字符串，应用层经
`DeviceIoControl` 调用）。而 `_DSM` 的分发表里没有对应入口 ——
`fn=7`(`PK07`) 只是回读 EC 的 `BMD0` 电量字。要在 Linux 复现，
等于重写一个专有内核驱动，且收益为零（见上面第 3 条）。

**可行且已验证的替代**：`/etc/clevoctl/perf` + SysV 开机脚本（§7.2）。

---

## 9. 安全

* 只写 EC RAM，**不落盘、不刷 BIOS**；重启即回到 BIOS/EC 里的原始值。
* `fan curve save` 是后悔药：写之前先存，`load` 回来是**逐字节相同**的（已验证
  `diff` 完全一致）。
* 所有写入都要 root（`/dev/clevo_kbd` 是 `0600 root`）。
* `-n/--dry-run` 打印将要发出的帧，不写。
* `raw FN [VALUE]` 是逃生口，可以发任意函数索引做实验。
* 唯一"危险"的操作是写曲线时把温度/占空比顺序搞乱；程序会拒绝
  `T` 不递增、`D` 递减的输入，并且**只校验真实存在的风扇**
  （第三风扇的表是全 0，早期版本在这里误报过）。

---

## 10. 未决项 / 待确认

1. `rpm~` 的标定常数 `1e6` 只有下限锚点（35% 占空比 ≈ 1000 rpm 的体感）。
   若你有 BIOS 里看到的真实转速，可以用 `CLEVOCTL_TACH_K` 校准。
2. `fan mode maxq`（应用值 5 → EC `0x01`）在本机写入后回读仍为 `0x02`，
   即该机型不支持该档；厂商 App 也不会给它开单选。
3. 负载对比没能做出有意义的温差 —— 原因已找到：目标机 `/etc/rc.local` 里有
   `echo 1 > /sys/devices/system/cpu/intel_pstate/no_turbo`，CPU 被锁在基频
   （实测 12 线程 `yes` 满载仍 2.7 GHz / 54–55°C）。要比较各模式的实际差异
   必须先临时放开 turbo。
4. `ReadAppSettings/WriteAppSettings`（BIOS 变量，厂商用来持久化模式）**没有**实现：
   那是另一条通道，Linux 侧用 `/etc/clevoctl/perf` + systemd 更干净。
5. 除尘（`SCMD 41`）只做了最小实现，没在真机上听声音验证。

---

## 11. 文件

```
clevo-ctl/
├── include/clevoctl.h        协议常量、ioctl 契约、数据结构
├── src/dchu.c                _DSM 传输（int / package / SCMD / PK04 事务）
├── src/fan.c                 风扇遥测、模式、曲线读写、字节精确备份
├── src/perf.c                性能模式（EC + EPP）+ 状态记忆
├── src/clevoctl.c            命令行
├── init.d/clevoctl           SysV 开机脚本（MX / antiX / Devuan）
├── systemd/clevoctl.service  systemd 开机单元
├── packaging/build-deb.sh    -> dist/clevo-ctl_<ver>_amd64.deb（依赖 clevo-kbd）
└── Makefile                  make / make install
```

### 10.1 依赖

* 内核：`clevo-kbd` 包（DKMS），提供 `/dev/clevo_kbd` 与 `ledctl`。
  没装就 `sudo modprobe clevo_kbd`。
* 编译：`gcc` + `make`，无第三方库（`-lm` 只用于 `llround`）。
