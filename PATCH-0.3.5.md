# 天人氏族 0.3.5 功能补回

基线：0.3.4 崩溃热修（用户已实机复测四步无崩溃）。
目标：在不重新引入 `CardUpgradeMaskData.FilterCard` 通用补丁的前提下，补回 0.3.4 暂缓的两项功能。

## 1. 双层兼容

0.3.2 的做法是注入泛型 `CardUpgradeMaskData.FilterCard`，把卡牌上自定义效果的 `CardEffectAddStatusEffect` 需求改写成 `CardEffectDevaSpike` / `CardEffectRebirth`。该补丁是 0.3.2 崩溃的首要根因，不能再使用。

0.3.5 改为：

- 在 `DevaSpike`、`BookOfRebirth` 的 `effects` 末尾各加一个原生效果 `@KarmergyZero`：
  - `name: CardEffectAddStatusEffect`
  - `param_status_effects: [{ status: "@karmergy", count: 0 }]`
  - 只用来满足原版“双层”升级的 `required_card_effects` 检查；0 层不会实际加业力。
- `CardEffectDevaSpike`、`CardEffectRebirth` 已经改为读取
  `e.GetParamStatusEffectStackDataModified(...)`，因此原版 `CardTraitJuice` 会把层数翻倍。
- 不再对 `FilterCard` 做任何 Patch。

需要实测：天人道钉/往生者之书打“双层”后，层数是否从 X/5 变为 2X/10，且没有额外多出 1 层。

## 2. 正念石筛选

0.3.4 为了避开 `FilterCard`，只保留了正念石的冷却效果，没有筛选限制。

0.3.5 增加非泛型校验：

- Patch `CardUpgradeHelper.CanApplyUpgradeToCard`。
- 只对 `MindfulnessStoneUpgrade` 生效。
- 调用 `Mindfulness.Eligible`：必须是怪物、必须有主动能力、且当前有效冷却 ≥ 2。
- 不拦截其他强化石，不碰 `CardUpgradeMaskData.FilterCard`。

已知体验限制：牌组/商店的候选列表仍可能把不合格单位显示为可选，点击确认时会被拒绝。后续若要“列表里直接灰掉”，需要用不注入 `FilterCard` 的方式改 DeckScreen 的候选过滤；本版先保证不崩且不能实际打上。

## 验证

- 编译通过。
- 135 项托管战斗回归。
- 304 项内容/运行时检查（新增隐藏 0 层效果）。
- 113 项本地化检查。
- 33 个 Harmony 入口与参数检查。
- 0.3.4 的用户实机四步验证仍然有效；0.3.5 需要复测：
  1. 天人道钉打“双层”：2X 层业力。
  2. 往生者之书打“双层”：10 层业力。
  3. 正念石打冷却 2/3 的单位：可用，冷却 -1。
  4. 正念石打无主动能力、冷却 1 的单位：确认时被拒绝，不消耗石头。
  5. 其他强化石：仍能正常打。

## 美术素材

新增 `美术素材替换清单.md` / `.csv`，覆盖：

- 新增“享乐”卡面；
- 新增极乐石、正念石图标；
- 全部卡牌原画、角色立绘、遗物/强化石图标、卡框、氏族图标、战旗、HUD、状态/触发图标；
- 每项含路径、当前尺寸、用途和替换注意。

## 安装

关闭游戏，完整替换 `BepInEx/plugins/DevaClan`。不要只换 DLL 或混留旧 JSON。
