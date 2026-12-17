# Buildnachweis .NET 10 / RimWorld 1.7

- Ziel: RimWorld 1.7.5041 (lokal rev1065), .NET 10.
- GitHub Actions hat exakt Krafs.Rimworld.Ref 1.7.5041 ausgewählt.
- Referenzen: JecsTools über Steam Workshop 3524247750, SWSaber aus gepinntem Upstream-Commit; alle sechs SHA-256-Prüfungen im Workflow bestanden.
- Proprietäre Spiel-DLLs werden weder committed noch in Artefakten exportiert.
- Erster Versuch: CS0012 bei ForcePower.Icon (JecsTools 1.6 uiIcon referenziert UnityEngine.CoreModule). Umstellung auf ContentFinder<Texture2D>.Get(uiIconPath, false), Fallback BadTex. Zusätzlich korrigierte Indexgrenze in NextLevelAbilityDef.
- Zweiter Versuch: [GitHub Actions 50018125047](https://github.com/PhillipFrei/Star-Wars---The-Force-Overhaul-1.7/actions/runs/50018125047), Commit 28e1efd8b9ce865e64675a08ba1f0f2ec7f165a8. Build succeeded, 0 Fehler; eine Warnung zum ungenutzten Feld ForceData.initialized.
- Artefakt ProjectJedi-1.7-compile-only, ID 17098272906. Kein installierbares Modpaket.
- Status: Compile-Gate bestanden. AP02-Laufzeittests, JecsTools-Kompatibilität mit RimWorld 1.7 und weitere Features weiterhin offen.
- Lokale Installation unverändert.

Nächster Schritt: Die Cast-Lifecycle-Regressionsfälle prüfen (Spieler/NPC, drei direkte Machtwut-Fähigkeiten, Projektile, Burst, AoE, Unterbrechungen, Save/Load), anschließend die übrigen 39 Fähigkeitsstufen und die neuen neutralen Fähigkeiten.
