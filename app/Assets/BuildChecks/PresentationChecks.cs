#if AEGEAN_BUILD_CHECK
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    void TestPresentationAssets(Report report) {
        var failures = new List<string>();
        int motions = 0, variants = 0;
        var preview = gameObject.AddComponent<AudioSource>();
        preview.playOnAwake = false;
        preview.mute = true;
        try {
            var resolved = LoadSoundscape();
            var checkedClips = new HashSet<string>();
            foreach (var clips in resolved.Values) {
                foreach (var clip in clips) {
                    preview.clip = clip;
                    clip.LoadAudioData();
                    var samples = new float[Math.Min(8192, clip.samples * clip.channels)];
                    int offset = Math.Min(clip.samples / 8, clip.frequency / 2);
                    if (clip.samples <= 0 || clip.channels <= 0 || !clip.GetData(samples, offset) ||
                        !samples.Any(sample => Math.Abs(sample) > .00025f)) {
                        failures.Add("Audio samples in " + clip.name);
                    }
                    preview.Play();
                    preview.Stop();
                    checkedClips.Add(clip.name);
                    variants++;
                }
            }
            var packaged = Resources.LoadAll<AudioClip>("HarborAudio").Select(clip => clip.name);
            if (!checkedClips.SetEquals(packaged)) failures.Add("Unreferenced HarborAudio clip");
            var atlas = Resources.Load<Texture2D>("CityType");
            var metrics = JsonUtility.FromJson<MetricsFile>(Resources.Load<TextAsset>("TypeMetrics").text);
            if (metrics.alphabet != "ABCDEFGHIJKLMNOPQRSTUVWXYZ" || metrics.widths.Length != 26 ||
                metrics.widths.Any(width => width <= 0 || width > metrics.cellWidth) ||
                atlas.width != metrics.columns * metrics.cellWidth ||
                atlas.height != metrics.cellHeight * Mathf.CeilToInt(26f / metrics.columns)) {
                failures.Add("Harbor inscription geometry");
            }
            foreach (var figure in CityCharacters.All) {
                var animator = figure.Prefab.GetComponent<Animation>();
                var skin = figure.Prefab.GetComponent<SkinnedMeshRenderer>();
                if (skin == null || skin.sharedMesh == null || skin.bones.Length == 0) failures.Add(figure.name);
                foreach (string motion in figure.clips) {
                    var clip = animator.GetClip(motion);
                    if (clip == null || clip.length <= 0) failures.Add(figure.name + "/" + motion);
                    motions++;
                }
            }
        } catch (Exception error) {
            failures.Add(error.Message);
        } finally {
            Destroy(preview);
        }
        string detail = $"{variants} audio variants, 26 capitals, {CityCharacters.All.Length} figures and {motions} motions. " +
            string.Join(", ", failures);
        report.steps.Add(new TestStep("TestPresentationAssets", failures.Count == 0, detail));
    }
}
#endif
