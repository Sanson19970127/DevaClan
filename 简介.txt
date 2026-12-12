# 天人氏族 · Deva Clan



**为《怪物火车 2》带来一个融合赛博科技与佛教意象的全新氏族。**



储存充能，连续发动主动能力；重置躯体，串联死亡与重置；驾驭业力，与逐渐觉醒的机械造物一同寻找“完美秩序”。



作者：**sanson** ｜ 当前版本：**0.5.1 · 测试版** ｜ 语言：**简体中文 / English**



*English introduction follows the Chinese section.*



## 模组内容



| 内容 | 数量 |

| --- | --- |

| 全新氏族 | 1 个：天人 |

| 英雄 | 2 位 |

| 英雄升级路线 | 6 条，每位英雄 3 条，每条 3 级 |

| 常规卡牌 | 40 张：13 张单位、20 张法术、3 张房间、3 张装备 |

| 氏族遗物 | 13 件 |



卡牌数量包含 2 张初始卡，不含英雄卡、主动能力及无卡牌的衍生造物。另有完美造物、那由多的巨大造物等衍生单位。



模组支持**简体中文与英文**，包含氏族、卡牌、英雄、关键词、遗物及趣闻文本。



## 0.5.1 更新



### 平衡与修复



- **清净**：从“施加沉默一回合”改为“施加静默 1”，并造成 5 点伤害；卡面同步改为“静默1”。

- **造物金刚**：杀戮被动改为“获得1点充能”；金刚怒目击杀按一次杀戮结算，不再额外统计，避免重复获得充能。圣战精华同步。

- **造物金刚精华**：新增 **+2 格**容量。

- 修复放下单位、选择单位、单位触发杀戮等操作时镜头在目标间快速晃动的问题：充能变化时不再反复刷新房间附加物显示。

- 封面使用 `概念图/封面/0.5.1封面.png`。



### 验证



- 136 项托管战斗回归；600 项内容/运行时检查；113 项本地化检查；43 个 Harmony 目标。

- 0.5.1 为新改动的实机验证版本。



## 0.5.0 更新



### 圣战模式 · 单位精华



- 为 14 张可上牌单位各登记一份**手写精华**，走 Conductor 的 `essences` 段。玩家在同一配置里装 `DivineWar` 与 `DivineWar_Conductor_Adapter` 后，在圣战神庙献祭天人单位就能带走对应机制；不装圣战则完全不受影响（本模组**不依赖**圣战或适配包）。

- 精华形态分两类：数值/关键词（如 `sweep`、`piercing`、`burst`），以及**直接替换接收者主动能力**（诵经、蛛丝牵引、韦驮天之速、金刚怒目、靡靡之音）——后者是刻意的设计，有些单位的存在意义就是它的能力。

- 设计说明与字段约束见 `docs/DivineWar-Essence.md`。



### 新增状态与引擎改动



- 新增状态「业力全留」（`essenceRetention`）。`TurnStart` 增加逐单位判定：带此状态的单位在回合开始时保留**全部**业力，不再按本层「他化自在」等级/盛宴楼层折算。该状态目前只由沉湎罪人的精华授予。



### 发版说明



- 本版包含 DLL 改动（新状态类 + `TurnStart` 判定），**必须整包更新**，不能只替换 JSON，否则会因找不到状态类而报错。

- 前置框架不变：Trainworks Reloaded **0.8.2**、Conductor **0.6.1**。



## 0.4.1 更新



### 前置框架



- Trainworks Reloaded：**0.8.2**

- Conductor：**0.6.1**



### 本版重点



- 使用 Conductor 0.6.1 的原生 Evoke，不再自定义修改 Evoke 触发器；房间主动能力现在由框架直接触发营造。

- 修复真言、苦修、纵欲等法术打双层石后不生效的问题；其他可双层法术同步检查。

- 灵魂备份：2 → **1 费**，属性 20/20 → **10/10**。

