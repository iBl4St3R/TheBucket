# Publikacja (Nexus i GitHub)

> Strona Nexusa: Car Mechanic Simulator 2027 → TheBucket (ukryta 2026-10-21, powód: "not supported"; 1 zgłoszony bug; ponownie aktywna od wydania 2.0.0, 2026-11-29). Licencja MIT.

## Historia wydań

**2.1.0** (2026-12-02, CMS 2027 Demo, framework 0.4.1+)
- Limit naprawy w Repair Table (Options), pełna naprawa karoserii (wgniecenia), odblokowane First Glance i Visual Inspection, komenda `addscrap`.

**2.0.0** (Nexus, 2026-11-29, CMS 2027 Demo, framework 0.4.1+; pełny changelog: `CHANGELOG.md`, opis: `Docs/opisNexus.md`, zdjęcia: `Docs/zdjeciaDoOpisu/`)
- Port na 2027, Scrap Salvage, Repair Table (Quick repair, Tune-up, 17 perków), masowe kupowanie z listy (klawisz 1), podpowiedzi w pasku frameworka, Parts Unlocker odświeża stronę, teksty bez emoji, płatność za lakier bezpieczna.

**1.1.0** (Nexus, 2026-07-13, CMS 2026 Demo)
- Added automatic Body Shop parts unlocker: parts marked "Available only as a used part" are unlocked for purchase as new whenever you open the Body Shop for a car.

**1.0.0** (Nexus, 2026-04-24): mycie wiadrem, lakier puszką z palety fabrycznej, podgląd na żywo.

Uwaga z opisu 1.0.0 ("final release", "demo only") usunięta w opisie 2.0.0.

## Checklista wydania

1. Wersja w `MelonInfo` = README = Nexus.
2. `MelonGame` ma obie nazwy 2027.
3. `bash Scripts/_build_check.sh` bez błędów, build Release; w paczce tylko `TheBucket.dll`.
4. Goale wydania zamknięte albo świadomie odłożone.
5. Brak tymczasowych flag (lista niżej).
6. README i opis: 2027, Framework **0.4.1+** (poprawka przeciągania okien, G27), bez myślników w zdaniach, bez emoji w tekstach w grze, changelog.
7. "Set to visible" na Nexusie po wrzuceniu pliku 2027 (i odpowiedź na otwarty bug).

## Sprawdzić przed wydaniem (tymczasowe rzeczy w kodzie)

(pusto)
