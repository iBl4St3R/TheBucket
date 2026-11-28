# Backlog

> Otwarte zadania, znaleziska i ryzyka. Zrobione przenoś do `Docs/History/backlog-done.md` (z datą). Źródło początkowe: przegląd kodu i kompilacja względem 2027 (2026-11-20).

## Port na CMS 2027

- Decyzja o sensie moda w 2027 (myjnia/lakiernia w demie): `Docs/Research/Port2027.md` pkt 4.
- `MelonGame`, `CarLoaderOnCar`, `AddMoneyRpc`: Port2027 pkt 1–2.
- Potwierdzić nazwy dekoracji (`Bucket_1_With_Water`, `Spray_Paint`) i API koloru/brudu `CarLoader` w grze (Port2027 pkt 3).
- Nowe auta demo 2027 (Bolt Nevada, Lacroix Modique R): palety kolorów i Parts Unlocker dla nich.
- README i opis Nexusa: 2027, Framework 0.3.1+, uwaga "demo only".

## Znaleziska z kodu

1. **(Zrobione 2026-11-28, 2.0.0)** **Emoji w popupach i etykietach** (🪣 🎨 ❌): czcionka gry 2027 ich nie rysuje (w GlideRail były □). Zamienić na tekst.
2. **`PAINT_COST` jako `float` rzutowany na `int`**, a gra trzyma pieniądze jako `long`. Przejść na `long` przy porcie.
3. **`FindNearestCar` woła `FindObjectsOfType` przy każdym E**: akceptowalne (rzadkie), nie ruszać bez potrzeby.
4. **`CursorManager`:** panele frameworka rodzą się widoczne bez `Request()`; wzór bilansowania w `GlideRail/GlideUi.cs`.

## Rejestr ryzyk

1. Podgląd koloru zostawiony na aucie po wyjątku (np. przy wyjściu ze sceny w trakcie podglądu) = auto w kolorze, za który gracz nie zapłacił.
2. Parts Unlocker zmienia dane sklepu gry w pamięci: ewentualny konflikt z innymi modami sklepu.
3. Koniec wsparcia dema po wydaniu pełnej gry.

- **(Zrobione 2026-11-28)** Błąd przeciągania naprawiony w frameworku 0.4.1, obejście `Ui.ResetDrag` usunięte. Przy wydaniu: wymagany framework 0.4.1+ (`Release.md`).
