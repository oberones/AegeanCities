#if AEGEAN_BUILD_CHECK
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    string screenshot, testPath;
    string CheckEvidenceDirectory => Path.Combine(Path.GetDirectoryName(Path.GetFullPath(testPath)),
        "standalone",CampaignCatalogue.Current.Stage);

    partial void StartVerification() {
        string[] args = Environment.GetCommandLineArgs();
        string Option(string key) {
            int i = Array.IndexOf(args, key);
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        }
        replayAction=Option("--campaign-replay");
        screenshot = Option("--screenshot");
        testPath = Option("--self-test");
        if (automated) savePath = Path.Combine(Path.GetTempPath(), "AegeanCheck-" + Guid.NewGuid().ToString("N"), "standalone", "city.json");
        if (replayAction!=null){savePath=Option("--campaign-slot");StartCoroutine(ReplaySave());}
        if (screenshot != null) StartCoroutine(Capture());
        if (testPath != null) StartCoroutine(RunChecks());
    }
    static void Write(string path,byte[] bytes){path=Path.GetFullPath(path);Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllBytes(path,bytes);}
    IEnumerator Capture(){for(int i=0;i<120;i++)yield return null;yield return new WaitForEndOfFrame();var tex=ScreenCapture.CaptureScreenshotAsTexture();Write(screenshot,tex.EncodeToPNG());Destroy(tex);QuitGame();}
    [Serializable] public class TestStep { public string step,detail;public bool passed;public TestStep(string s,bool b,string d){step=s;passed=b;detail=d;} }
    [Serializable] public class Measurement { public string group,name,unit,scope; public int observed; }
    [Serializable] public class Report {
        public int version=2;
        public string buildId, platform, ruleset="aegean-coast-1", sheetSha256;
        public List<TestStep> steps=new List<TestStep>();
        public List<Measurement> measurements=new List<Measurement>();
        public MechanicsComparison mechanicsComparison = new MechanicsComparison();
        public void Measure(string group, string name, int observed, string unit, string scope="shared") {
            measurements.Add(new Measurement { group=group, name=name, observed=observed, unit=unit, scope=scope });
        }
    }

    IEnumerator RunChecks() {
        var report = new Report {buildId=Application.buildGUID, platform=Application.platform==RuntimePlatform.WindowsPlayer?"windows":"macos"};
        var pending = new Stack<IEnumerator>();
        pending.Push(Test(report));
        while (pending.Count > 0) {
            var current = pending.Peek();
            object yielded = null;
            try {
                if (!current.MoveNext()) { pending.Pop(); continue; }
                yielded = current.Current;
            } catch (Exception error) {
                report.steps.Add(new TestStep("Unhandled verification failure",false,error.ToString()));
                break;
            }
            if (yielded is IEnumerator nested) pending.Push(nested);
            else yield return yielded;
        }
        Write(testPath,System.Text.Encoding.UTF8.GetBytes(JsonUtility.ToJson(report,true)));
        QuitGame(report.steps.Count>0 && report.steps.All(step=>step.passed) ? 0 : 1);
    }

    IEnumerator Test(Report report) {
        using (var sha = System.Security.Cryptography.SHA256.Create())
            report.sheetSha256 = BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(Path.Combine(Application.streamingAssetsPath,"mechanics.json")))).Replace("-","").ToLowerInvariant();
        yield return null;
        TestEpisodeOpening(report);
        yield return TestFoundingInterface(report);
        TestPresentationAssets(report);
        TestStandaloneBalance(report);
        yield return TestFeast(report);
        TestStandaloneSaveProtection(report);
        var catalogue = CampaignCatalogue.Current;
        if (catalogue.starts.Any(s => s.mode == "tutorial")) yield return TestTutorial(report);
        if (catalogue.starts.Any(s => s.id == "kallipolis")) TestKallipolisGrowth(report);
        if (catalogue.starts.Any(s => s.id == "open-play")) TestOpenPlayFood(report);
        foreach (var relief in new[]{"grain","tools"}) foreach (var cart in new[]{"seed","millstones"})
        {
            yield return BeginSweepCity("Normal");
            PlayInheritance(report,relief,cart,relief=="grain" && cart=="seed");
        }
        foreach (var level in RulesFile.Difficulties.Where(d=>d!="Normal")) {
            yield return BeginSweepCity(level);
            PlayInheritance(report,"grain","seed",false,level);
        }
        TestCoastalEconomy(report);
        TestTideAndRescue(report);
        yield return TestEpisodeGeography(report);
        TestEncounters(report);
        TestHistoricalNotes(report);
        yield return TestProcessResume(report);
        yield return TestCompetingContinue(report);
        TestTransitionProtection(report);
        yield return TestStandaloneViews(report);
        yield return TestWorkshopModels(report);
        yield return TestSimulationRateAcrossRenderTargets(report);
        CompareMechanics(report);
    }
}
#endif
