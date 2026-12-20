#if AEGEAN_BUILD_CHECK
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    System.Collections.IEnumerator TestWorkshopModels(Report report) {
        StartCity(CampaignCatalogue.Current.Start("tutorial").NewCity("Normal"),true);
        foreach (var site in sim.data.sites.ToArray()) sim.ClearLand(new Vector2Int(site.x,site.z),new Vector2Int(site.x,site.z),out _,out _);
        page = tool = "";
        paused = true;
        var failures = new List<string>();
        // Stage a street in front of the starting town with the winery and stone tower for comparison.
        for (int x = 13; x <= 38; x++) sim.Add("road",x,17);
        foreach (var (key, asset, x, z) in new[] {
            ("ranch", "HorseRanch", 14,18), ("press", "OilPress", 18,18),
            ("sculpture", "BronzeSculptor", 27,18), ("armor", "Armory", 30,18), ("guard", "Watchpost", 33,18),
            ("wharf", "NavalWharf", 9,15), ("healer", "Infirmary", 12,24),
            ("college", "College", 23,14), ("podium", "Podium", 27,15), ("gym", "Gymnasium", 30,14)
        }) {
            var rule = sim.rules[key];
            if (!CitySimulation.FitsGround(sim.land,key,x,z,rule.w,rule.h,(i,j) => sim.At(i,j) != null,out var why)) {
                failures.Add($"{asset} placement: {why}");
                continue;
            }
            var site = sim.Add(key,x,z);
            var source = Resources.Load<GameObject>("Buildings/" + asset).GetComponentInChildren<MeshFilter>().sharedMesh;
            var geometry = new CityMesh();
            geometry.Building(key,site.W,site.H);
            var placed = geometry.Finish(key);
            var bounds = placed.bounds;
            // Verify the imported mesh appears above the common plinth with its painted faces.
            var vertices = placed.vertices;
            var offset = vertices.Length - source.vertexCount;
            if (offset < 0 || !source.vertices.Select((v,i) => vertices[offset+i] == v + Vector3.up * .09f).All(ok => ok) ||
                source.colors32.Length != source.vertexCount || !placed.colors32.Skip(offset).SequenceEqual(source.colors32) ||
                Mathf.Max(Mathf.Abs(bounds.min.x),Mathf.Abs(bounds.max.x)) > site.W * .5f ||
                Mathf.Max(Mathf.Abs(bounds.min.z),Mathf.Abs(bounds.max.z)) > site.H * .5f) {
                failures.Add(asset);
            }
            Destroy(placed);
        }
        sim.Add("wine",21,18);
        sim.Add("tower",36,18);
        sim.Add("fish",9,19);
        if (CitySimulation.FitsGround(sim.land,"wharf",8,23,3,3,(i,j) => sim.At(i,j) != null,out var reason))
            sim.Add("wharf",8,23,true);
        else failures.Add("Rotated Naval Wharf placement: " + reason);
        sim.Add("tax",13,27);
        sim.Add("stadium",34,13);
        view.SyncSites();
        float normalZoom = view.zoom;
        System.Collections.IEnumerator CaptureBuildings(string name, int centerX, int centerZ, float zoom) {
            view.center = new Vector2(centerX,centerZ);
            view.zoom = zoom;
            view.CameraMove(rail*scale);
            yield return null;
            yield return new WaitForEndOfFrame();
            var frame = ScreenCapture.CaptureScreenshotAsTexture();
            Write(System.IO.Path.Combine(CheckEvidenceDirectory,"workshops",name + ".png"),frame.EncodeToPNG());
            Destroy(frame);
        }
        foreach (var (name, centerX, centerZ, zoom) in new[] {
            ("town", 32,18, normalZoom), ("detail", 32,18, 5f),
            ("ranch-press-town", 18,18, normalZoom), ("ranch-press-detail", 18,18, 5f),
            ("wharf-infirmary-town", 11,22, normalZoom), ("shipyards", 10,19, 5f), ("healers-porch", 12,25, 5f)
        }) {
            yield return CaptureBuildings(name,centerX,centerZ,zoom);
        }
        category = sim.rules["college"].group;
        palettePage = 0;
        yield return CaptureBuildings("civic-town",29,15,normalZoom);
        yield return CaptureBuildings("civic-courts",28,15,5f);
        yield return CaptureBuildings("gymnasium-stadium",33,15,5f);
        foreach (string key in new[] { "ranch", "press", "wharf", "healer", "college", "gym", "podium" }) {
            var icon = view.Icon(key);
            var image = new Texture2D(icon.width,icon.height,TextureFormat.RGBA32,false);
            var previous = RenderTexture.active;
            try {
                RenderTexture.active = icon;
                image.ReadPixels(new Rect(0,0,icon.width,icon.height),0,0);
                image.Apply();
                if (!image.GetPixels32().Any(p => p.a > 0)) failures.Add(key + " icon is empty");
                Write(System.IO.Path.Combine(CheckEvidenceDirectory,"workshops",key + "-icon.png"),image.EncodeToPNG());
            } finally {
                RenderTexture.active = previous;
                Destroy(image);
            }
        }
        report.steps.Add(new TestStep("Workshop models and footprints",failures.Count == 0,
            failures.Count == 0 ? "The painted building meshes fit their plots. Captured the shoreline, both wharf rotations, treatment porch and construction icons." : string.Join(", ",failures)));
    }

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
                else if (skin.bones.Any(bone => bone.name == "ThighL")) {
                    int spine = Array.FindIndex(skin.bones, bone => bone.name == "Spine");
                    var weights = skin.sharedMesh.boneWeights;
                    foreach (string side in new[] {"L", "R"}) {
                        int thigh = Array.FindIndex(skin.bones, bone => bone.name == "Thigh" + side);
                        int knee = Array.FindIndex(skin.bones, bone => bone.name == "Knee" + side);
                        bool followsHem = weights.Any(w => w.weight1 > 0 &&
                            ((w.boneIndex0 == spine && (w.boneIndex1 == thigh || w.boneIndex1 == knee)) ||
                             (w.boneIndex1 == spine && (w.boneIndex0 == thigh || w.boneIndex0 == knee))));
                        if (!followsHem) failures.Add(figure.name + " leg binding at hem " + side);
                        if (figure.id == "moving-household") {
                            bool bendsAtKnee = weights.Any(w => w.weight2 > 0 &&
                                (w.boneIndex0 == thigh || w.boneIndex1 == thigh || w.boneIndex2 == thigh) &&
                                (w.boneIndex0 == knee || w.boneIndex1 == knee || w.boneIndex2 == knee));
                            if (!bendsAtKnee || skin.quality != SkinQuality.Bone4)
                                failures.Add(figure.name + " knee binding in cart crouch " + side);
                        }
                    }
                }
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