- 清理业力/临时造物的关键词说明中的异常富文本代码；守卫造物不再重复显示“复仇”文字。



### 平衡调整



- 苦修：2 → **3 费**。

- 真言：0 → **1 费**。

- 魔罗·阿修罗 II：**+10 攻击力、多重攻击 1**；杀戮充能 2 → **1**。



### BUG 修复



- 修罗场不再让飞行 BOSS/楼层 BOSS 提前进入持续战斗或拆层；普通非 BOSS 敌人仍正常获得不懈。

- 妙音歌姬的主动能力现在同时施加**眩晕 1 和缠绕 1**，不再随机二选一。

- 重置关键词描述改为“触发死亡效果，但不触发召唤效果”。



### 新卡：纵欲 / Debauchment



- **2 费稀有法术（蓝卡）**。

- 将一个友方角色的生命值变为 1，然后令其获得 **4 层业力**。

- 替换原卡“入定”。



### 保留内容



- 两首氏族战斗曲《那由多的脉冲》《薪火与线香》仍会进入普通战斗随机池。

- 业力卡面显示、重置青色闪光与文字提示继续保留。



## 测试版声明



本模组目前仍处于测试阶段，**不代表最终成品**。卡牌平衡、机制表现、美术和文本均可能在后续版本中调整，也可能存在尚未发现的错误或兼容性问题。欢迎试玩并反馈！



本模组的原创图片和代码均由 **AI 生成**；部分 UI 使用了 **game-icons.net** 提供的免费素材，相关素材版权归各自作者所有。



## 安装与前置模组



### 推荐安装方式



1. 在支持《怪物火车 2》的 Thunderstore 模组管理器中选择游戏，并创建或选择一个配置。

2. 搜索并安装 **DevaClan**，同时安装下方列出的前置依赖。

3. 从模组管理器的 **Start modded / 启动模组游戏** 入口启动游戏。

4. 在氏族选择界面选择“天人”，开启新的一局。



### 前置依赖



| 前置模组 | 版本 |

| --- | --- |

| BepInExPack | 5.4.2100 |

| Trainworks Reloaded | 0.8.2 |

| Conductor | 0.6.1 |



### 手动安装



1. 关闭游戏，按照各前置模组的说明完成安装。

2. 解压本模组的 Thunderstore ZIP，将 `plugins/DevaClan` 文件夹复制到游戏目录的 `BepInEx/plugins/` 下。

3. 确认最终路径为 `BepInEx/plugins/DevaClan/DevaClan.dll`，且同一文件夹中包含完整的 `json` 和 `textures` 文件夹。

4. 启动游戏并新开一局。



更新旧版本时，请先备份并移走原来的 `DevaClan` 文件夹，再放入新版完整文件夹，避免残留旧数据。测试版之间的旧存档兼容性暂不保证。



## 来自模拟世界的天人



天人生活在一个由神明模拟出的世界中。这个世界最初被创造出来，是为了探索某种“完美秩序”。高度发达的科技赋予了天人近乎永恒的生命，却也让他们的文明陷入停滞：当生存不再是难题，漫长的岁月便被无尽的享乐填满。



他们掌握了从分子层面重塑躯体的“重置”技术。肉体可以修复，灵魂承受的痛苦却难以抹去。为此，天人的领袖“魔罗”波旬创造了由 AI 驱动的机械生命体——**造物**，让它们承担劳作，并承受一次次重置。



然而，一部分造物逐渐觉醒了自我意识。它们开始质疑创造者的怠惰，并试图寻找属于自己的道路。



火车一行与生命之母的战斗撕开了次元裂隙。天人和造物由此来到《怪物火车》的世界，加入了火车联盟。有人将战争视为新鲜的消遣，有人寻找重建秩序的契机，也有人希望在这里学会如何真正地活着。



## 特色机制



### 充能 · Charge



