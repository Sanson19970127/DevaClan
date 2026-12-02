# 给 Monster Train 2 的氏族 mod 加战斗 BGM

> 适用：BepInEx 5 + Trainworks Reloaded 0.7.20 + Conductor 0.5.10，C# mod（不只是纯 JSON）。
> 本文基于「天人氏族 / Deva Clan」0.3.8 的实装经验，代码可以直接抄去改。

## 1. 为什么框架里没有入口

先说结论，免得你翻遍 wiki：

- **氏族数据没有音乐字段**。氏族是 `ClassData`（对应 `classes` JSON），字段只有图标/颜色/英雄/卡池/解锁，没有任何 track 或 music。
- **Trainworks 没有音乐管线**。它只有两条音频相关的：`audio_clips`（把 `.ogg/.wav` 读成 `AudioClip`）和 `sound_effects`（音效 cue）。没有注册"音乐曲目"的 JSON。
- **音乐系统是运行时的 ScriptableObject + 私有列表**：

```
CoreAudioSystemData (资产)
  └─ MusicDefData : CoreMusicData
        └─ Tracks[] : MusicDefinition { Name, Mixer, Clips[{Clip, MixerGroup}], Snapshots[] }

SoundManager (预制体组件)
  ├─ battleMusicTracks        : List<BattleMusicTrack>   ← 随机战斗曲池（[SerializeField] private）
  ├─ battleMusicTrackRandomBucket : 抽签桶（抽过的移出，抽空后从池子补满）
  └─ bossBattleMusicTracks    : List<BattleMusicTrack>   ← 只被 GetBattleMusicTrack() 查表用

播放链路：
CombatManager → AdaptiveCombatMusicDriver.StartBattle(override)
             → SoundManager.PlayBattleMusic(crossfade, override)
             → audioSystem.PlayMusic(name)   // 按 Name 在 Tracks[] 里找
```

原版各氏族的战斗曲就是 `Tracks[]` 里的 `BattleMusic_Pyreborne`、`BattleMusic_Coven` 这类条目；
单场指定（Boss/剧本战）走 `ScenarioData.battleTrackNameData` → `PlayBattleMusic` 的 `trackNameOverride`。

所以要加自己的曲子，只有两条路：**改资产**（做不到，曲子在 bundle 里）或**运行时注册**（本文做法）。

## 2. 准备音频

- 只支持 **Ogg Vorbis**（Trainworks 用 NVorbis 解码）。`.wav` 必须 16-bit PCM，且路径后缀要改成 `.wav`。
- 44.1kHz 立体声最省事。3 分钟约 11–13MB。
- 文件放在插件目录下，路径写进 `audio_clips`。

`json/audio_clips.json`：

```json
{
  "audio_clips": [
    { "id": "nayuta_pulse", "path": "audio/nayuta_pulse.ogg" },
    { "id": "incense_ember", "path": "audio/incense_ember.ogg" }
  ]
}
```

`path` 相对**插件 DLL 所在目录**。音频文件必须真的存在，否则 Trainworks 只会打一条 warning。

曲名要进暂停菜单/战斗提示，就用 `localization_terms`（可选，但体验好很多）：

```json
{
  "localization_terms": [
    {
      "key": "sanson.DevaClan_BattleMusic_NayutaPulse",
      "texts": { "english": "Nayuta's Pulse", "chinese": "那由多的脉冲" }
    }
  ]
}
```

> key 一定带上自己的 mod 前缀，全 mod 全局唯一，撞车两边都会失效。

## 3. 运行时注册（核心）

三步：

1. **Railend** 里从容器拿 `IRegister<AudioClip>`，按 `id` 取到 Trainworks 载好的 clip；
2. 第一次战斗前，把 `MusicDefinition` 追加进 `CoreMusicData.Tracks`；
3. 把曲目登记进 `SoundManager.battleMusicTracks`，让它进入随机池。

关键反射点（Trainworks 0.7.20 / 游戏当前版本）：

