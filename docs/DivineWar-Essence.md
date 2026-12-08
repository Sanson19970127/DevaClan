# 圣战模式（DivineWar）单位精华接入指南

面向氏族作者。本文只讲一件事：**怎样让天人氏的 14 张可上牌单位（含初始单位）在圣战神庙里有一份手写的精华**，而不是由圣战按属性临时折算。

结论先给：**不需要写任何 C#，也不需要依赖圣战本体或适配包。** 在 Conductor 的 `essences` 段登记「单位 → 精华升级」即可，精华本体就是一个普通的 `CardUpgradeData`（`json/upgrades.json` 里的那种）。玩家侧再装 `DivineWar_Conductor_Adapter` 就能读到。

---

## 1. 兼容链路

```
DivineWar.dll  ──查询──▶  ExternalEssenceProviders
                              ▲
                              │ 注册 IExternalEssenceProvider
                     DivineWar_Conductor_Adapter.dll
                              │ 读 UnitEssenceRegistry.GetEssence(character)
                              ▼
                      Conductor.dll（解析 essences 段）
                              ▲
                              │ 读各插件 JSON 的 essences 段
                        DevaClan / json/essences.json
```

拆开说：

1. 圣战本体自带一套精华目录（`config/essences.reviewed.jsonc` 等），并且对**没有精华的单位**按属性现算一份。
2. 官方单位（圣战内嵌的 `official-character-ids.txt`）永远走圣战自己的精华，适配包不碰。
3. 第三方单位：圣战先问适配包。适配包去 Conductor 的注册表里查这个单位登记过精华没有。
4. 查到了 → 圣战用你登记的升级**重建一份自己的升级**（只搬它能重建的字段）；没查到 → 退回「按属性自动生成」。
5. **关键**：登记了但圣战重建不了（用了它不支持的字段）时，神庙会明确提示「不支持：<字段名>」，**不会偷偷换成自动精华**。所以写错了不会静默降级，但会玩不到。

这条链意味着：氏族只依赖 Conductor，**不依赖圣战**。圣战没装、适配包没装，你的模组照常工作，只是没有精华入口。

---

## 2. 三步接入

1. **依赖**：`manifest.json` 里已有 `Conductor-Conductor-0.6.1`。适配包要求 Conductor ≥ 0.6.0、圣战 ≥ 0.2.18，够用，无需改动。
2. **写 JSON**：在 `json/` 下放一个 `essences.json`（本仓库已放 `json/essences.json`），包含 `essences` 与 `upgrades` 两段，机制要用到的 `effects` / `character_triggers` 也可以写在同一文件里。
3. **玩家侧**：同一个 mod 配置里启用 `DivineWar` + `DivineWar_Conductor_Adapter` + `DevaClan`。适配包不是你的依赖，是玩家的可选件。

---

## 3. 精华的数据形状

```json
{
  "essences": [
    { "character": "@AsuraSwordsman", "upgrade": "@EssenceAsuraSwordsman" }
  ],
  "upgrades": [
    {
      "id": "EssenceAsuraSwordsman",
      "titles": { "english": "Asura Swordsman", "chinese": "修罗剑豪" },
      "descriptions": { "english": "+6[attack], +8[health], [trample] 1.",
                        "chinese": "+6[attack]，+8[health]，[trample] 1。" },
      "bonus_damage": 6,
      "bonus_hp": 8,
      "status_effect_upgrades": [ { "status": "trample", "count": 1 } ],
      "hide_icon_on_card": true,
      "show_description_on_cards": false
    }
  ]
}
```

要点：

- `essences` 是 **1:1 映射**：一个单位只能有一份精华，一份精华也只属于一个单位。重复登记后写的不一定生效（Conductor 只警告，不覆盖属于别的模组的条目）。
- `character` / `upgrade` 用本模组内的 `@Id` 就行。Conductor 会用 `sanson.DevaClan` 把 `@AsuraSwordsman` 展开成 `sanson.DevaClan-Character-AsuraSwordsman` 再去注册表里找，和模组里其它 `@` 引用完全同一套规则。
- `id` 一旦发布**不要改名**，原因见第 7 节。
- 这是 `CardUpgradeData`，所以 `bonus_damage` / `bonus_hp` / `status_effect_upgrades` / `trigger_upgrades` / `trait_upgrades` / `cost_reduction` 的写法与现有升级一致。

---

## 4. 圣战能重建什么（这是唯一硬约束）

圣战不会直接用你的 `CardUpgradeData`，而是新建一个再按白名单搬运。源码里就是 `DivineWar.ExternalEssenceUpgrade.Unavailable()` 那一长串检查，任一不通过即「不支持」。

**可以用的字段**

