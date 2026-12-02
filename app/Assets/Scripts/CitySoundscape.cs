using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[Serializable] public class HarborCue { public string key; public string[] clips; }
[Serializable] public class HarborScore { public HarborCue[] cues; }

public static class CityCue {
    public const string Inspect = "inspect", Build = "build", Clear = "clear", Blessing = "blessing";
    public const string Briefing = "briefing", Chapter = "chapter", Ending = "ending";
    public const string Score = "score", Alarm = "alarm", Surf = "surf", Port = "port", Town = "town", Field = "field";
    public static readonly string[] All = {
        Inspect, Build, Clear, Blessing, Briefing, Chapter, Ending, Score, Alarm, Surf, Port, Town, Field
    };
}

public partial class AegeanGame {
    AudioSource chapterSource, ambience;
    Dictionary<string,AudioClip[]> cityAudio;
    float nextAmbient;
    int battleTrack;

    internal static Dictionary<string,AudioClip[]> LoadSoundscape() {
        var table = Resources.Load<TextAsset>("AmbientGroups");
        if (table == null) throw new InvalidDataException("Missing AmbientGroups.");
        var groups = JsonUtility.FromJson<HarborScore>(table.text)?.cues;
        if (groups == null) throw new InvalidDataException("Missing harbor cues.");
        var result = new Dictionary<string,AudioClip[]>();
        foreach (var cue in groups) {
            if (cue == null || !CityCue.All.Contains(cue.key) || result.ContainsKey(cue.key) ||
                cue.clips == null || cue.clips.Length == 0 || cue.clips.Distinct().Count() != cue.clips.Length)
                throw new InvalidDataException("Invalid harbor cue: " + cue?.key);
            var clips = new AudioClip[cue.clips.Length];
            for (int i = 0; i < clips.Length; i++) {
                string key = cue.clips[i];
                if (string.IsNullOrWhiteSpace(key) || key.Contains("/"))
                    throw new InvalidDataException("Invalid clip name in " + cue.key);
                clips[i] = Resources.Load<AudioClip>("HarborAudio/" + key);
                if (clips[i] == null) throw new InvalidDataException("Missing HarborAudio/" + key);
            }
            result.Add(cue.key, clips);
        }
        foreach (string key in CityCue.All)
            if (!result.ContainsKey(key)) throw new InvalidDataException("Missing harbor cue: " + key);
        return result;
    }

    void SetupAudio() {
        chapterSource = gameObject.AddComponent<AudioSource>();
        ambience = gameObject.AddComponent<AudioSource>();
        chapterSource.playOnAwake = ambience.playOnAwake = false;
        cityAudio = LoadSoundscape();
    }

    void Briefing() {
        if (automated || muted) return;
        chapterSource.Stop();
        chapterSource.clip = cityAudio[CityCue.Briefing][0];
        chapterSource.Play();
    }

    void Play(string cue) {
        if (automated || muted) return;
        var clips = cityAudio[cue];
        fx.PlayOneShot(clips[UnityEngine.Random.Range(0, clips.Length)], .38f);
    }

    void PlayMusic(bool battle) {
        if (music.isPlaying && battle == musicWasBattle) return;
        musicWasBattle = battle;
        var choices = cityAudio[battle ? CityCue.Alarm : CityCue.Score];
        music.clip = choices[(battle ? battleTrack++ : playlist++) % choices.Length];
        music.Play();
    }

    static string SoundGroup(Site site, Land land) {
        if (site != null && !site.Road)
            return site.key == "fish" || site.key == "trade" || site.key == "wharf" ? CityCue.Port : CityCue.Town;
        return land == Land.Water || land == Land.Coast ? CityCue.Surf : CityCue.Field;
    }

    void SoundAt(Vector2Int point, bool inspect) {
        if (muted || automated) return;
        var clips = cityAudio[SoundGroup(sim.At(point.x,point.y), sim.land.Get(point.x,point.y))];
        ambience.PlayOneShot(clips[UnityEngine.Random.Range(0,clips.Length)], inspect ? .54f : .31f);
    }

    void MixSound() {
        if (automated) return;
        chapterSource.mute = ambience.mute = fx.mute = music.mute = muted;
        ambience.volume = fx.volume = chapterSource.volume = Mathf.Clamp01(volume*2f);
        music.volume = volume * (chapterSource.isPlaying ? .32f : 1f);
        if (muted || paused || page != "" || Time.unscaledTime < nextAmbient) return;
        nextAmbient = Time.unscaledTime + UnityEngine.Random.Range(5f,10f);
        Vector2 center = view.center + UnityEngine.Random.insideUnitCircle * view.zoom * .62f;
        SoundAt(Vector2Int.RoundToInt(center),false);
    }
}
