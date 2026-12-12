# 天人氏族 0.4.1 更新说明



基线：0.4.0。



## 1. 前置框架



- Trainworks Reloaded：**0.8.2**

- Conductor：**0.6.1**



本机已同步更新并备份旧框架。Mod 的 `manifest.json` 依赖同步改为 `0.8.2 / 0.6.1`。



## 2. Evoke 改用 Conductor 原生行为



Conductor 0.6.1 已让 Evoke 支持房间主动能力，因此本版：



- 删除自定义 `CardEffectEvokeRoom`。

- 删除 `CollectiveRites` 上的 `@CollectiveRitesEvoke`。

- 将 `CollectiveRites` 标记为 `targets_room: true`，让 Conductor 的房间快照包含本房间角色。

- 房间主动能力现在完全由 Conductor 的 Evoke 触发器处理。

- **没有**修改 Conductor 的触发器，也没有复制/覆盖 `CharacterTriggerData.Trigger.AliasOfTriggerType`。



## 3. 房间能力上下文\n\n- 新增 `RoomAbilityContextFix`：在 `CardManager.PlayAnyCard` 前把房间能力所属房间写入 `roomIndexOverride`，让 Conductor 原生 Evoke 的房间快照包含本房间角色。\n- 不修改 Conductor 的 Evoke 触发器。\n\n## 4. 双层石法术修复



`Mantra`、`Asceticism` 的充能效果原来只读 `param_int`，双层石无法放大。现在：



- 给 `MantraEffect` / `AsceticismEffect` 增加隐藏的业力载体数值（1 / 3）。

- `CardEffectGainCharge` 读取 `GetParamStatusEffectStackDataModified`，双层时正确翻倍。

- `Mantra` / `Asceticism` 的卡面描述从 `effect0.power` 改为 `effect0.status0.power`，双层后卡面显示同步翻倍。

- `CardEffectDebauchment` 同样读取双层修正后的业力层数。

- `Purify` 的沉默、`DevaSpike` / `BookOfRebirth` 的业力此前已使用双层修正，保留。

- 其他可双层法术（如无状态效果的法术）仍可打双层，但没有可翻倍的层数。



## 4. 灵魂备份



- 费用：2 → **1**。

- 属性：20/20 → **10/10**。

- 保留原有的重置保留装备/正面状态效果。



## 5. 文本修复



- 新增 `atlas_icons` 注册 `KarmaIcon` / `TemporaryIcon`，修复业力、临时造物关键词说明中直接显示 `<sprite name=...>` 富文本代码的问题。

- “守卫造物”不再额外显示一条细体“复仇”文本；保留游戏自动生成的粗体关键词。



## 6. 封面



使用 0.4.1 新封面 `icon.png`（256×256 PNG）。



## 7. 验证



- 编译通过（Trainworks 0.8.2 / Conductor 0.6.1）。

- 136 项托管战斗回归。

- 314 项内容/运行时检查。

- 113 项本地化检查。

- 43 个 Harmony 入口与参数检查。

- `validate.py` 使用 Trainworks 0.8.2 schema 通过。

- 需要实机确认：

  1. 房间主动能力触发 Evoke 正常，且没有重复触发。

  2. 真言、苦修打双层后获得双倍充能；纵欲双层后获得双倍业力。

  3. 灵魂备份 1 费、10/10。

  4. 业力/临时造物说明不再显示富文本代码。

  5. 守卫造物只显示一次“复仇”。

  6. 0.4.0 的平衡与修复仍正常。



## 8. 安装



关闭游戏，完整替换 `BepInEx/plugins/DevaClan`；框架保持 Trainworks 0.8.2 / Conductor 0.6.1。

