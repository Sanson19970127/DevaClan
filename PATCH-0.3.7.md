# 天人氏族 0.3.7 平衡与 BUG 修复



基线：0.3.6（文本、图鉴、正念石列表灰选已处理）。

按《0.3.7平衡补丁.docx》实现。



## 1. 修罗场与飞行 BOSS



`AsuraArenaApplyGuard` 原本只检查 `IsAnyBoss`。部分飞行 BOSS 在进入不懈前尚未被识别为普通 Boss，导致修罗场把 `relentless` 提前打上。



0.3.7：



- 新增 `AsuraArenaFilter.IsBossLike`：检查 `IsAnyBoss`、`IsCompanionBoss`、`IsOuterTrainBoss`、`IsTrueFinalBoss`、`IsMiniboss`，并回退检查角色 subtype 中是否含 `Boss`。

- `Excludes` 与 `ArenaRelentlessOnly` 都改用该判断。

- 额外在 `CharacterState.ApplyCardUpgrade` 加第二道门：只要来源是修罗场且目标是首领，就跳过该升级，覆盖不经过 `ApplyToCharacter` 的楼层首领/飞行 BOSS 路径。

- 非首领敌人仍正常获得不懈，首领/飞行 BOSS 不再被提前施加。



## 2. 修罗印记首次不懈失效



原实现先检查 `source.Any(c => c.HasStatusEffect("relentless"))`，再让原生 `CheckTriggerRelentless` 执行。首次进入不懈时，敌人可能尚未获得 `relentless`，于是本次不触发；回溯后再次进入时状态已在，才触发。



0.3.7 将检查移到原生 coroutine 完成之后，再按楼层一次性加业力。



## 3. 天人道钉的 X 费减费



X 费牌使用 `XCost` 统计，而普通减费石只写 `CostReduction`。0.3.7 增加 `CardState.GetLastPlayedCost` 的 Postfix：



- 只对 `DevaSpike` 生效；

- 汇总 `GetCostReduction()`；

- 若没有显式 `GetXCostReduction()`，把费用减幅加到 X 值上。

- 不修改强化石筛选、不注入 `FilterCard`。



## 4. 双层强化审计



普通法术（除“解脱”“格式化”以及房间能力）都补一个 0 层的原生 `KarmergyZero`：



- 名称 `CardEffectAddStatusEffect`，只用于满足原版双层的 `required_card_effects` 检查；

- `target_mode: room` + `target_team: monsters`，0 层不会实际加业力；

- 不显示在卡面正文。



同时：



- `CardEffectTurnSilence`（净化）改为读取 `GetParamStatusEffectStackDataModified`，双层沉默会正确翻倍；

- 天人道钉、往生者之书继续读取双层修正；

- `Samadhi` 可以获得双层强化，但静滞本身仍按原版 1 层处理（避免跨回合清理计数错误）。



## 5. 妙音歌姬



- `SirenSong` 冷却 1→2。

- 拆成两个效果：

  - `SirenSongDaze`：本层所有敌人眩晕 1；

  - `SirenSongRoot`：本层所有敌人缠绕 1。

- 原来的单效果同时带 dazed/rooted，而 `CardEffectAddStatusEffect` 多状态会随机选一个；现在两个效果分别必定施加。



## 6. 造物金刚



- 保留 `VajraGlare` 主动能力。

- 新增角色触发 `VajraSlay`（`on_kill`）：

  - `CardEffectAdjustAbilityCooldown`，`param_int: -1`，`target_mode: self`；

  - 冷却为 0 时不产生负数。

- 卡面显示“杀戮：本角色的主动能力冷却减少1回合。”



## 7. 蜂群攻势



改为“全体加攻 + 造物附魔”：



| 等级 | 全体友方 | 造物附魔 |

| --- | ---: | --- |

| LV1 | +2 攻 | +5 攻 |

| LV2 | +4 攻 | +10 攻、迅捷 |

| LV3 | +6 攻 | +15 攻、迅捷、多重攻击1 |



实现：



- `NayutaSwarmEvoke1/2/3` 只保留全体加攻效果，数值 +2/+4/+6。

- 删除只作用于造物的三条旧 Evoke buff。

- 新增 `NayutaSwarmEnchant1/2/3` 角色触发，trigger 为 Conductor `@AfterSpawnBetterEnchant`，效果为 Conductor `CardEffectEnchant`，目标 `target_subtype: @Construct`。

- 附魔不再使用可叠加的 `CardUpgrade`，改为不可叠加状态 `NayutaSwarmAura1/2/3`（`StatusEffectNayutaSwarmAura`），攻击加成 +5/+10/+15；二级/三级额外用 `CardEffectEnchant` 施加迅捷/多重攻击。

- 状态不可叠加，因此重置同一造物再多次，也只保留一层附魔攻击加成。

- 额外用 `NayutaSwarmAuraGuard` Prefix 拦住已带该状态的单位再次添加，覆盖重置复制状态/重新附魔的两条路径。

- 附魔随 Nayuta 死亡/离层自动移除，避免旧等级附魔残留。



## 8. 战旗单位



- `AttackConstruct` 加入 `SubtypesData_BannerUnit`，牌池改为 `UnitsAllBanner` + `@DevaBannerPool`。

- `RitualTechnician` 移除战旗 subtype，牌池改为 `MegaPool`。



## 9. 验证



- 编译通过。

- 135 项托管战斗回归。

- 316 项内容/运行时检查。

- 113 项本地化检查。

- 37 个 Harmony 入口与参数检查。

- 0.3.4 的四步实机崩溃复测仍有效；0.3.7 需要重点实测：

  1. 修罗场对飞行 BOSS/普通首领不生效，对普通敌人仍生效。

  2. 修罗印记首次进入不懈即加业力。

  3. 天人道钉减费石生效。

  4. 苦修等普通法术可打双层；净化沉默翻倍。

  5. 妙音歌姬 CD2、本层全体眩晕+缠绕。

  6. 金刚击杀后冷却 -1。

  7. 蜂群 1/2/3 附魔与全体加攻数值。

  8. 攻击造物/超度技师的战旗池变化。

  9. 原有四步崩溃路径仍不崩。



## 10. 安装



关闭游戏，完整替换 `BepInEx/plugins/DevaClan`。


## 11. 灵魂备份与融合装备

融合/嫁接后的装备卡不再是 `SoulBackup` 本身，原来的 `ResetContext` 只按卡牌 ID 查找，导致保留装备/正面状态的部分失效。

0.3.7 热修：

- `ResetContext.IsSoulBackup` 现在递归检查：
  - 原版 `SoulBackup` 卡；
  - 融合来源 `GetMergedCardStateIDs()` 中的源卡；
  - `GraftedEquipmentCardState`；
  - 装备卡上的 `SoulBackupUpgrade` 或 `SoulBackupEquip` 效果。
- `Effects.Reset` 在触发 `SoulBackupReset` 之前主动调用 `PreserveEquipment`，因此即使融合卡没有正确保留该角色触发，保留逻辑仍然生效。
- 保留的仍是融合后的完整装备卡，不会拆回单独的 Soul Backup。