| 字段 | 说明 |
| --- | --- |
| `bonus_damage` / `bonus_hp` | 数值，直接体现到接收者卡面 |
| `bonus_size` | 只能 ≥ 0；给体积一般不是好事，建议不填 |
| `cost_reduction` | 可以改费用；**不要**填 `-2147483648`（那是游戏内部的哨兵值） |
| `status_effect_upgrades` | 状态关键词（`trample` / `haste` / `ambush` / `dazed` / `multistrike` / `@karmergy`…）。**只写运行时真的注册过的 id**，写错只会在日志里报 `Could not find identifier`，卡上看不见 |
| `trigger_upgrades` | 角色触发器（`on_spawn` / `on_heal` / `on_hit` / `on_kill`…） |
| `card_trigger_upgrades` | 卡牌触发器 |
| `trait_upgrades` | 特质 |
| `room_modifier_upgrades` | 房间修改器 |
| `ability_upgrade` | 授予主动能力，见下方说明 |
| `descriptions` + `show_description_on_cards` | 文本，见第 6 节 |

**不能用的字段**（用了就整份精华「不支持」）

`filters`、`remove_upgrades`、`remove_trait_upgrades`、`room_ability_upgrade`、`bonus_unhealed_hp`、`x_cost_reduction`、`bonus_heal`、`restrict_size_to_room_capacity`、`bonus_equipment`、`bonus_upgrade_slot_count`、`upgrade_will_be_scaled_by_non_magic_power_trait`、`is_region_run_upgrade`、`is_unique`、`exclude_from_clones`、`skip_default_status_effect_notification`，以及 `bonus_size < 0`。

几个坑值得单独说：

- **`remove_upgrades` 很常见**。英雄升级（`MaraCreator2` 之类）用它换掉上一级，但精华不能用。想改一份现成升级当精华，先把这类字段删掉。
- **`upgrade_will_be_scaled_by_non_magic_power_trait`** 也不支持，`StatGrowth` / `RebirthFree` 这类继承型升级不能直接当精华。
- **费用只能做减法，不能设绝对值**。`CardUpgradeData` 只有 `cost_reduction` / `x_cost_reduction`，没有「把费用设为 N」的字段。所以「费用变为 1」只能近似成 `cost_reduction`；接收者基础费用不同，结果也不同。
- **`ability_upgrade` 会替换主动能力**（本仓库在用）。引擎判定在 `CharacterState.SetUnitAbility` 之前：`unitAbilityUpgrade != null && (!doNotReplaceExistingUnitAbility || !HasUnitAbility())`。所以默认 `does_not_replace_ability: false` = **顶掉接收者原本的能力**；填 `true` 则只有没能力的单位才吃得到，而圣战那边 `CanReceiveForDonor` 会直接拒绝有能力的接收者。想保留接收者能力又想要效果，只能用状态/触发器实现。
- **状态 id 必须真的注册过**。`sweep`（攻击全房间，`GetAttackTargetMode()` 会读它）是可用的；`splash` 有状态类但没注册数据，写进去只会在日志里报 `Could not find identifier`。


---

## 5. 引擎自动附加、你无法配置的部分

登记精华时，圣战还会从**供给者单位**上自动取两样东西：

1. **横幅（banner）**：donor 有 `SubtypesData_BannerUnit` → 精华让接收者变成横幅单位（起手必抽语义）。
2. **子类型**：donor 的 `Deva` / `Construct` 等子类型会转移给接收者（`TransferableConductorSubtypes`）。

两样都写死在 `EssenceCatalog.Resolve()` 里，JSON 里没有开关。想要什么效果只能靠「选谁做供给者」间接控制——这也是为什么天人氏的精华都建在可上牌单位上：它们的子类型转移是合理的。

---

## 6. 卡面文字是怎么来的

接收者卡面新增的那几行，来自 `CardState.UpdateTextContent`：

- **数值**（攻/血/体积/费用）不进文字，直接变成卡面数字。
- **状态** 打印成关键词（`Trample`、`Haste`…）。
- **触发器** 打印成「关键词：描述」，值从 `[effect0.power]`、`[effect0.status0.power]` 这类占位符里取——所以触发器的 `descriptions` 要写全（中英都要，`validate.py` 会拦）。
- `descriptions` + `show_description_on_cards: true` 会**额外**再加一行（要求至少有一个机制字段，纯数值精华不会显示）。
- 因为机制自带说明，本仓库统一 `show_description_on_cards: false`，避免同一句效果出现两遍。

`hide_icon_on_card: true` 是精华的惯例：卡面不显示升级图标，只显示效果行。

---

## 7. 存档与版本兼容（改名会炸档）

融合时，圣战把供给者的 **攻/血/体积/费用/横幅/子类型** 编码进升级 id（`tch.divinewar.essence.v4|…`），机制部分则在**每次读档时**按当前 `upgrades` 定义重建。由此：

