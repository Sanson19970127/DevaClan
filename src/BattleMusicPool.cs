using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using HarmonyLib;
using NVorbis;
using ShinyShoe.Audio;
using TrainworksReloaded.Base.Extensions;
using TrainworksReloaded.Core.Interfaces;
using UnityEngine;
using UnityEngine.Audio;

namespace DevaClan;

/// <summary>
/// 把本模组的战斗曲加入原版随机战斗曲池。
///
/// 游戏按名字从 <see cref="CoreMusicData.Tracks"/> 取曲目，随机池则是
/// <c>SoundManager.battleMusicTracks</c>（每场抽一首、抽过的先不放回，抽空再补满）。
/// 所以这里在 Railend 拿到 Trainworks 载入好的 AudioClip，在第一次战斗前把
/// MusicDefinition 追加进曲库、把曲目登记进随机池；不改任何原版曲目。
///
/// 注意：CoreAudioSystem 停止音乐会 UnloadAudioData()，运行时创建的音源在下一场
/// 会哑，因此这里在每场战斗开始前检查并重建（优先 LoadAudioData，失败就按文件重新解码）。
/// </summary>
internal static class BattleMusicPool
{
    private sealed class Entry
    {
        internal string ClipId;

        internal string TrackName;

        internal string LabelKey;

        /// <summary>Relative to the plugin directory, same path declared in json/audio_clips.json.</summary>
        internal string FilePath;

        internal AudioClip Clip;

        internal AudioMixerGroup MixerGroup;

        /// <summary>True when the clip was created here (and may be destroyed on rebuild).</summary>
        internal bool ClipOwned;

        /// <summary>The game already played this track once, so its clip data is suspect.</summary>
        internal bool Played;

        /// <summary>Cached PCM, only filled when the game unloads the clip and it has to be rebuilt.</summary>
        internal float[] Samples;

        internal int Channels;

        internal int Frequency;

        internal int Frames;
    }

    private static readonly Entry[] Entries =
    {
        new Entry
        {
            ClipId = "nayuta_pulse",
            TrackName = "BattleMusic_NayutaPulse",
            LabelKey = "sanson.DevaClan_BattleMusic_NayutaPulse",
            FilePath = "audio/nayuta_pulse.ogg"
        },
        new Entry
        {
            ClipId = "incense_ember",
            TrackName = "BattleMusic_IncenseEmber",
            LabelKey = "sanson.DevaClan_BattleMusic_IncenseEmber",
            FilePath = "audio/incense_ember.ogg"
        }
    };

    private static readonly FieldInfo AudioSystemDataField =
        AccessTools.Field(typeof(CoreAudioSystem), "AudioSystemData");

    private static readonly FieldInfo BattleTracksField =
        AccessTools.Field(typeof(SoundManager), "battleMusicTracks");

    private static CoreMusicData _musicData;

    private static string _pluginDirectory;

    /// <summary>Called once from Railend with the registered clips.</summary>
    internal static void Bind(IRegister<AudioClip> clips, string pluginDirectory)
    {
        _pluginDirectory = pluginDirectory;
        int loaded = 0;
        foreach (Entry entry in Entries)
        {
            AudioClip clip = null;
            if (clips != null &&
                clips.TryGetValue("sanson.DevaClan".GetId("AudioClip", entry.ClipId), out AudioClip registered))
            {
                clip = registered;
            }
            if (clip != null)
            {
                entry.Clip = clip;
                entry.Channels = Mathf.Max(1, clip.channels);
                entry.Frequency = Mathf.Max(8000, clip.frequency);
                entry.Frames = clip.samples;
                loaded++;
                Plugin.Log.LogInfo("Deva battle music: loaded '" + entry.ClipId + "' (" + clip.length.ToString("0.0") + "s).");
            }
            else
            {
                Plugin.Log.LogWarning("Deva battle music: AudioClip '" + entry.ClipId + "' is missing; '" +
                                      entry.FilePath + "' will not join the battle rotation.");
            }
        }
        Plugin.Log.LogInfo("Deva battle music: " + loaded + "/" + Entries.Length + " tracks ready for the random battle pool.");
    }

