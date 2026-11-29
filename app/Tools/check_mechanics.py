"""Compare treasury changes observed in the Mac player's self-test with the mechanics sheet."""
import argparse
import json
from pathlib import Path


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("report", type=Path, help="JSON report written by the player with --self-test")
    args = parser.parse_args()
    sheet = Path(__file__).resolve().parents[1] / "mechanics.json"
    costs = {"Road cost", "Fountain cost", "Common housing cost"}
    expected = {
        (row["group"], row["name"]): row
        for row in json.loads(sheet.read_text())["values"]
        if row["name"] in costs and row["group"].endswith(" buildings")
    }
    report = json.loads(args.report.read_text())
    observed = {(m["group"], m["name"]): m for m in report["measurements"]}
    failures = []
    for key, row in expected.items():
        result = observed.get(key)
        if not result or result["observed"] != row["value"] or result["unit"] != row["unit"]:
            failures.append(f"{key}: expected {row['value']} {row['unit']}, observed {result}")
    if failures or len(expected) != 15:
        raise SystemExit("\n".join(failures) or "Expected three construction charges at each of five difficulties.")
    print(f"All {len(expected)} observed treasury charges match {sheet.name}.")


if __name__ == "__main__":
    main()