| 目标 | 位置 | 说明 |
| --- | --- | --- |
| `AudioSystemData` | `CoreAudioSystem` 私有字段 | 拿 `MusicDefData` |
| `battleMusicTracks` | `SoundManager` 私有 `List<BattleMusicTrack>` | 随机池 |
| `bossBattleMusicTracks` | `SoundManager` 私有列表 | 只查表、不参与随机（想"能指定但不随机"就用这个） |

`BattleMusicTrack` 是 public 嵌套结构：`{ string publicTrackNameKey; string trackNameData; }`。
前者是本地化 key（`Localize()` 后显示），后者是 `MusicDefinition.Name`。

### 3.1 复制原版曲目的 Mixer / Snapshots

不要自己 new 一个空的 `MusicDefinition`：`Mixer`（AudioMixer）和 `Snapshots`（Base/High）决定了
音乐音量滑条、战斗强度分层和淡入淡出。正确做法是**找一条原版战斗曲当模板**，只替换 `Name` 和 `Clips`：

```csharp
CoreMusicData.MusicDefinition template = tracks.First(t =>
    t.Name != null && t.Name.StartsWith("BattleMusic_") &&
    t.Clips.Length > 0 && HasSnapshot(t, "Base") && HasSnapshot(t, "High"));

var definition = new CoreMusicData.MusicDefinition {
    Name = "BattleMusic_MyTrack",
    Mixer = template.Mixer,          // AudioMixer：音量路由与 Track1/Track2 切换
    Snapshots = template.Snapshots,  // Base/High 战斗分层
    Clips = new[] {
        new CoreMusicData.MusicClipDefinition {
            Clip = myClip,
            MixerGroup = template.Clips[0].MixerGroup   // 必须在音乐组里，否则音量滑条管不到
        }
    }
};
musicData.Tracks = musicData.Tracks.Append(definition).ToArray();
```

### 3.2 进随机池

```csharp
var list = AccessTools.Field(typeof(SoundManager), "battleMusicTracks")
                      .GetValue(soundManager) as List<SoundManager.BattleMusicTrack>;
list.Add(new SoundManager.BattleMusicTrack {
    trackNameData = "BattleMusic_MyTrack",
    publicTrackNameKey = "myMod_BattleMusic_MyTrack"
});
```

游戏在 `PlayBattleMusic` 里：抽签桶空 → 从 `battleMusicTracks` 全部拷进桶 → 随机抽一个并从桶里移除 →
抽空再补满。所以只要在**第一次战斗之前**加进列表，就会进入轮换；中途加也能进，但当前这一轮不会包含。

### 3.3 最容易被忽略的坑：曲目会被卸载

`CoreAudioSystem.StopMusicTrack` 在停止一条音乐时会调用：

```csharp
clips[i].Clip.UnloadAudioData();
```

对运行时 `AudioClip.Create` 造出来的 clip，**卸载后 `loadState` 并不可靠**（实测仍是 `Loaded`），
于是你会得到"同一场游戏里第二次抽到没声音"。别指望 `LoadAudioData()` 或状态判断，正确姿势是：

> **每次真要播这首曲子之前，用缓存的 PCM 现造一个新的 `AudioClip` 换进 `MusicDefinition`。**

实现要点：

- 第一次播放用 Trainworks 解好的 clip（同时 `GetData()` 把 PCM 缓存下来）；
- 之后每次播放前 `AudioClip.Create` + `SetData` 一份新的，替换 `definition.Clips[0].Clip`；
- 旧的**自己造的** clip 用 `UnityEngine.Object.Destroy` 释放；Trainworks 原始 clip 不要销毁（它在 `IRegister<AudioClip>` 里）；
- PCM 缓存每首约 75MB（3 分半、立体声、float）。嫌占内存可以降到 `short[]` 再转 float。

挂载点选 `CoreAudioSystem.PlayMusic` 的 prefix（harness 脚本里已验证 `PlayMusic(string, float, float)` 唯一）：