    /// <summary>Idempotent: safe to call before every battle.</summary>
    internal static void Ensure(SoundManager soundManager)
    {
        if (soundManager == null)
        {
            return;
        }
        if (_musicData == null && !TryResolveMusicData(soundManager))
        {
            return;
        }
        // SoundManager.Start can fire before Railend binds the clips, so this is
        // re-run per battle and must stay idempotent per track. Clips are made
        // playable first: the file fallback can create a clip that then needs a
        // definition, and the definition needs the clip's mixer group.
        EnsureClipPresent();
        AddDefinitions();
        EnsureRotationEntries(soundManager);
    }

    private static bool TryResolveMusicData(SoundManager soundManager)
    {
        CoreAudioSystem audioSystem = soundManager.GetComponent<CoreAudioSystem>();
        CoreAudioSystemData audioData = audioSystem == null
            ? null
            : AudioSystemDataField?.GetValue(audioSystem) as CoreAudioSystemData;
        CoreMusicData musicData = audioData?.MusicDefData;
        if (musicData == null || musicData.Tracks == null || musicData.Tracks.Length == 0)
        {
            return false;
        }
        _musicData = musicData;
        return true;
    }

    private static void AddDefinitions()
    {
        CoreMusicData.MusicDefinition template = PickTemplate(_musicData.Tracks);
        if (template == null)
        {
            Plugin.Log.LogWarning("Deva battle music: no vanilla battle track to clone; keeping vanilla music only.");
            return;
        }
        foreach (Entry entry in Entries)
        {
            if (entry.Clip == null || Find(entry.TrackName) != null)
            {
                continue;
            }
            entry.MixerGroup = template.Clips[0].MixerGroup;
            CoreMusicData.MusicDefinition definition = new CoreMusicData.MusicDefinition
            {
                Name = entry.TrackName,
                // Reuse the vanilla track's mixer and snapshots: the music volume
                // slider, the music mix routing and the Base/High combat layers keep working.
                Mixer = template.Mixer,
                Snapshots = template.Snapshots,
                Clips = new[]
                {
                    new CoreMusicData.MusicClipDefinition { Clip = entry.Clip, MixerGroup = entry.MixerGroup }
                }
            };
            CoreMusicData.MusicDefinition[] tracks = new CoreMusicData.MusicDefinition[_musicData.Tracks.Length + 1];
            Array.Copy(_musicData.Tracks, tracks, _musicData.Tracks.Length);
            tracks[tracks.Length - 1] = definition;
            _musicData.Tracks = tracks;
            Plugin.Log.LogInfo("Deva battle music: registered track " + entry.TrackName + " (template " + template.Name + ").");
        }
    }

    /// <summary>Fallback: build a clip for entries whose Trainworks clip never loaded.</summary>
    private static void EnsureClipPresent()
    {
        foreach (Entry entry in Entries)
        {
            if (entry.Clip != null)
            {
                continue;
            }
            if (entry.Samples == null)
            {
                entry.Samples = DecodeSamples(entry);
            }
            AudioClip clip = entry.Samples == null ? null : BuildClip(entry);
            if (clip != null)
            {
                entry.Clip = clip;
                entry.ClipOwned = true;
            }
        }
    }