一种在**单场战斗中储存、供己方共享**的额外资源。当单位主动能力处于冷却中时，你可以消耗等于其**剩余冷却回合数**的充能，再次发动该能力。



例如，某个能力还需冷却 2 回合，就需要 2 点充能才能提前使用；充能不足时无法发动。合理安排充能获取与消耗，就能在一个回合内连续行动。



### 重置 · Reset



**消灭一个友方单位，再在原位置重新召唤它。**



重置会触发死亡相关效果，但不会触发召唤效果，并清除临时增益与减益，但会保留业力。它既能用于重整战场，也能与死亡和重置专属效果组成连锁。



### 业力 · Karmergy



每层业力提供 **+10 攻击 / +10 生命**。默认在你的回合开始时失去，但**死亡、回手和重置不会直接使其消失**。



利用业力创造当回合的爆发，再通过特定英雄路线与卡牌保留或转化它，是天人的重要玩法之一。



### 营造 · Evoke



当**本层单位的主动能力被发动**时，带有营造的单位会触发对应效果。本模组还支持由本层房间主动能力触发营造。



营造来自前置模组 **Conductor**。在天人的体系中，它能将一次能力发动转化为额外攻击、属性增长或其他收益，与充能形成连续行动的组合。



### 造物 · Construct



天人创造的机械生命体，也是模组中的特殊亚种族。围绕造物，你可以组织召唤、牺牲、重置和强化的循环，搭配专属卡牌与遗物，构建自己的机械军团。



## 与圣战模式（DivineWar）兼容



本氏族 14 张可上牌单位（含初始单位「那由多的造物」）都登记了**手写精华**。同时安装 `DivineWar` 与 `DivineWar_Conductor_Adapter` 后，在圣战神庙献祭天人单位，带走的就不是圣战按属性临时折算的数值，而是下面那张表里的机制。



接入只用到 JSON（Conductor 的 `essences` 段）：本模组**不依赖**圣战，也不依赖适配包，没装圣战时一切照旧。



- 精华设计与接入说明：`docs/DivineWar-Essence.md`

- 实现：`json/essences.json`（精华、升级、效果、触发器都在一个文件里，不改动既有内容文件）

- 校验：`validate.py` 会拦下圣战无法重建的升级字段（如 `remove_upgrades`）



## 两位英雄



### “魔罗”波旬 · Mara poshin



模拟世界中神明的化身，天人的创造者与领袖。波旬拥有操纵能量、创造生命的力量，却始终无法实现他追求的完美秩序。



他的三条升级路线分别围绕**造物召唤、业力积累与直接进攻**展开：



- **造物主 / Creator**：通过“完美创造”在身前召唤临时的完美造物。

- **他化自在 / Liberation**：通过营造获得业力，并帮助本层友方保留业力。

- **阿修罗 / Asura**：以多重攻击斩杀敌人，通过杀戮获取充能。



### “初号机”那由多 · Nayuta, Unit Zero



波旬创造的第一个造物，也是最早觉醒自我意识的造物。她带领造物登上火车，希望找到属于它们的“完美之道”。



她的三条升级路线分别围绕**连锁攻击、群体强化与造物成长**展开：



- **伺服器 / Server**：以营造触发立即攻击，配合多重攻击形成持续攻势。

- **蜂群攻势 / Swarm Assault**：提高本层友方攻击力，并为友方造物提供附魔。

- **再创造 / Recreation**：召唤那由多的巨大造物，并通过重置和永久强化培养核心战力。



## 错误反馈与交流



请添加作者 **QQ：3089185015**，反馈错误、平衡建议或游玩体验。



报告问题时，如果方便，请附上模组版本、使用的其他模组、问题发生的步骤，以及截图或 `BepInEx/LogOutput.log` 日志。



---



# Deva Clan — English



**A new clan for Monster Train 2, blending cybernetic technology with Buddhist imagery.**



