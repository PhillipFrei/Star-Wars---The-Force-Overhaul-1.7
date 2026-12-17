using System.Globalization;
using System.Xml.Linq;
using ProjectJedi;

if (args.Length != 1) throw new Exception("Pass upstream Defs folder.");
var defsRoot = args[0];
var all = Directory.GetFiles(defsRoot, "*.xml", SearchOption.AllDirectories)
    .SelectMany(f => XDocument.Load(f).Root!.Elements()).ToArray();
var abilities = all.Where(e => e.Name.LocalName == "ProjectJedi.ForceAbilityDef").ToArray();
var tiers = new[] { "Apprentice", "Adept", "Master" };
var families = new (string Name, string Mode, double[] Seconds, float[] Costs, int[] Burst)[] {
    ("ForcePull", "TargetThing", [5,5,5], [.35f,.28f,.20f], [1,1,1]),
    ("ForcePush", "TargetThing", [5,5,5], [.35f,.25f,.15f], [1,1,1]),
    ("ForceSpeed", "TargetSelf", [10,15,30], [.35f,.25f,.15f], [1,1,1]),
    ("ForceHealingSelf", "TargetSelf", [120,60,30], [.35f,.27f,.20f], [1,1,1]),
    ("ForceHealingOther", "TargetThing", [120,90,60], [.38f,.28f,.20f], [1,1,1]),
    ("ForceDefense", "TargetSelf", [85,55,35], [.35f,.25f,.15f], [1,1,1]),
    ("MindTrick", "TargetThing", [70,50,30], [.25f,.20f,.15f], [1,1,1]),
    ("ForceGhost", "TargetLocation", [120,120,120], [.35f,.25f,.15f], [1,1,1]),
    ("ForceRage", "TargetThing", [60,20,10], [.22f,.18f,.05f], [1,1,1]),
    ("ForceChoke", "TargetThing", [10,8,4.5], [.20f,.18f,.15f], [1,1,1]),
    ("ForceDrain", "TargetThing", [80,50,20], [.30f,.28f,.25f], [1,1,1]),
    ("ForceLightning", "TargetThing", [15,10,6.5], [.16f,.13f,.10f], [1,2,3]),
    ("ForceStorm", "TargetAoE", [60,50,30], [.26f,.22f,.18f], [1,1,1])
};
int cases = 0;
void Check(bool ok, string id, string scenario) {
    if (!ok) throw new Exception($"{id}: {scenario}");
    cases++;
}
Check(abilities.Length == 39, "all", "exact 39 definitions");
foreach (var family in families)
for (int i = 0; i < 3; i++) {
    var id = $"PJ_{family.Name}_{tiers[i]}";
    var a = abilities.Single(x => (string?)x.Element("defName") == id);
    var v = a.Element("MainVerb")!;
    var seconds = double.Parse(v.Element("SecondsToRecharge")!.Value, CultureInfo.InvariantCulture);
    var cost = float.Parse(a.Element("forcePoolCost")!.Value, CultureInfo.InvariantCulture);
    var ticks = (int)(seconds * 60);
    var mode = (string?)v.Element("AbilityTargetCategory") ?? "TargetThing";
    var burst = (int?)v.Element("burstShotCount") ?? 1;
    var projectile = (string?)v.Element("defaultProjectile");
    Check(seconds == family.Seconds[i] && ticks > 0, id, "configured cooldown");
    Check(Math.Abs(cost - family.Costs[i]) < 0.00001f, id, "configured energy");
    Check(mode == family.Mode && burst == family.Burst[i], id, "target and burst");
    Check(family.Name == "ForceRage" ? projectile == null && v.Element("mentalStatesToApply") != null :
        projectile != null && all.Any(x => (string?)x.Element("defName") == projectile), id, "delivery path");
    var s = new ForceCastSettlement();
    s.Begin();
    Check(s.MayRefund(-1, true), id, "cancel before delivery");
    Check(!s.MayRefund(-1, false), id, "no unrequested refund");
    Check(s.TryCommit(-1), id, "first delivery");
    for (int n=0; n<Math.Max(3, burst); n++)
        Check(!s.TryCommit(ticks), id, "no repeat burst/AoE debit");
    Check(!s.TryCommit(0), id, "same cast even after cooldown");
    Check(!s.MayRefund(ticks, true), id, "late failure retains cooldown");
    var restored = new ForceCastSettlement();
    Check(!restored.TryCommit(ticks-1), id, "save/load resumed burst");
    Check(!restored.MayRefund(ticks-1,true), id, "save/load preserves cooldown");
    s.Begin();
    Check(!s.TryCommit(ticks), id, "blocked while cooling down");
    Check(s.TryCommit(0), id, "next cast after cooldown");
    for (int efficiency=0; efficiency<=4; efficiency++)
        Check(Math.Abs(ForceCastSettlement.EnergyCost(cost,efficiency)-cost*(1f-.15f*efficiency))<0.00001f, id, "efficiency");
    Check(ForceCastSettlement.EnergyCost(cost,100)==0, id, "no negative energy cost");
    Console.WriteLine($"PASS {id}: {mode}; {seconds}s / {ticks} ticks; energy={cost}; burst={burst}");
}
Console.WriteLine($"PASS {abilities.Length} definitions; {cases} assertions. Shared settlement model only; game execution still requires runtime tests.");