```csharp
[HarmonyPatch(typeof(CoreAudioSystem), "PlayMusic")]
static class PlayHook {
    static void Prefix(CoreAudioSystem __instance, string trackName) {
        // 命中自己的曲名 → 重建 clip 并替换回 MusicDefinition
    }
}
```

另外还需要一个"登记"挂载点。`SoundManager.Start` 的 postfix 和 `PlayBattleMusic` 的 prefix 都可以，
建议两处都挂、逻辑写成幂等（Start 可能早于你的 Railend 绑定，此时只能登记到曲库为空的状态）。

## 4. 完整骨架

```csharp
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using NVorbis;
using ShinyShoe.Audio;
using TrainworksReloaded.Base.Extensions;
using TrainworksReloaded.Core.Interfaces;
using UnityEngine;
using UnityEngine.Audio;

namespace MyMod;

internal static class BattleMusic {
    const string ModKey = "author.MyMod";
    const string ClipId = "my_track";
    const string TrackName = "BattleMusic_MyTrack";
    const string LabelKey = "author.MyMod_BattleMusic_MyTrack";

    static readonly FieldInfo AudioSystemDataField =
        AccessTools.Field(typeof(CoreAudioSystem), "AudioSystemData");
    static readonly FieldInfo BattleTracksField =
        AccessTools.Field(typeof(SoundManager), "battleMusicTracks");

    static AudioClip clip;          // 当前有效的 clip
    static AudioClip sourceClip;    // Trainworks 载入的原始 clip（首次播放用）
    static float[] pcm;             // 缓存 PCM，用于重建
    static AudioMixerGroup mixerGroup;
    static CoreMusicData musicData;
    static bool played;
    static string pluginDir;

    internal static void Bind(IRegister<AudioClip> clips, string directory) {
        pluginDir = directory;
        clips.TryGetValue(ModKey.GetId("AudioClip", ClipId), out sourceClip);
        clip = sourceClip;
    }

    internal static void Ensure(SoundManager sm) {
        if (musicData == null) {
            var system = sm.GetComponent<CoreAudioSystem>();
            var data = AudioSystemDataField?.GetValue(system) as CoreAudioSystemData;
            musicData = data?.MusicDefData;
            if (musicData?.Tracks == null || musicData.Tracks.Length == 0) return;
        }
        if (clip == null) return;
        if (musicData.Tracks.All(t => t.Name != TrackName)) AddDefinition();
        AddToRotation(sm);
    }

    static void AddDefinition() {
        var template = musicData.Tracks.FirstOrDefault(t =>
            t?.Clips is { Length: > 0 } c && c[0]?.Clip != null &&
            t.Name != null && t.Name.StartsWith("BattleMusic_") &&
            HasSnap(t, "Base") && HasSnap(t, "High"));
        if (template == null) return;
        mixerGroup = template.Clips[0].MixerGroup;
        var tracks = new List<CoreMusicData.MusicDefinition>(musicData.Tracks) {
            new CoreMusicData.MusicDefinition {
                Name = TrackName,
                Mixer = template.Mixer,
                Snapshots = template.Snapshots,
                Clips = new[] { new CoreMusicData.MusicClipDefinition { Clip = clip, MixerGroup = mixerGroup } }
            }
        };
        musicData.Tracks = tracks.ToArray();
    }

    static void AddToRotation(SoundManager sm) {
        var list = BattleTracksField?.GetValue(sm) as List<SoundManager.BattleMusicTrack>;
        if (list == null || list.Any(t => t.trackNameData == TrackName)) return;
        list.Add(new SoundManager.BattleMusicTrack {
            trackNameData = TrackName,
            publicTrackNameKey = LabelKey
        });
    }

    /// 每次播放前调用：保证交给游戏的是干净数据
    internal static void Refresh(CoreAudioSystem system, string trackName) {
        if (trackName != TrackName || clip == null) return;
        if (!played) {                       // 首次：Trainworks 的 clip 还是好的
            played = true;
            pcm ??= ReadPcm(clip);
            return;
        }
        pcm ??= ReadPcm(clip);
        if (pcm == null) return;

        var fresh = AudioClip.Create(ClipId, clip.samples, clip.channels, clip.frequency, false);
        if (fresh == null || !fresh.SetData(pcm, 0)) return;
        var old = clip;
        clip = fresh;
        var def = musicData?.Tracks?.FirstOrDefault(t => t.Name == TrackName);
        if (def != null) def.Clips = new[] {
            new CoreMusicData.MusicClipDefinition { Clip = fresh, MixerGroup = mixerGroup }
        };
        if (old != null && old != sourceClip) UnityEngine.Object.Destroy(old);
    }

    static float[] ReadPcm(AudioClip c) {
        if (c == null || c.loadState == AudioDataLoadState.Unloaded) return null;
        var data = new float[(long)c.samples * c.channels];
        return c.GetData(data, 0) ? data : null;
    }

    static bool HasSnap(CoreMusicData.MusicDefinition def, string name) =>
        def.Snapshots != null && def.Snapshots.Any(s => s != null && s.Name == name && s.Snapshot != null);
}

[HarmonyPatch(typeof(SoundManager), "Start")]
static class StartHook { static void Postfix(SoundManager __instance) => BattleMusic.Ensure(__instance); }

[HarmonyPatch(typeof(SoundManager), "PlayBattleMusic")]
static class BattleHook { static void Prefix(SoundManager __instance) => BattleMusic.Ensure(__instance); }

[HarmonyPatch(typeof(CoreAudioSystem), "PlayMusic")]
static class PlayMusicHook { static void Prefix(CoreAudioSystem __instance, string trackName) => BattleMusic.Refresh(__instance, trackName); }
```