    /// <summary>
    /// 游戏停止一条音乐会 UnloadAudioData() 掉它的音频数据；运行时用 AudioClip.Create
    /// 造出来的 clip 卸载后 loadState 并不可靠（上次就是栽在这里，第二场没声音）。
    /// 所以不再检测状态：只要游戏真要把某首曲子播出来，就用缓存的 PCM 现做一份全新的
    /// AudioClip 交给它，播放的一定是干净数据。
    /// </summary>
    internal static void RefreshForPlayback(CoreAudioSystem audioSystem, string trackName)
    {
        Entry entry = FindEntry(trackName);
        if (entry == null)
        {
            return;
        }
        if (audioSystem != null && audioSystem.GetCurrentMusicTrackName() == trackName)
        {
            return;
        }
        if (!entry.Played && entry.Clip != null && entry.Clip.loadState != AudioDataLoadState.Unloaded)
        {
            // First play: the clip Trainworks decoded is still fresh, so use it and
            // keep its PCM around for the rebuilds that follow the game's unload.
            entry.Played = true;
            if (entry.Samples == null)
            {
                entry.Samples = ReadSamples(entry);
            }
            return;
        }
        entry.Played = true;
        if (entry.Samples == null)
        {
            entry.Samples = ReadSamples(entry);
        }
        AudioClip clip = entry.Samples == null ? null : BuildClip(entry);
        if (clip == null)
        {
            return;
        }
        AudioClip previous = entry.Clip;
        bool previousOwned = entry.ClipOwned;
        entry.Clip = clip;
        entry.ClipOwned = true;
        CoreMusicData.MusicDefinition definition = Find(entry.TrackName);
        if (definition != null)
        {
            definition.Clips = new[]
            {
                new CoreMusicData.MusicClipDefinition { Clip = clip, MixerGroup = entry.MixerGroup }
            };
        }
        if (previousOwned && previous != null && previous != clip)
        {
            // Only our own rebuilds are destroyed: the Trainworks clip stays in its register.
            UnityEngine.Object.Destroy(previous);
        }
    }

    private static float[] ReadSamples(Entry entry)
    {
        if (entry.Clip != null && entry.Clip.loadState != AudioDataLoadState.Unloaded)
        {
            int frames = entry.Clip.samples;
            int channels = Mathf.Max(1, entry.Clip.channels);
            long total = (long)frames * channels;
            if (total > 0 && total <= int.MaxValue - 8)
            {
                float[] data = new float[(int)total];
                if (entry.Clip.GetData(data, 0))
                {
                    entry.Frames = frames;
                    entry.Channels = channels;
                    entry.Frequency = Mathf.Max(8000, entry.Clip.frequency);
                    return data;
                }
            }
        }
        return DecodeSamples(entry);
    }

    private static Entry FindEntry(string trackName)
    {
        if (trackName == null)
        {
            return null;
        }
        foreach (Entry entry in Entries)
        {
            if (entry.TrackName == trackName)
            {
                return entry;
            }
        }
        return null;
    }

    private static AudioClip BuildClip(Entry entry)
    {
        AudioClip clip = AudioClip.Create(entry.ClipId, entry.Frames, entry.Channels, entry.Frequency, false);
        if (clip == null)
        {
            return null;
        }
        if (!clip.SetData(entry.Samples, 0))
        {
            return null;
        }
        Plugin.Log.LogInfo("Deva battle music: rebuilt '" + entry.ClipId + "' for the next battle.");
        return clip;
    }

    /// <summary>Decodes the shipped ogg; the PCM is kept only after a clip had to be rebuilt.</summary>
    private static float[] DecodeSamples(Entry entry)
    {
        if (_pluginDirectory == null)
        {
            return null;
        }
        string path = Path.Combine(_pluginDirectory, entry.FilePath);
        if (!File.Exists(path))
        {
            Plugin.Log.LogWarning("Deva battle music: " + entry.FilePath + " is missing.");
            return null;
        }
        try
        {
            using (MemoryStream stream = new MemoryStream(File.ReadAllBytes(path)))
            using (VorbisReader reader = new VorbisReader(stream, false))
            {
                int channels = reader.Channels;
                int frequency = reader.SampleRate;
                long frames = reader.TotalSamples;
                if (frames <= 0 || frames * channels > int.MaxValue - 8)
                {
                    return null;
                }
                float[] samples = new float[frames * channels];
                int read = 0;
                while (read < samples.Length)
                {
                    int count = reader.ReadSamples(samples, read, samples.Length - read);
                    if (count <= 0)
                    {
                        break;
                    }
                    read += count;
                }
                entry.Channels = channels;
                entry.Frequency = frequency;
                entry.Frames = (int)frames;
                return samples;
            }
        }
        catch (Exception exception)
        {
            Plugin.Log.LogWarning("Deva battle music: cannot decode " + entry.FilePath + " (" + exception.Message + ").");
            return null;
        }
    }