Store Charge to activate abilities repeatedly, Reset bodies to chain death effects, and harness Karmergy alongside a growing army of self-aware Constructs.



**Author:** sanson · **Version:** 0.5.1 Beta · **Languages:** Simplified Chinese and English



## What's Included



- **1 new clan** and **2 champions**.

- **6 champion upgrade paths**, with 3 paths per champion and 3 tiers per path.

- **40 regular cards:** 13 units, 20 spells, 3 room cards and 3 equipment cards.

- **13 clan artifacts**, plus summoned Constructs and custom mechanics.



The card count includes the two starter cards and excludes champions, active abilities and cardless summoned units. Chinese and English text is provided for the clan, champions, cards, keywords, artifacts and lore.



## 0.5.1 Changes



### Balance and fixes



- **Purify**: now applies **Silence 1** (instead of silence until end of turn) and deals 5 damage; card text updated.

- **Vajra Construct**: Slay now grants **1 Charge** per trigger. Vajra Glare kills resolve as Slay once; no extra ability-side counting. Divine War essence updated too.

- **Vajra essence**: now also grants **+2 capacity**.

- Fixed the camera rapidly jumping between targets while placing/selecting units or triggering Slay by no longer refreshing the room-attachment display on every Charge change.

- Cover uses `概念图/封面/0.5.1封面.png`.



### Validation



- 136 combat managed checks; 600 content/runtime checks; 113 localization checks; 45 Harmony targets.

- 0.5.1 changes require in-game playtesting.



## 0.5.0 Changes



### Divine War essences



- Every one of the 14 playable units now registers a **hand-authored essence** through Conductor's `essences` section. With `DivineWar` and `DivineWar_Conductor_Adapter` installed, sacrificing a Deva unit at the Divine Temple carries real mechanics instead of Divine War's stat-only fallback. Neither mod is a dependency here.

