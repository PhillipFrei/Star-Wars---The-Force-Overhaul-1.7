from pathlib import Path
import shutil
import sys
import xml.etree.ElementTree as ET

root = Path(__file__).resolve().parents[1]
upstream = Path(sys.argv[1]).resolve()
overlay = root / "overlay"
assert (upstream / "Source/ProjectJedi/ProjectJedi.csproj").is_file()
for source in sorted(overlay.rglob("*")):
    if source.is_file():
        dest = upstream / source.relative_to(overlay)
        dest.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(source, dest)
xml_files = list((upstream / "1.6/Defs").rglob("*.xml"))
for xml in xml_files:
    ET.parse(xml)
defs = []
for xml in (upstream / "1.6/Defs/AbilityDefs").glob("PJ_ForcePowers_*.xml"):
    defs.extend(ET.parse(xml).getroot().findall("ProjectJedi.ForceAbilityDef"))
names = [item.findtext("defName") for item in defs]
assert len(names) == len(set(names)) == 39, names
for item in defs:
    assert float(item.findtext("MainVerb/SecondsToRecharge")) > 0
    assert float(item.findtext("forcePoolCost")) >= 0
direct = [item.findtext("defName") for item in defs
          if item.find("MainVerb/defaultProjectile") is None]
assert set(direct) == {f"PJ_ForceRage_{tier}" for tier in ("Apprentice", "Adept", "Master")}
assert (upstream / "Source/ProjectJedi/HarmonyPatches/ForceCastLifecycle.cs").is_file()
print(f"Static validation passed: {len(xml_files)} Def XML files; {len(names)} ability definitions; {len(direct)} direct-cast definitions.")
print("No C# compilation or in-game testing performed by this script.")
