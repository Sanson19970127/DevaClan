# 天人氏族 0.3.9 舒适性功能

基线：0.3.8（两首战斗曲已进随机池，0.3.7 平衡/修复保留）。

## 1. 卡面显示当前业力

### 行为

单位卡回到手牌后，如果 `BattleMemory.Active.Karma` 中还有该卡的业力数量，卡面末尾追加：

- 中文：`业力：N`
- English：`Karmergy: N`

只显示当前记忆中的数量，不改变“回合开始清空业力记忆”的既有规则。

### 实现

- 新增 `KarmaCardText`：`CardState.GenerateCardBodyText` 的 Postfix。
  - 只对 `IsMonsterCard()` 生效。
  - 从 `BattleMemory.Active.Karma[card]` 读取数量。
  - 数量为 0 时不加行。
- `ReturnMemory` 在 `ReturnUnitCardToHand` 保存业力后立即刷新卡面。
- `TurnStart` 在 `Karma.Clear()` 后刷新当前手牌，避免旧数字残留。
- 本地化词条：`sanson.DevaClan_KarmaOnCard`。

### 已知边界

- 显示跟随 `BattleMemory.Active.Karma` 的生命周期；回合开始清空后不再显示。
- 如果同一张卡在 UI 里使用了不同的 `CardState` 实例，可能需要在后续测试中补一层按卡牌 ID 的回退查找。

## 2. 重置视觉提示

### 行为

重置成功后：

- 新单位闪一次青色：`CharacterUI.DoColorFlash(0.45s, RGB(0.15, 0.9, 1.0))`
- 单位头顶显示短提示：`重置！` / `Reset!`

预览/回溯模式跳过。

### 实现

- 新增 `ResetVisuals.Show(CharacterState)`。
- 在 `Effects.Reset` 的替代单位生成完成后调用。
- 本地化词条：`sanson.DevaClan_ResetFlash`。

### 为什么用颜色闪光

- 不需要新 prefab / 贴图 / asset bundle。
- 不受单位骨架/朝向影响。
- 与死亡特效、召唤动画不冲突。

## 3. 如果以后要换成自定义 VFX

需要准备：

1. **Unity 2022.3 可用的特效 prefab**
   - 根节点带 `ParticleSystem`。
   - 根节点带游戏的 `VFXData` 组件，设置 `duration` 等字段。
   - 可选 `CoreSoundEffectHolder` 挂音效。
   - 粒子材质/贴图随 prefab 一起打进 asset bundle。

2. **一个 `VfxAtLoc` 资源**
   - `spawn_location` 建议 `character_center`。
   - `vfx_left` / `vfx_right` 指向 prefab。
   - 左右可共用同一个 prefab。

3. **Trainworks `vfxs` JSON 条目**
   - 例如 `id: "ResetFlashVfx"`、`spawn_location: "character_center"`、`vfx_left/right` 引用 prefab。
   - 代码里把 `ResetVisuals` 的 `DoColorFlash` 换成 `character.GetCharacterUI().ShowEffectVFX(character, vfxAtLoc)`。

最省事的方式是直接复用游戏里已有的一个短 VFX（例如受击/闪现类），不用新增资源；如果要做专属效果，再按上面的 prefab 结构准备。

## 4. 验证

- 编译通过。
- 135 项托管战斗回归。
- 316 项内容/运行时检查。
- 113 项本地化检查。
- 41 个 Harmony 入口与参数检查。
- 0.3.8 音频已由用户实机验证；0.3.9 待实测：
  1. 带业力的单位回手，卡面显示正确数量。
  2. 回合开始记忆清空后，手牌数字消失。
  3. 重置时新单位青色闪光 + “重置！”提示。
  4. 预览/回溯模式不闪。
  5. 0.3.8 两首战斗曲仍正常。

## 5. 安装

关闭游戏，完整替换 `BepInEx/plugins/DevaClan`。
