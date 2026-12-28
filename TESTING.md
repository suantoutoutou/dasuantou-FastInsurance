# 1.0.1 · SPT 5.0.x

版本范围改为 `~5.0.0`，覆盖 5.0.0 和 5.0.1。自动测试同时检查不接受 4.1.7 和 5.1.0。下方保留 1.0.0 的测试记录供参考。

The compatibility tests accept SPT 5.0.0 and 5.0.1 and reject 4.1.7 and 5.1.0. The original 1.0.0 test notes follow.

# 快速回保 1.0.0 联测清单 · Co-op checks

## 双人 Fika 实战

两件装备均已投保。投保人阵亡后，手枪留在战局内，队友带出瞄准镜。投保人确认只收到手枪，未收到瞄准镜。此结果仅覆盖本次双人场景。

## 已完成的隔离测试

2026-12-27，在 SPT 5.0.0 服务端副本使用临时角色，未读写正式玩家存档。自动检查使用模拟战后数据和真实服务端逻辑，没有启动游戏客户端。

| 场景 | 观察结果 |
| --- | --- |
| 基础保险流程 | 新包裹排期 30 秒。到期前没有装备附件，到期后枪与已保弹匣的父子关联正确，再次扫描没有重复发放 |
| 实验室、暗夜实验室及迷宫 | 在本次地图配置下，三者均无装备附件 |
| Fika Server 3.0.0 | 先离场的玩家等待结算。单商人、双商人各测队友带走两件中的一件或两件，都只返还余下件数 |
| Fika 与 RaidTuner 1.0.0 并用 | 实际计时一次，独立玩家约 30.2 秒收件。另一玩家约 33.4 秒完成战局保险结算，约 40.2 秒收到剩余物品。具体时间受轮询、负载和客户端刷新影响 |
| SpecialServer 1.4.0 | 旧功能开启时独立版跳过。旧版单独关闭 DeathProtection 后，新版接管并通过保险流程 |
| 自定义及回退 | 55 秒等待、4 秒轮询并保留模拟失窃生效。禁用或延时填 0 时，测试服保留原设置 |

## 真人联测待办

请在测试服使用临时角色和便宜的装备。每次先记下商人及保险标志，战局结束后查看商人消息的实际附件，再过两个轮询周期复查。避免让旧邮件混入判断。

1. 单人带一把已保武器、已保弹匣和一件未保物品，在海关阵亡。检查枪和弹匣、耐久、未保物品、保单消耗及能否正常领取。
2. 主动丢弃已保耳机后撤离。另做一局随身带出作对照。检查原生流程识别到的损失。
3. 两人联机，甲用不同商人分别投保头盔与耳机。甲阵亡后先回大厅，乙留在战局超过 45 秒。甲此时不应收到本局装备。乙只带走头盔并撤离，核对甲只收到耳机。再做一轮两件都带出，甲应无这两件附件。
4. 测试实验室、同服并行战局、玩家掉线重连和正常结算后重启。记录服务端启动日志、商人、入队与结算时间以及实际附件。断线或异常关服导致的结算数据缺失仍是已知限制。

## English

Isolated SPT server checks used synthetic profiles and real server services. They covered timing, gun and magazine linkage, repeat scans, restricted maps, split-trader Fika extraction, legacy conflicts and configuration fallback. These isolated checks did not use a game client. A separate live two-player Fika raid confirmed that only the pistol returned when a teammate extracted with the insured scope. Verify in co-op with inexpensive gear. Have a teammate extract one of two items insured with separate traders, then both. Wait in the lobby for over 45 seconds while the teammate is still playing. Expect no early return, then only the remaining item in the first run and neither in the second. Check uninsured items, discarded items, reconnects and normal restarts separately.
