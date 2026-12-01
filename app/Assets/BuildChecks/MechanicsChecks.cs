#if AEGEAN_BUILD_CHECK
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Xml;
using System.Xml.Linq;
using UnityEngine;

public partial class AegeanGame {
    [Serializable]
    public class MechanicsComparison {
        public int sheetValues, matched;
        public List<string> differences = new List<string>();
    }

    static void PlaceForCheck(CitySimulation city, string key, int x, int z) {
        if (!city.Place(key, x, z, false, out string reason))
            throw new InvalidOperationException($"Could not place {key} at ({x}, {z}): {reason}");
    }

    static void TestBuildings(Report report) {
        foreach (string difficulty in new[] { "VeryEasy", "Easy", "Normal", "Hard", "Impossible" }) {
            try {
                var city = new CitySimulation(new CitySave { difficulty=difficulty, coins=1000000 }, false);
                // One vacant level plot with meadow and a shore supports every footprint.
                const int x = 30, z = 30;
                Array.Clear(city.land.height, 0, city.land.height.Length);
                for (int i = 0; i < city.land.cells.Length; i++) city.land.cells[i] = Land.Meadow;
                city.land.cells[city.land.Index(x-1, z)] = Land.Water;
                int plot = city.land.Index(x, z);
                string group = difficulty + " buildings";
                foreach (var building in city.rules.Values) {
                    string key = building.key;
                    city.land.cells[plot] = key == "bridge" ? Land.Water : key == "clear" ? Land.Wood : Land.Meadow;
                    if (key == "block" || key == "avenue") PlaceForCheck(city, "road", x, z);
                    int coins = city.data.coins, jobs = city.Jobs;
                    PlaceForCheck(city, key, x, z);
                    report.Measure(group, building.label + " cost", coins-city.data.coins, "drachmas");
                    report.Measure(group, building.label + " jobs", city.Jobs-jobs, "people");
                    if (key == "clear") continue;

                    var site = city.At(x, z);
                    if (key == "house") {
                        PlaceForCheck(city,"road",x,z-1);
                        FinishIncoming(city);
                        if (site.awaitingHousehold) throw new InvalidOperationException("Household did not build its hut.");
                    }
                    int risk = site.risk, wear = site.wear;
                    city.TickMonth();
                    report.Measure(group, building.label + " fire", site.risk-risk, "risk increment");
                    report.Measure(group, building.label + " damage", site.wear-wear, "risk increment");
                    if (key == "market") {
                        coins = city.data.coins;
                        jobs = city.Jobs;
                        if (!city.InstallVendor(site, 1)) throw new InvalidOperationException("Vendor installation failed.");
                        report.Measure(difficulty + " market", "Vendor installation", coins-city.data.coins, "drachmas");
                        if (difficulty == "Normal") report.Measure("markets", "Vendor staffing", city.Jobs-jobs, "people");
                    }
                    PlaceForCheck(city, "clear", x, z);
                    if (key=="house") PlaceForCheck(city,"clear",x,z-1);
                }
            } catch (Exception error) {
                report.steps.Add(new TestStep("construction " + difficulty, false, error.Message));
            }
        }
    }

    static void TestHarvestYear(Report report) {
        var city = new CitySimulation(new CitySave { month=11 }, false);
        for (int x=30; x<=53; x++) city.Add("road", x, 35);
        for (int x=30; x<50; x+=2) {
            var home = city.Add("house", x, 36);
            home.level = 6;
            home.people = 48;
        }
        var granary = city.Add("granary", 30, 32);
        city.Add("wheat", 34, 32);
        city.Add("onion", 38, 32);
        city.Add("carrot", 42, 32);
        city.Refresh();
        int[] goods = { 0, 14, 15 };
        string[] names = { "Wheat harvest", "Onion harvest", "Carrot harvest" };
        var months = goods.Select(good => new List<string>()).ToArray();
        int[] totals = new int[goods.Length];
        for (int month=0; month<12; month++) {
            var before = goods.Select(good => granary.stored[good]).ToArray();
            city.TickMonth();
            for (int i=0; i<goods.Length; i++) {
                int delivered = granary.stored[goods[i]] - before[i];
                if (delivered == 0) continue;
                totals[i] += delivered;
                months[i].Add(Months[city.data.month]);
            }
        }
        for (int i=0; i<goods.Length; i++)
            report.Measure("production", names[i], totals[i], "loads in " + string.Join(", ", months[i]));
        // Fill an empty shelf past capacity and count the loads actually stored.
        city.Deliver(12, 1000, granary.net);
        report.Measure("production", "Storage capacity per good", granary.stored[12], "loads/connected storage building");
    }

    const string CampaignMechanics="Mycenaean campaign observations";

    static bool RequiredBuildingRow(string group, string name) {
        if (!group.EndsWith(" buildings", StringComparison.Ordinal)) return false;
        if (name.EndsWith(" cost", StringComparison.Ordinal) || name.EndsWith(" jobs", StringComparison.Ordinal)) return true;
        // Clearing land is an action. There is no surviving site on which to observe wear or fire.
        return (name.EndsWith(" fire", StringComparison.Ordinal) || name.EndsWith(" damage", StringComparison.Ordinal))
            && name != "Clear land fire" && name != "Clear land damage";
    }

    static void CompareMechanics(Report report) {
        var result = report.mechanicsComparison;
        try {
            string path = Application.isEditor ? Path.Combine(Application.dataPath, "..", "mechanics.json")
                : Path.Combine(Application.streamingAssetsPath, "mechanics.json");
            using (var file = File.OpenRead(path))
            using (var reader = JsonReaderWriterFactory.CreateJsonReader(file, XmlDictionaryReaderQuotas.Max)) {
                var sheet = XElement.Load(reader);
                if ((int?)sheet.Element("version") != 1) throw new InvalidDataException("Unsupported mechanics sheet version.");
                var rows = sheet.Element("values").Elements("item").ToArray();
                result.sheetValues = rows.Length;
                var expected = rows.ToLookup(row => ((string)row.Element("group"), (string)row.Element("name")));
                var seen = new HashSet<(string, string)>();
                foreach (var sample in report.measurements) {
                    var key = (sample.group, sample.name);
                    if (!seen.Add(key) || expected[key].Count() != 1) {
                        result.differences.Add($"{key}: missing or duplicate measurement key in sheet or report");
                        continue;
                    }
                    var row = expected[key].Single();
                    var value = row.Element("value");
                    string unit = (string)row.Element("unit") ?? "";
                    if ((string)value?.Attribute("type") == "number" && int.TryParse(value.Value, out int number)
                        && number == sample.observed && unit == sample.unit) result.matched++;
                    else result.differences.Add($"{key}: expected {value?.Value} {unit}, observed {sample.observed} {sample.unit}");
                }
                foreach (var key in expected.Select(entry => entry.Key)) {
                    if ((key.Item1==CampaignMechanics || RequiredBuildingRow(key.Item1,key.Item2)) && !seen.Contains(key))
                        result.differences.Add($"{key}: missing runtime measurement");
                }
            }
        } catch (Exception error) {
            result.differences.Add("Could not compare the mechanics sheet: " + error.Message);
        }
        bool passed = result.matched > 0 && result.differences.Count == 0;
        string detail = $"{result.matched} of {report.measurements.Count} runtime measurements matched " +
            $"mechanics.json ({result.sheetValues} sheet entries).";
        if (!passed) detail += " " + result.differences.FirstOrDefault();
        report.steps.Insert(0, new TestStep("measured mechanics", passed, detail));
    }
}
#endif
