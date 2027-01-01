using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    static readonly (string name, string lesson, string[] sites)[] Districts = {
        ("Old Harbor", "Follow the catch from a wharf to the granary. Staff Poseidon’s sanctuary to increase the catch and pray for seafood. Vendors carry food past homes. Sell surplus fish through the trade ledger.",
            new[]{"fish","granary","market","house","trade","god1"}),
        ("Central Agora", "Harbor Avenue links the civic hall to the palace. Watch teachers walk from the college to the podium. A home on their route receives philosophy. Use the ledger to balance taxes and wages.",
            new[]{"hall","market","well","college","podium","house","tax"}),
        ("Palace Quarter", "Gardens and fountains make the villas desirable. Armor equips elite troops and horses let them ride. Muster troops at the palace. Select a company and click the ground to move it. Return to the palace to send troops home.",
            new[]{"palace","elite","garden","well","tower","ranch"}),
        ("Agricultural Quarter", "Meadow farms fill the granaries. Sheep supply fleece. Growers gather olives and grapes for the presses and winery. Follow the oil through a market to a home that needs it to develop.",
            new[]{"wheat","sheep","olive","grower","press","wine","market"}),
        ("Artisans’ Quarter", "Foundries near rock supply bronze to armorers and sculptors. Keep heavy industry away from homes. Check storehouse orders for accepted goods and follow builders as they prevent fires and collapse.",
            new[]{"bronze","armor","sculpture","store","maintenance","trade"}),
        ("Festival Quarter", "Actors walk from school to theater and athletes train on the way to the stadium. Homes along both routes can receive two kinds of culture, a requirement for becoming a townhouse. Inspect a home to check recent visits.",
            new[]{"drama","theatre","gym","stadium","house","garden"})
    };
    int guideDistrict;
    Site guideSelection;

    Site GuideExample(string key) {
        var sites = sim.data.sites;
        var district = Districts[guideDistrict];
        var landmark = sites.FirstOrDefault(s => s.key == district.sites[0]);
        // Prefer a working replacement anywhere over a nearer, idle original.
        return sites.Where(s => s.key == key)
            .OrderBy(s => sim.GuideNeed(s) != null)
            .ThenByDescending(s => s.workers == CitySimulation.JobsNeeded(s))
            .ThenByDescending(s => key == "house" && (district.sites[0] == "drama" ?
                s.athletics > 0 && s.theater > 0 : district.sites[0] == "hall" && s.philosophy > 0))
            .ThenBy(s => landmark == null ? 0 : (s.Center - landmark.Center).sqrMagnitude)
            .FirstOrDefault();
    }

    string GuideStatus(Site site) {
        string need = sim.GuideNeed(site);
        if (need != null) return need;
        if (site.key == "house" || site.key == "elite") {
            string rank = sim.housing[site.key == "house" ? site.level : 6 + site.level].label;
            string visits = string.Join(", ",new[]{
                site.philosophy > 0 ? "philosophy" : null,
                site.athletics > 0 ? "athletics" : null,
                site.theater > 0 ? "theater" : null
            }.Where(v => v != null));
            return $"{rank} · {site.people} residents" + (visits.Length > 0 ? " · "+visits : "");
        }
        if (CitySimulation.IsStorage(site)) return $"{site.stored.Sum()} loads in storage";
        if (site.key == "god1") return sim.data.prayerMonths[1] > 0 ? $"Fishing blessing · pray in {sim.data.prayerMonths[1]} mo" : "Fishing blessing · prayer available";
        int jobs = CitySimulation.JobsNeeded(site);
        return jobs == 0 ? "Connected by road" : $"{site.workers} of {jobs} " + (jobs == 1 ? "worker" : "workers") +
            (site.key == "market" ? " · all vendors open" : "");
    }

    void LocateExample(string key) {
        var site = GuideExample(key);
        if (site == null) return;
        companyMask = 0;
        view.center = site.Center;
        Inspect(new Vector2Int(site.x,site.z));
        guideSelection = site;
    }

    void KallipolisGuide(float x, float y, float width) {
        const float nav = 201;
        T(new Rect(x,y,nav,29),"DISTRICTS",12,Muted,false,true);
        for (int i = 0; i < Districts.Length; i++) {
            if (B(new Rect(x,y+38+45*i,nav-18,37),Districts[i].name,false,i == guideDistrict))
                guideDistrict = i;
        }
        if (B(new Rect(x,y+328,nav-18,32),"City ledger")) page = "ledger";
        T(new Rect(x,y+386,nav-18,62),"Time pauses here. Locate a site to inspect it in your city.",14,Muted,false,false,TextAnchor.UpperLeft,true);
        x += nav;
        width -= nav;
        var district = Districts[guideDistrict];
        T(new Rect(x,y,width,32),district.name,24,Ink,true);
        T(new Rect(x,y+40,width,92),district.lesson,16,Ink,false,false,TextAnchor.UpperLeft,true);
        y += 140;
        foreach (string key in district.sites) {
            var site = GuideExample(key);
            string name = key == "god1" ? "Poseidon’s sanctuary" : sim.rules[key].label.ToLowerInvariant();
            Line(x,y,width,Rule);
            GUI.enabled = site != null;
            if (B(new Rect(x,y+6,211,32),"Locate "+name)) LocateExample(key);
            GUI.enabled = true;
            T(new Rect(x+225,y,width-225,44),GuideStatus(site),14,site == null ? Muted : Ink,false,false,TextAnchor.MiddleLeft,true);
            y += 45;
        }
    }
}
