# 天人氏族 0.3.6 文本与体验修正

基线：0.3.5（双层与正念石冷却已补回，未重新引入通用 `FilterCard`）。

## 1. 文本清理

只改卡面显示，不改效果：

| 卡牌 | 处理 |
| --- | --- |
| 创造之术 | 删除“（不含造物金刚和韦驮天造物）” / “Excludes Vajra and Idaten Constructs.” |
| 守卫造物 | 删除卡牌 `descriptions`，保留 `on_hit` 触发词条本身，消除重复的“复仇”文本 |
| 禅修舱室 | 删除卡面重复的主动能力说明，只保留“本层+2格” |
| 那由多·再创造 | 删除“（基础20/20，2格，践踏，无卡牌；继承永久改进）”及其英文 |

## 2. 蜂群攻势

每个等级两条营造效果：

| 等级 | 全体友方 | 友方造物额外 | 造物合计 |
| --- | ---: | ---: | ---: |
| LV1 | +3 攻 | +2 攻 | +5 攻 |
| LV2 | +6 攻 | +4 攻 | +10 攻 |
| LV3 | +9 攻 | +8 攻 | +17 攻 |

实现：

- `NayutaSwarmEvoke1/2/3Effect` 改为 +3/+6/+9，目标为本层所有友方。
- 新增 `NayutaSwarmConstructEvoke1/2/3Effect`，目标为本层友方且 `target_subtype: @Construct`，数值 +2/+4/+8。
- 三个 `NayutaSwarmEvoke` 触发各引用这两条效果；卡面用 `[effect0.power]` / `[effect1.power]` 动态显示。

## 3. 图鉴移除巨大造物

`Giant` 的卡牌和角色都设置 `hide_in_logbook: true`。单位仍会在战斗中正常召唤，只是图鉴不显示无法解锁的条目。

## 4. 正念石列表灰掉

0.3.5 的 `CanApplyUpgradeToCard` 兜底没有覆盖 DeckScreen 的“直接应用”路径，所以列表仍全亮。

0.3.6 增加：

- 非泛型 Patch：`DeckScreen.FilterCards` 的 Postfix。
- 当 filters 中包含正念石自己的 `MindfulnessMask` 时：
  - `leaveFilteredCards = true`：把不合格单位的 `CurrentDisabledReason` 设为 `NotEligible`，列表直接灰掉。
  - `leaveFilteredCards = false`：直接从候选列表移除。
- 保留 `CardUpgradeHelper.CanApplyUpgradeToCard` 的应用前兜底。
- 没有注入 `CardUpgradeMaskData.FilterCard`。

## 5. 验证

- 编译通过。
- 135 项托管战斗回归。
- 306 项内容/运行时检查。
- 113 项本地化检查。
- 34 个 Harmony 入口与参数检查。
- 0.3.4 已由用户实机复测四步无崩溃；0.3.6 待实测：
  1. 四张卡面文字。
  2. 蜂群 1/2/3 级加攻数值。
  3. 图鉴不再出现巨大造物。
  4. 正念石列表灰选/拒绝/合格单位可用。
  5. 0.3.4 四步崩溃路径仍正常。

## 6. 美术

`美术素材替换清单.md` / `.csv` 随包提供。替换时保持原路径与文件名；重点新增素材仍是：

- `textures/card_art/Indulgence.png`
- `textures/relic_art/BlissStoneIcon.png`
- `textures/relic_art/MindfulnessStoneIcon.png`

## 7. 安装

关闭游戏，完整替换 `BepInEx/plugins/DevaClan`。