    private static void EnsureRotationEntries(SoundManager soundManager)
    {
        List<SoundManager.BattleMusicTrack> list =
            BattleTracksField?.GetValue(soundManager) as List<SoundManager.BattleMusicTrack>;
        if (list == null)
        {
            return;
        }
        foreach (Entry entry in Entries)
        {
            if (entry.Clip == null)
            {
                continue;
            }
            bool present = false;
            foreach (SoundManager.BattleMusicTrack existing in list)
            {
                if (existing.trackNameData == entry.TrackName)
                {
                    present = true;
                    break;
                }
            }
            if (present)
            {
                continue;
            }
            list.Add(new SoundManager.BattleMusicTrack
            {
                trackNameData = entry.TrackName,
                publicTrackNameKey = entry.LabelKey
            });
            Plugin.Log.LogInfo("Deva battle music: " + entry.TrackName + " joined the random battle rotation.");
        }
    }

    private static CoreMusicData.MusicDefinition Find(string trackName)
    {
        if (_musicData == null || _musicData.Tracks == null)
        {
            return null;
        }
        foreach (CoreMusicData.MusicDefinition definition in _musicData.Tracks)
        {
            if (definition != null && definition.Name == trackName)
            {
                return definition;
            }
        }
        return null;
    }

    private static CoreMusicData.MusicDefinition PickTemplate(CoreMusicData.MusicDefinition[] tracks)
    {
        CoreMusicData.MusicDefinition fallback = null;
        foreach (CoreMusicData.MusicDefinition candidate in tracks)
        {
            if (candidate == null || candidate.Clips == null || candidate.Clips.Length == 0 ||
                candidate.Clips[0] == null || candidate.Clips[0].Clip == null)
            {
                continue;
            }
            if (fallback == null)
            {
                fallback = candidate;
            }
            if (candidate.Name != null && candidate.Name.StartsWith("BattleMusic_", StringComparison.Ordinal) &&
                HasSnapshot(candidate, "Base") && HasSnapshot(candidate, "High"))
            {
                return candidate;
            }
        }
        return fallback;
    }

    private static bool HasSnapshot(CoreMusicData.MusicDefinition definition, string name)
    {
        if (definition.Snapshots == null)
        {
            return false;
        }
        foreach (CoreMusicData.MusicSnapshotDefinition snapshot in definition.Snapshots)
        {
            if (snapshot != null && snapshot.Name == name && snapshot.Snapshot != null)
            {
                return true;
            }
        }
        return false;
    }
}

[HarmonyPatch(typeof(SoundManager), "Start")]
internal static class BattleMusicPoolStartHook
{
    private static void Postfix(SoundManager __instance)
    {
        try
        {
            BattleMusicPool.Ensure(__instance);
        }
        catch (Exception exception)
        {
            Plugin.Log.LogError("Deva battle music startup registration failed: " + exception);
        }
    }
}

[HarmonyPatch(typeof(CoreAudioSystem), "PlayMusic")]
internal static class BattleMusicPoolPlayHook
{
    private static void Prefix(CoreAudioSystem __instance, string trackName)
    {
        try
        {
            BattleMusicPool.RefreshForPlayback(__instance, trackName);
        }
        catch (Exception exception)
        {
            Plugin.Log.LogError("Deva battle music clip refresh failed: " + exception);
        }
    }
}

[HarmonyPatch(typeof(SoundManager), "PlayBattleMusic")]
internal static class BattleMusicPoolHook
{
    private static void Prefix(SoundManager __instance)
    {
        try
        {
            BattleMusicPool.Ensure(__instance);
        }
        catch (Exception exception)
        {
            Plugin.Log.LogError("Deva battle music pool hook failed: " + exception);
        }
    }
}
