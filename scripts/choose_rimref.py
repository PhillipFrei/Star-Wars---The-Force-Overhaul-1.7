import json
import re
import sys
import urllib.request

# Select the closest published reference version, never a later build.
target = (1, 7, 5041)
url = "https://api.nuget.org/v3-flatcontainer/krafs.rimworld.ref/index.json"
with urllib.request.urlopen(url, timeout=30) as response:
    versions = json.load(response)["versions"]
valid = []
for v in versions:
    m = re.fullmatch(r"(\d+)\.(\d+)\.(\d+)(?:\.(\d+))?(-unstable(?:\.\d+)?)?", v)
    if m:
        core = tuple(map(int, m.groups()[:3]))
        if core[:2] == target[:2] and core <= target:
            valid.append((core, not bool(m.group(5)), int(m.group(4) or "0"), v))
if not valid:
    sys.exit("No published RimWorld 1.7 reference matching or preceding 1.7.5041.")
print(max(valid)[-1])
