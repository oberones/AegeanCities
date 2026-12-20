#if AEGEAN_BUILD_CHECK
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    static void ExpectCampaign(bool condition, string failure) {
        if (!condition) throw new System.InvalidOperationException(failure);
    }
    void CampaignCheck(Report report, string name, System.Func<string> run) {
        try { report.steps.Add(new TestStep(name,true,run())); }
        catch (System.Exception e) { Debug.LogWarning(name+" failed: "+e.Message); report.steps.Add(new TestStep(name,false,e.ToString())); }
    }
    void RunCityMonth() {
        for (int i=0;i<240;i++) sim.Walk(1f/30);
        sim.TickMonth();
    }
}
#endif
