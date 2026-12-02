# 天人氏族 / Deva Clan 0.3.8

0.3.7 的平衡与美术不变，本版为天人社加入两首战斗曲，并把它们放进游戏的随机战斗曲池。

## 本版改动

- **两首战斗曲进随机池**
  - 《那由多的脉冲》`audio/nayuta_pulse.ogg`（3:33）
  - 《薪火与线香》`audio/incense_ember.ogg`（3:18）
  - 每场普通战斗从「原版氏族战斗曲 + 这两首」里随机抽一首，抽过的不重复直到轮完一轮。
  - Boss / 剧本战保持游戏指定的曲目，不覆盖。
  - 暂停菜单与战斗提示的曲名走本地化词条（中/英）。
  - 曲子缺失时该曲自动不进池，不崩游戏。

## 为什么不能只写 JSON

Trainworks 的氏族（`classes`）没有任何音乐字段，`audio_clips` 只负责把文件读成 `AudioClip`；
游戏的曲库是 `CoreMusicData.Tracks[]`，随机池是 `SoundManager.battleMusicTracks`（私有的序列化列表），
两者都没有 JSON 入口。所以本版用代码在运行时把曲目登记进去。

## 实现要点

| 文件 | 作用 |
| --- | --- |
| `json/audio_clips.json` | 声明两个音频：`nayuta_pulse` / `incense_ember` |
| `json/localization_terms.json` | 两个曲名词条（中/英） |
| `src/BattleMusicPool.cs` | 追加 `MusicDefinition`、登记随机池、开战前重建被卸载的音源 |
| `src/Plugin.cs` | `Railend` 里把 `IRegister<AudioClip>` 和插件目录交给 BGM 模块 |

细节：

- 新曲目复制原版战斗曲的 `Mixer` / `Snapshots`，音乐音量滑条和战斗 Base/High 分层照常生效；
  原版曲目本身不做任何修改。
- 只在 `PlayBattleMusic` 前做一次幂等登记（同一 `SoundManager` 不会重复添加）。
- 游戏停止音乐会 `UnloadAudioData()`；运行时 `AudioClip.Create` 造出来的 clip 卸载后
  `loadState` 并不可靠，靠状态检测会漏判（0.3.8 首版就是因此「同一次游戏里第二次抽到没声音」）。
  现在不再检测状态：在 `CoreAudioSystem.PlayMusic` 的 prefix 里，只要游戏真要播我们的曲子，
  就用缓存的 PCM 现做一份全新的 `AudioClip` 换进 `MusicDefinition`，播放的一定是干净数据；
  第一次播放直接用 Trainworks 解好的 clip（同时缓存 PCM），之后每次播放重建。

## 验证

- 编译通过（Roslyn 4.11，直接引用当前游戏 `Assembly-CSharp` 与 Trainworks 0.7.20 / Conductor 0.5.10）。
- 39 个 Harmony 入口与参数检查通过。
- `audio_clips` 与 `localization_terms` 两个段落对 Trainworks 官方 schema 校验 0 错误，音频文件存在。
- 用 Trainworks 自带的 NVorbis 离线解码两首曲子：212.9s / 198.2s 全部帧解出，峰值 0.985 / 0.967（不是静音），
  与运行时 Trainworks 载入走的是同一条解码路径。
- 插件在实机启动时正常加载（日志有 `Deva Clan 0.3.8 loaded`，无异常）。
- **战斗内注册与播放未实机验证**：本机启动只能到主菜单（内容容器要开局才构建），需要实际打一场确认。
  `validate.py`、`make_report.py` 与四套托管回归本机没跑（缺依赖），发布前按原流程补跑。

## 安装

关闭游戏，完整替换 `BepInEx/plugins/DevaClan`。不要只换 DLL 或混留旧 JSON。

## 实机验收

1. 打若干场普通战斗，两首曲子应随机出现；连续两轮内两首都应至少出现一次。
2. 同一首第二次被抽到时仍然有声（验证卸载重建）。
3. Boss 战仍是原版 Boss 曲。
4. 暂停菜单显示的曲名是「那由多的脉冲 / 薪火与线香」（英文界面为英文名）。
