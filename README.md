# 蒜头快速回保 · Fast Insurance 1.0.1

**1.0.1** 支持 SPT 5.0.0 和 5.0.1。只调整版本兼容范围，玩法和默认设置不变。请关闭服务端后替换旧 DLL，保留自定义配置。

SPT 5.0.x 服务端独立模组，支持纯单机和 Fika Server 3.0.0。仅服主安装。[下载玩家包](https://github.com/suantoutoutou/dasuantou-FastInsurance/releases/tag/v1.0.1) · [本版完整源码](https://github.com/suantoutoutou/dasuantou-FastInsurance/tree/v1.0.1)

[English](README.en.md) · [联测清单](TESTING.md) · [许可](LICENSE.md) · [第三方声明](THIRD_PARTY_NOTICES.md)

## 怎么领装备

照常投保。在支持保险的地图上，死亡遗失或主动丢弃的已投保装备，只要进入 SPT 的回保队列，就由原商人通过邮件返还。新包裹入队后默认等 30 秒，服务器每 10 秒检查一次。看商人的可领取附件，第一封开始搜寻的消息没有装备。

- 默认关闭 SPT 的模拟失窃，保留地图限制、装备投保资格、保费和邮件领取期限。未投保的物品不会因为装在已投保背包里就自动获保。返还装备需重新投保。
- Fika 联机时，即使自己先离场，也会等自己的战局与保险结算完成。队友带出且被 Fika 识别的物品会从回保中排除。其他房间无需一起结束。如果立刻开下一局，自己的待发邮件可能继续顺延。
- 本模组不直接把装备放回身上，不会自动投保或补发历史损失。原队列的到期时间不改写。扫描间隔和模拟失窃设置对服务器处理的所有包裹生效，包括旧包裹。

## 安装和切换

1. 退出游戏并停服，备份 `SPT_Runtime/user/profiles` 和已有模组配置。
2. 使用旧版 Suantou.SpecialServer 1.4.0 时，打开 `SPT_Runtime/user/mods/Suantou.SpecialServer/config.json`，只把 `DeathProtection` 里面的 `Enabled` 改为 `false`。其他设置保持原样。旧版快速回保仍开着时，独立版会显示 `Skipped`，由旧版继续负责。未装旧版可跳过本步。
3. 把玩家包 `dasuantou-FastInsurance-1.0.1.zip` 解压到含 `SPT_Runtime` 的游戏根目录。确认有 `SPT_Runtime/user/mods/Suantou.FastInsurance/Suantou.FastInsurance.dll` 和同目录的 `config.json`。队友、无头客户端和 BepInEx 都无需安装。
4. 启动服务器，查找 `[Suantou.FastInsurance] Active.`。默认应看到 `Delay=30s, scan=10s, simulated theft=False`。Fika 服还应看到 `Fika guard=True`，纯 SPT 则为 `False`。如出现 `Not activated`，请检查后续报错、版本和配置再测试。

## 服主配置

修改本模组的 `config.json` 后重启服务端。请保留全部四个字段及大小写。

| 字段 | 默认 | 含义 |
| --- | --- | --- |
| Enabled | true | 总开关，false 时不修改保险 |
| ReturnDelaySeconds | 30 | 新回保包裹等待秒数，30–86400 |
| CheckIntervalSeconds | 10 | 扫描间隔，1–600 秒，不能超过等待秒数 |
| DisableSimulatedTheft | true | true 关闭模拟失窃，false 沿用服务器原有设置 |

只想加速并保留 SPT 原有丢失概率时，将最后一项改为 `false`。不要同时启用其他更改保险时间、回保队列或死亡保留的模组。卸载时停服并移走 `Suantou.FastInsurance` 文件夹。如需切回旧版，再恢复旧版的 `DeathProtection.Enabled`。已排期包裹仍沿用入队时记录的时间。

## 联测范围

已完成隔离服务端测试和一次双人 Fika 实战。投保人阵亡后，队友只带出瞄准镜。投保人收到手枪，没有重复收到瞄准镜。断线重连与异常关服仍待测试。Fika 适配依赖其战局追踪和带出记录，缺失的记录无法补推。请先用测试档联测。

作者为 suantoutoutou（蒜头）。对应源码包为 `dasuantou-FastInsurance-1.0.1-Source.zip`，内含 BUILD.md。公开发布修改版时须按同一许可免费公开完整对应源码，详见 [Suantou.FastInsurance License 1.0](LICENSE.md)。