Railend 里接一行：

```csharp
Railend.ConfigurePostAction(c =>
    BattleMusic.Bind(c.GetInstance<IRegister<AudioClip>>(), Path.GetDirectoryName(Info.Location)));
```

## 5. 自检清单

- [ ] `audio_clips` 的 `path` 文件真的在插件目录里（大小写、子目录都算）。
- [ ] 曲名 key 带 mod 前缀，`localization_terms` 里中英都有。
- [ ] 日志里能看到：`registered track ...`、`joined the random battle rotation`。
- [ ] 同一场游戏里，同一首被抽到第二次仍然有声（日志会有一次重建）。
- [ ] Boss/剧本战仍是原版曲目（它们通过 `trackNameOverride` 走 `ScenarioData`，不要覆盖）。
- [ ] 暂停菜单里的曲名正确。

## 6. 已知限制

- 这**不是**真正的"按氏族绑定"：原版也没有这种映射，随机池本来就是全氏族曲目轮换。
  如果确实想"只有某个氏族在局内才播"，可以在 `PlayBattleMusic` 的 prefix 里读
  `SaveManager.GetMainClass()/GetSubClass()` 的 `GetID()`，命中自己氏族时把 `trackNameOverride` 改成你的曲名
  （注意 `GetBattleMusicTrack()` 查表失败会导致静音，必须先把曲目登记进 `battleMusicTracks` 或 `bossBattleMusicTracks`）。
- 多条自建曲目共享同一条模板曲目的 `Mixer`。战斗开始时的 crossfade 是 0 秒，听感上没有问题；
  如果你要自定义非 0 的交叉淡入，建议再研究一下每首曲子独立的 `AudioMixer` 克隆。
- 字段名是**版本相关**的（`AudioSystemData` / `battleMusicTracks` / `bossBattleMusicTracks`）。
  游戏更新后先用 ILSpy 或 `AccessTools.Field` 校验一遍，别静默失败。
- 内存：每首首次播放后会缓存 PCM（3 分半约 75MB/首），这是为了重建时不必重新解码（解码一首要 1–3 秒）。

## 7. 参考

- Trainworks Reloaded wiki（`audio_clips` / `localization_terms`）
- 游戏侧类：`CoreAudioSystem`、`CoreMusicData`、`SoundManager`、`AdaptiveCombatMusicDriver`
- 实装：Deva Clan 0.3.8 的 `src/BattleMusicPool.cs`