- 改**数值**：不影响已有存档里的已融合卡（数值已烘进 id）。
- 改**机制**：会追溯改变老档里已融合的卡（读档时重建）。想改数值和机制请想清楚会不会影响老档。
- 改**精华升级的 id**：老档找不到对应升级，会显示精华缺失。**已发布的 id 永久冻结**，要换效果就改内容，不要改 id。
- 玩家删掉适配包或氏族：老档读不回来（提示缺失）。要恢复原 mod 组合再读，不要用新档覆盖。

---

## 8. 玩家侧安装与排错

- 需要：`DivineWar ≥ 0.2.18`、`Conductor ≥ 0.6.0`、`DivineWar_Conductor_Adapter`，以及本氏族。
- 只玩官方氏族时不需要适配包。
- `BepInEx.cfg` 里的 `[Chainloader] HideManagerGameObject = true` 是**圣战本体**的要求（否则主菜单没有圣战入口），与天人氏无关。

日志里这样确认：

| 现象 | 看什么 |
| --- | --- |
| 适配包没生效 | `LogOutput.log` 里没有 `Conductor essence provider ready.` |
| 单位没被认成自定义 | 圣战把单位当成官方单位（内嵌 id 表里撞名） |
| 神庙提示「不支持：xxx」 | 精华升级用了第 4 节里的禁止字段 |
| 神庙里连精华都没有 | Conductor 报 `Could not find identifier of type CharacterData …`，`@Id` 拼错或单位没注册 |

---

## 9. 本仓库的落地

| 文件 | 变化 |
| --- | --- |
| `json/essences.json` | 14 份精华 + 1 个效果 + 3 个触发器，全部**自带**，不改动既有内容文件 |
| `content_io.py` | `essences` 条目没有 `id`，改用 `character` 作为身份键（重复登记会报错） |
| `validate.py` | 精华契约校验：禁止字段、`@` 引用、Conductor 的 id 展开、`ability_upgrade` 必须指向真能力卡、空精华 |
| `tests/ContentRuntimeRegression.cs` | 文件数 28→29、效果数 100→101，新增 essences 段解析、禁止字段与能力卡解析断言 |

设计原则（这一版由作者逐条指定，见 `圣战单位精华.docx`）：**精华 = 供给者身上一片可以带走的东西**，数值和机制都按设计文档执行。和上一版最大的区别是主动能力也拿来当精华内容——有些单位的存在意义就是它的能力，成为精华后顶掉接收者原本的能力是合理代价。

### 当前 14 份精华

| 单位 | 数值 | 机制 |
| --- | --- | --- |
| 那由多的造物 | +1/+1 | — |
| 修罗剑豪 | -10 攻 | 获得 `sweep`（攻击目标改为全房间） |
| 守卫造物 | +20 血 | 复用 `GuardRevenge`（每 2 次受伤 +1 充能） |
| 诵经技师 | +5 血 | 主动能力替换为「诵经」（CD2，令另一友方获得业力 2） |
| 机械蜘蛛 | +10/+10 | 主动能力替换为「蛛丝牵引」（CD2，把另一个角色拉到本层） |
| 共鸣造物 | +5 血 | 营造：对前排敌人造成 30 伤害 |
| 超度技师 | +5 血 | 你的回合开始时重置该单位 |
| 韦驮天造物 | +5 攻，费用 -1 | `burst` 1；主动能力替换为「韦驮天之速」（CD3，立刻攻击后回手） |
| 造物金刚 | +90/+30 | `restricted`；主动能力替换为「金刚怒目」（CD5，对本层全体敌人造成等同攻击力的伤害）；杀戮：自身能力冷却 -1 |
| 妙音歌姬 | +5/+10 | 主动能力替换为「靡靡之音」（CD2，本层所有敌人眩晕 1 + 缠绕 1） |
| 充能枪手 | +10 攻 | `piercing` 1 |
| 薪火转换器 | +5 血 | 召唤时 +1 余烬 |
| 攻击造物 | +10 攻 | — |
| 沉湎罪人 | -10/-10 | 回合开始时保留**全部**业力；召唤时获得业力 2（需要 DLL：新增 `essenceRetention` 标记状态 + `TurnStart` 逐单位判定） |

**注意**：`Reset` 会牺牲再重新召唤，但**不会触发召唤效果**（见 README「重置」一节）。所以 `on_spawn` 类精华一局只按实际上场触发；`on_death` 类会被 Reset 刷，本仓库没有使用。

**一处必须重编 DLL**：沉湎罪人的「回合开始时保留全部业力」。业力保留在 `TurnStart` 里是按**本层最高「他化自在」等级 + 盛宴楼层**算的（`BalanceRules.RetainedKarmergy`），现成的 `retention` 状态只是给玩家看的指示物、代码不读它，所以逐单位「全留」只能加判定：