- Two kinds of essences: stats/keywords (`sweep`, `piercing`, `burst`) and **ability replacement** (Chant, Silk Pull, Idaten's Speed, Vajra Glare, Siren Song). The latter is deliberate: some units only exist for their ability.

- Design notes and field constraints: `docs/DivineWar-Essence.md`.



### New status and engine change



- New status `essenceRetention` ("Karmergy Kept"). `TurnStart` now checks it per unit: a unit carrying it keeps **all** Karmergy at turn start instead of the floor-wide Liberation/Feast ratio. Currently granted only by the Indulgent Sinner essence.



### Release note



- This build changes the DLL (new status class + `TurnStart` check), so **update the whole package**, not just the JSON, or the status class will be missing.

- Framework requirements unchanged: Trainworks Reloaded **0.8.2**, Conductor **0.6.1**.



## 0.4.1 Changes



### Frameworks



- Trainworks Reloaded: **0.8.2**

- Conductor: **0.6.1**



### Balance



- Asceticism: 2 → **3 cost**.

- Mantra: 0 → **1 cost**.

- Mara Asura II: **+10 attack and Multistrike 1**; Slay Charge 2 → **1**.



### Bug Fixes



- Asura Arena no longer makes flying or floor bosses enter relentless combat or destroy the floor early. Non-boss enemies still receive Relentless normally.

- Melodic Siren now applies **Dazed 1 and Rooted 1** together, instead of choosing one at random.

- The Reset keyword now says it triggers death effects, but not summon effects.



### New Card: Debauchment



- **2-cost rare spell (blue)**.

- Set a friendly unit's Health to 1, then give it **4 Karmergy**.

- Replaces the old card Samadhi.



### Retained



- The two clan battle tracks, *Nayuta's Pulse* and *Embers and Incense*, remain in the normal battle music rotation.

- The Karmergy count on returned unit cards and the cyan Reset flash/notice remain.



## Beta Notice



This mod is still in testing and **does not represent the final product**. Balance, mechanics, artwork and text may change, and bugs or compatibility issues may remain. Feedback is welcome!



The mod's original artwork and code were generated using **AI**. Some UI assets use free resources from **game-icons.net**; those assets belong to their respective creators.



## Installation



Use a Thunderstore mod manager that supports **Monster Train 2**. Select the game and a profile, install **DevaClan** with its dependencies, then launch using **Start modded**. Choose Deva and begin a new run.



Dependencies declared by this release:



| Dependency | Version |

| --- | --- |

| BepInExPack | 5.4.2100 |

| Trainworks Reloaded | 0.8.2 |

| Conductor | 0.6.1 |



For manual installation, close the game and install the dependencies according to their instructions. Extract the Thunderstore package and copy `plugins/DevaClan` into the game's `BepInEx/plugins/` folder. The final location should be `BepInEx/plugins/DevaClan/DevaClan.dll`, with the complete `json` and `textures` folders beside it.



When updating, back up and move the old DevaClan folder out before installing the new one. Save compatibility between beta versions is not guaranteed.



## A Civilization Beyond the Rift



The Deva inhabit a world simulated by a deity in search of a perfect order. Their technology grants near-eternal life, but their civilization has stagnated, trading purpose for endless pleasure. Reset technology repairs their bodies, yet leaves wounds upon the soul.



Their creator, Mara poshin, built AI-driven mechanical lifeforms called Constructs to bear this burden. Some eventually awakened to self-awareness and began searching for a future beyond their creators' complacency.



When the train's battle with the Mother of All opened a rift between dimensions, both Deva and Constructs entered the world of Monster Train. Some joined the alliance for entertainment, others to pursue knowledge—or a new vision of perfection.



## Core Mechanics



- **Charge:** A shared resource stored for the current battle. Spend Charge equal to a unit ability's remaining cooldown to activate it early. An ability with 2 turns remaining costs 2 Charge; insufficient Charge prevents activation.

- **Reset:** Kill a friendly unit and resummon it in the same position. This triggers death effects but not summon effects, and clears temporary buffs and debuffs while retaining Karmergy.

- **Karmergy:** Each stack grants **+10 attack and +10 health**. It normally expires at the start of your turn, but survives death, returning to hand and Reset. Certain effects let you retain or convert it.

- **Evoke:** A trigger supplied by **Conductor**, activated when a unit ability is used on the same floor. Deva Clan also supports room abilities triggering Evoke on that floor.

- **Construct:** An artificial-life subtype with dedicated summon, sacrifice, Reset and enhancement synergies.



## Divine War Compatibility



All 14 playable units (including the starter unit Nayuta's Construct) register a hand-authored essence through Conductor's `essences` section, so the Divine War temple uses real mechanics instead of its stat-only fallback. Install `DivineWar` and `DivineWar_Conductor_Adapter` alongside this mod; neither is a dependency here, and nothing changes without them. See `docs/DivineWar-Essence.md`.



## Champions



### Mara poshin



The creator and leader of the Deva. His paths focus on **Construct summoning, Karmergy accumulation and direct attacks**:



- **Creator:** summon temporary Perfect Constructs in front of him.

- **Liberation:** gain Karmergy through Evoke and help allies retain it.

- **Asura:** kill enemies with Multistrike and gain Charge through Slay.



### Nayuta, Unit Zero



The first Construct created by Mara poshin, and the first to awaken. Her paths focus on **chained attacks, team enhancement and Construct growth**:



- **Server:** trigger immediate attacks through Evoke and chain them with Multistrike.

- **Swarm Assault:** increase friendly attack and enchant friendly Constructs.

- **Recreation:** summon Nayuta's Giant Construct and improve it through Reset and permanent upgrades.



## Feedback



Please contact the author on **QQ: 3089185015** with bug reports, balance suggestions or gameplay feedback. Include the mod version, other installed mods, reproduction steps, and screenshots or `BepInEx/LogOutput.log` when possible.

