"""Compare the standalone player's observed mechanics with the project sheet."""
import argparse
import json
from collections import defaultdict
from pathlib import Path


def compare(report, sheet):
    rows = defaultdict(list)
    for row in sheet["values"]:
        rows[row["group"], row["name"]].append(row)

    # Older player reports only measured these three actions on each difficulty.
    difficulties = ("VeryEasy", "Easy", "Normal", "Hard", "Impossible")
    required = {(d + " buildings", name) for d in difficulties
                for name in ("Road cost", "Fountain cost", "Common housing cost")}
    if "mechanicsComparison" in report:
        for group, name in rows:
            if group.endswith(" buildings") and name.endswith((" cost", " jobs", " fire", " damage")):
                if name not in ("Clear land fire", "Clear land damage"):
                    required.add((group, name))
        required.update((d + " market", "Vendor installation") for d in difficulties)
        required.update({
            ("markets", "Vendor staffing"), ("workforce", "Crew release"),
            ("production", "Wheat harvest"), ("production", "Onion harvest"),
            ("production", "Carrot harvest"), ("production", "Storage capacity per good"),
            ("housing", "Base monthly immigration"), ("economy", "Starter port treasury"),
            ("time", "Starting year in starter port"), ("Zeus and Europa", "Starting treasury"),
            ("Zeus and Europa", "Starting year"), ("Zeus and Europa", "Founding of Thebes goal 1"),
        })

    required.update(key for key in rows if key[0] == "Mycenaean campaign observations")
    seen = set()
    failures = []
    for sample in report["measurements"]:
        key = sample["group"], sample["name"]
        if key in seen:
            failures.append(f"{key}: duplicate observation")
        seen.add(key)
        if len(rows.get(key, [])) != 1:
            failures.append(f"{key}: expected exactly one matching sheet entry")
            continue
        row = rows[key][0]
        observed, expected = sample["observed"], row["value"]
        if type(observed) is not int or type(expected) is not int or observed != expected or sample["unit"] != row.get("unit", ""):
            failures.append(f"{key}: expected {expected} {row.get('unit', '')}, observed {observed} {sample['unit']}")
    failures.extend(f"{key}: missing observation" for key in sorted(required - seen))
    return failures


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("report", type=Path, help="JSON report written by the player with --self-test")
    args = parser.parse_args()
    sheet = json.loads((Path(__file__).resolve().parents[1] / "mechanics.json").read_text())
    report = json.loads(args.report.read_text())
    failures = compare(report, sheet)
    if failures:
        raise SystemExit("\n".join(failures))
    print(f"All {len(report['measurements'])} runtime measurements match the {len(sheet['values'])}-entry mechanics sheet.")


if __name__ == "__main__":
    main()