- `json/status_effects.json` 新增 `essenceRetention`（类 `@StatusEffectEssenceRetention`）；
- `src/StatusEffectEssenceRetention.cs` 空标记类；
- `src/Plugin.cs` 解析 `EssenceRetentionId`；
- `src/TurnStart.cs` 在计算 `num` 后：该单位有标记 → `num = statusEffectStacks2`。

改完必须重新 `build.ps1` 并把 `DevaClan.dll`、`json/essences.json`、`json/status_effects.json` 一起复制进游戏目录；只换 JSON 会因为状态类不存在而报错。

**两处需要实战确认**：

1. **韦驮天的「费用变为 1」**——升级系统只有 `cost_reduction`，做不出绝对值，当前实现是费用 -1。若要「无论基础费用都变 1」，得写一个自定 `CardTrait`，超出 JSON 表达范围。
2. **超度技师的「回合开始重置自身」**——用 `on_team_turn_begin` 触发 `@CardEffectResetUnit`（目标 self）。重置是「牺牲 + 重新召唤」，在回合开始阶段跑这条链时要确认不会打断当回合的其它回合开始效果；若表现异常，退路是改成 `on_turn_begin`（该单位行动前）或退回一次性效果。

### 改精华的方法

1. 改 `json/essences.json` 里对应的 `upgrades` 条目（数值/状态/触发器）。
2. 要新机制就在同一文件加 `effects` + `character_triggers`，触发器记得写中英 `descriptions`，值用占位符。
3. 跑 `python validate.py`，它会拦住禁止字段和解析不到的引用。
4. 本地编译后跑 `test-content-runtime.ps1`，确认框架能合并并解析。

---

## 10. 验证状态（诚实说明）

- 已验证：`python validate.py` 通过（schema、双语、引用、Conductor id 展开、圣战字段白名单）；故意塞一个 `remove_upgrades` 会立刻报 `EssenceVajra: remove_upgrades is unsupported by DivineWar`。
- **已验证（插件层）**：`python validate.py` 通过；游戏启动日志里 Conductor 打印 14 条 `Register Essence for sanson.DevaClan-Character-…`，适配包打印 `Conductor essence provider ready.`，全程没有 `Could not find identifier` 与 `[Error]`（`sweep` / `burst` / `restricted` / `piercing` 都确认可解析）。
- **本环境限制**：`csc` 写不出 DLL（`error CS2012 … Access is denied`），所以 `build.ps1` 与 `test-content-runtime.ps1` 跑不了。本功能纯 JSON，DLL 不用重编，不影响测试；但发版前请在本机跑一次：

```powershell
./build.ps1 -GameDir "D:/SteamLibrary/steamapps/common/Monster Train 2" -DotnetDir "D:/game/火车/dotnet"
powershell -NoProfile -ExecutionPolicy Bypass -File ./test-content-runtime.ps1
```

- **未验证（战斗内行为）**，按优先级：
  1. **主动能力替换**：融合后接收者的主动能力是否变成新能力（图标、CD、可用状态都换掉），原本的能力是否干净消失；
  2. **回合开始重置**（超度技师精华）：不打断当回合其它回合开始效果、不无限循环；
  3. **`sweep`**：融合后攻击是否真的打全房间；`-10 攻` 在低攻单位上是否被压到 0；
  4. 卡面文字与存档读回。

---

## For modders (English summary)

Register essences with Conductor, not with Divine War. Add an `essences` section mapping a character id to a `CardUpgradeData` upgrade; players install `DivineWar_Conductor_Adapter` and the temple reads them. No dependency on Divine War or the adapter is needed, and no C# is required.

Divine War rebuilds the upgrade instead of using it directly, and only supports: `bonus_damage`, `bonus_hp`, `bonus_size` (≥0), `cost_reduction`, `status_effect_upgrades`, `trait_upgrades`, `trigger_upgrades`, `card_trigger_upgrades`, `room_modifier_upgrades`, `ability_upgrade`, plus `descriptions` / `show_description_on_cards`. Anything using `filters`, `remove_upgrades`, `remove_trait_upgrades`, `room_ability_upgrade`, `bonus_heal`, `x_cost_reduction`, upgrade slots/equipment, or the scaling flags is reported as unsupported at the temple. `ability_upgrade` grants an active ability and replaces the recipient's own one unless `does_not_replace_ability` is true (in which case Divine War refuses recipients that already have an ability). Cost can only be reduced, never set to an absolute value.

Banner and subtypes are transferred automatically from the donor and are not configurable. Stats are baked into the fused card's id at fusion time, mechanics are rebuilt from the current definition on load — so changing mechanics retroactively affects existing saves, and renaming an essence upgrade id breaks them. Treat published ids as permanent.
