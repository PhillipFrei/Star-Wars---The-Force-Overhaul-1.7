# AP02 – Spieltest für RimWorld 1.7.5041

EXPERIMENTELLE Testversion, noch kein Release. Keine neuen Fähigkeiten in AP02.
Die Package-ID Mlie.StarWarsTheForce bleibt identisch. Original-Workshop-Mod deaktivieren, niemals beide laden. Harmony, JecsTools und optional den Lichtschwert-Mod weiterhin laden. Testspielstand/Kopie verwenden. Modordner nach Mods entpacken.

## Diagnose
Entwicklermodus einschalten (nur dann werden CAST/FAILED-Diagnosezeilen in Player.log ausgegeben).
Im Macht-Tab mit Entwickler-Buttons Stufen und Fähigkeitspunkte für die Test-Pawns erhöhen. Verwende helle, dunkle und neutrale Pawns gemäß Ausrichtung. Für jede Fähigkeit: Energie vorher notieren, Ziel auswählen, Effekt prüfen, Abklingzeit beobachten, sofort erneut anwenden versuchen. Bei Lichtblitzen und Machtsturm darf nur eine CAST-Zeile pro Anwendung auftreten.
Log-Filter: [Force Overhaul AP02]. CAST enthält DefName, Pawn-ID, tatsächliche/erwartete Cooldown-Ticks, Energie vorher/nachher und Kosten. FAILED enthält Cooldown und Refund-Entscheidung.
Erwartung: 60 Ticks pro Spielsekunde, Energie einmal abgezogen (mit Machteffizienz), keine weitere Wirkung bei aktivem Cooldown. Kein Verbrauch bei Abbruch vor erstem Effekt. Nach erstem Effekt bleibt Cooldown auch bei Unterbrechung/Widerstand bestehen. Save/Load während Cooldown; dieser muss fortlaufen. Teste NPCs zusätzlich.

| Fähigkeit | Lehrling / Adept / Meister, Sekunden | Ziel / Effekt |
|---|---|---|
| Machtzug | 5 / 5 / 5 | Gegenstand, Ausrüstung, Pawn nur Meister |
| Machtstoß | 5 / 5 / 5 | Pawn, Rückstoß und höhere Stufen |
| Machtgeschwindigkeit | 10 / 15 / 30 | Selbst, Geschwindigkeit |
| Selbstheilung | 120 / 60 / 30 | Selbst, verletzter Anwender |
| Fremdheilung | 120 / 90 / 60 | Verletzter Pawn |
| Machtverteidigung | 85 / 55 / 35 | Selbst, Schild |
| Gedankentrick | 70 / 50 / 30 | Gegner, Verwirrung bzw. Widerstand |
| Machtgeist | 120 / 120 / 120 | Freie Bodenzelle, Beschwörung |
| Machtwut | 60 / 20 / 10 | Gegner, Raserei bzw. Widerstand |
| Machtwürgegriff | 10 / 8 / 4.5 | Gegner, Schaden/Betäubung |
| Machtentzug | 80 / 50 / 20 | Gegner, Pool-/Gesundheitsentzug |
| Machtblitze | 15 / 10 / 6.5 | Gegner, 1/2/3 Bursts |
| Machtsturm | 60 / 50 / 30 | Mehrere Gegner in Zielbereich |

Alle 39 Stufen sind einzeln zu prüfen. Die automatisierten Tests prüfen Daten und die gemeinsam genutzte Settlement-Klasse, nicht das vollständige Spiel. Bei Startfehlern, nicht ausgelösten Effekten, doppelten CAST-Zeilen oder fehlerhaften Abklingzeiten bitte Player.log senden. Keine Änderungen an produktiven Spielständen empfohlen.
