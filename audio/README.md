# 天人社战斗 BGM

本目录放两首战斗曲，会加入游戏原版的**随机战斗曲池**：

| 文件 | 曲名 | 时长 |
| --- | --- | --- |
| `nayuta_pulse.ogg` | 那由多的脉冲 / Nayuta's Pulse | 3:33 |
| `incense_ember.ogg` | 薪火与线香 / Embers and Incense | 3:18 |

两首都是 Ogg Vorbis、44.1kHz 立体声——Trainworks 用 NVorbis 解码，**不支持 mp3/flac**。
换曲子时保持文件名不变即可，`json/audio_clips.json` 和代码都不需要改。

## 生效方式

- 每场普通战斗开始时，游戏从「原版氏族战斗曲 + 这两首」里随机抽一首；
  抽过的先不放回，抽空一整轮后才重新补满。
- Boss / 剧本战由游戏自己指定曲目，不会被替换。
- 暂停菜单和战斗提示里的曲名走 `json/localization_terms.json` 的词条（中/英），
  不再硬编码。

## 注意

- 游戏停止音乐会卸载 `AudioClip` 数据；每次要播放我们的曲子时都会用缓存 PCM 现做一份新的
  `AudioClip`（首次播放后缓存 PCM，每首约 75MB），所以同一场游戏里反复抽到也都有声。
- 曲子缺失时不会报错崩游戏：该曲自动不进池，BepInEx 日志里会有一条 warning。
