import pathlib, shutil, sys, xml.etree.ElementTree as ET, zipfile

src, dll, out = map(pathlib.Path, sys.argv[1:])
src, dll, out = src.resolve(), dll.resolve(), out.resolve()
assert dll.is_file() and dll.stat().st_size > 10000
root = out / "Star-Wars---The-Force-Overhaul-1.7"
assert not root.exists()
root.mkdir(parents=True)
for name in ("Languages", "AssetBundles"):
    shutil.copytree(src / name, root / name)
(root / "About").mkdir()
for name in ("Preview.png", "ModIcon.png"):
    if (src / "About" / name).is_file():
        shutil.copyfile(src / "About" / name, root / "About" / name)
meta = ET.parse(src / "About" / "About.xml")
m = meta.getroot()
m.find("name").text = "Star Wars - The Force Overhaul 1.7 (AP02 Test)"
sv = m.find("supportedVersions")
sv.clear()
ET.SubElement(sv, "li").text = "1.7"
m.find("url").text = "https://github.com/PhillipFrei/Star-Wars---The-Force-Overhaul-1.7"
if m.find("modVersion") is not None:
    m.remove(m.find("modVersion"))
ET.SubElement(m, "modVersion").text = "1.7.0-ap02"
assert m.findtext("packageId") == "Mlie.StarWarsTheForce"
meta.write(root / "About" / "About.xml", encoding="utf-8", xml_declaration=True)
for name in ("Defs", "Patches"):
    shutil.copytree(src / "1.6" / name, root / "1.7" / name)
(root / "1.7" / "Assemblies").mkdir()
shutil.copyfile(dll, root / "1.7" / "Assemblies" / "ProjectJedi.dll")
shutil.copyfile(src / "LICENSE.md", root / "LICENSE.md")
shutil.copyfile(pathlib.Path(__file__).resolve().parents[1] / "docs" / "AP02-SPIELTEST.md", root / "SPIELTEST.md")
for xml in root.rglob("*.xml"):
    ET.parse(xml)
assert len(list((root / "1.7" / "Assemblies").glob("*.dll"))) == 1
archive = out / "Star-Wars-The-Force-Overhaul-1.7-AP02-Test.zip"
with zipfile.ZipFile(archive, "w", zipfile.ZIP_DEFLATED) as z:
    for f in sorted(root.rglob("*")):
        if f.is_file(): z.write(f, f.relative_to(out))
with zipfile.ZipFile(archive) as z:
    assert z.testzip() is None
    assert len(z.namelist()) > 100
    print(f"Verified package: {archive.name}, {len(z.namelist())} files, {archive.stat().st_size} bytes")
