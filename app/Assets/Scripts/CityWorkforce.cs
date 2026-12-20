using System;
using System.Linq;
using UnityEngine;

public partial class CitySimulation {
    public enum Sector { Husbandry, Industry, Distribution, Safety, Administration, Culture, Mythology, Military }
    public static readonly string[] SectorNames = {
        "Husbandry", "Industry", "Storage and distribution", "Hygiene and safety",
        "Administration", "Culture", "Mythology", "Military"
    };
    public static readonly string[] PriorityNames = { "None", "Very low", "Low", "Moderate", "High", "Very high" };
    public static readonly string[] WageNames = { "Very low", "Low", "Standard", "High", "Very high" };
    public readonly int[] sectorJobs = new int[SectorNames.Length], sectorWorkers = new int[SectorNames.Length];
    public int Workforce => Population * (balance.workerPercent + 4 * data.wageAdjustment) / 100;
    public int MonthlyPayroll => Employed * (5 + data.wageAdjustment) / 35;

    static Sector SectorOf(string key) {
        switch (key) {
            case "wheat": case "onion": case "carrot": case "fish": case "urchin":
            case "sheep": case "grower": case "dairy": case "hunt": case "ranch": return Sector.Husbandry;
            case "granary": case "store": case "market": case "trade": return Sector.Distribution;
            case "well": case "healer": case "maintenance": case "guard": return Sector.Safety;
            case "tax": return Sector.Administration;
            case "college": case "podium": case "drama": case "theatre": case "stadium": case "gym": return Sector.Culture;
            case "tower": case "wharf": return Sector.Military;
            default: return IsSanctuary(key) ? Sector.Mythology : Sector.Industry;
        }
    }

    public static int JobsNeeded(Site site) {
        return site.key == "wharf" && site.crewOffDuty ? 0 : site.rule.jobs + VendorJobs(site);
    }

    bool AssignStoryWorkers(int count) {
        if (Workforce - Active.assignedWorkers < count) return false;
        Active.assignedWorkers+=count;
        Staff();
        return true;
    }
    void ReleaseStoryWorkers(int count) { Active.assignedWorkers-=count; Staff(); }

    public void SetWages(int adjustment) {
        data.wageAdjustment = Mathf.Clamp(adjustment, -2, 2);
        Staff();
    }

    public void SetLaborPriority(Sector sector, int priority) {
        data.laborPriorities[(int)sector] = Mathf.Clamp(priority, 0, PriorityNames.Length - 1);
        Staff();
    }

    public void SetWharfCrew(Site wharf, bool onDuty) {
        if (wharf.key != "wharf") return;
        wharf.crewOffDuty = !onDuty;
        Staff();
    }

    void Staff() {
        Array.Clear(sectorJobs, 0, sectorJobs.Length);
        Array.Clear(sectorWorkers, 0, sectorWorkers.Length);
        Population = Jobs = Employed = 0;
        foreach (var site in data.sites) {
            site.workers = 0;
            Population += site.people;
            int jobs = JobsNeeded(site);
            if (jobs == 0) continue;
            Jobs += jobs;
            sectorJobs[(int)SectorOf(site.key)] += jobs;
        }

        var priorities = data.sites.Where(s => s.net >= 0 && JobsNeeded(s) > 0)
            .GroupBy(s => data.laborPriorities[(int)SectorOf(s.key)])
            .OrderByDescending(group => group.Key);
        foreach (var group in priorities) {
            int demand = group.Sum(JobsNeeded);
            int workers = Math.Min(demand, Math.Max(0,Workforce - Employed - (data.run?.active?.assignedWorkers ?? 0)));
            if (workers == 0) break;
            // Use cumulative rounding so equally ranked workplaces share the entire allotment.
            int requested = 0, assigned = 0;
            foreach (var site in group) {
                requested += JobsNeeded(site);
                int cumulative = (int)((long)requested * workers / demand);
                site.workers = cumulative - assigned;
                assigned = cumulative;
                sectorWorkers[(int)SectorOf(site.key)] += site.workers;
            }
            Employed += workers;
        }
    }
}
