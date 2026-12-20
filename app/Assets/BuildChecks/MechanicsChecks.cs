#if AEGEAN_BUILD_CHECK
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    [Serializable] public class MechanicsComparison {
        public int sheetValues, matched;
        public List<string> differences = new List<string>();
    }
    [Serializable] class BalanceTarget {
        public string group, scope, name, unit;
        public int value;
    }
    [Serializable] class BalanceSheet {
        public int version;
        public string ruleset;
        public BalanceTarget[] values;
    }

    static void MeasureCampaign(Report report,string level,int fare,int warning,int ration,int fire,int carriers,int interval) {
        report.Measure("voyage","Relief ship fare",fare,"drachmas",level);
        report.Measure("warning","Repaired beacon lead",warning,"steps",level);
        report.Measure("rescue","Cove food per fed crew",ration,"loads",level);
        report.Measure("evacuation","Fire cutoff",fire,"steps",level);
        report.Measure("carriers","Upper road labor",carriers,"workers",level);
        report.Measure("winter","Second ration opens",interval,"steps",level);
    }

    static void CompareMechanics(Report report) {
        var result = report.mechanicsComparison;
        try {
            string path = Path.Combine(Application.streamingAssetsPath,"mechanics.json");
            var sheet = JsonUtility.FromJson<BalanceSheet>(File.ReadAllText(path));
            if (sheet.version != 2 || sheet.ruleset != RulesFile.Identifier || sheet.ruleset != report.ruleset)
                throw new InvalidDataException("Standalone mechanics ruleset mismatch.");
            var expected = sheet.values.ToDictionary(v => (v.group,v.scope,v.name));
            result.sheetValues = expected.Count;
            var seen = new HashSet<(string,string,string)>();
            foreach (var sample in report.measurements) {
                var key = (sample.group,sample.scope,sample.name);
                if (!seen.Add(key)) result.differences.Add("Duplicate observation " + key);
                else if (!expected.TryGetValue(key,out var target)) result.differences.Add("Unknown observation " + key);
                else if (target.unit != sample.unit || target.value != sample.observed)
                    result.differences.Add($"{key}: expected {target.value} {target.unit}, observed {sample.observed} {sample.unit}");
                else result.matched++;
            }
            foreach (var key in expected.Keys.Where(key => !seen.Contains(key)))
                result.differences.Add("Missing observation " + key);
        } catch (Exception error) {
            result.differences.Add(error.Message);
        }
        bool passed = result.matched > 0 && result.differences.Count == 0;
        report.steps.Add(new TestStep("Standalone balance comparison",passed,passed
            ? $"{result.matched} observed city outcomes matched their targets." : string.Join(" / ",result.differences)));
    }
}
#endif
