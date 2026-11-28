Przywrócić część funkcji NPC Garage Managera, którego w 2027 nie ma, żeby inne mody były grywalne: scrapowanie przedmiotów na maszynie Scrap_Table_1 przez nasze menu (złom = szansa na scrap, dobry przedmiot = więcej scrapu). Później stół do naprawiania i moduł masowego kupowania przez listę zakupów. (Słowa użytkownika z rozmowy 2026-11-28, spisane przez agenta.)

## Etapy

1. **E1 Scrap (działa 2026-11-28; poprawki: podpowiedź w pasku, Select all, XP):** E na `Scrap_Table_1` otwiera panel "Scrap Salvage" z kartami przedmiotów z **ekwipunku gracza** (tylko zwykłe części `Item`, bez grup, narzędzi i tablic). Zaznaczanie kart, filtr All/Junk/Good, "Scrap selected". Projekt: `Docs/Design/scrap.md`. Wiedza: `Docs/Research/Scrap.md`.
2. **E2 Stół do naprawy (zakodowany 2026-11-28, test G15–G24):** `Repair_Table_1`, Quick repair i minigra Tune-up, perki za poziomy gry. Projekt: `Docs/Design/repair.md`.
3. **E3 Masowe kupowanie z listy zakupów gry (zakodowane 2026-11-28, test G32–G34):** w otwartym sklepie gry klawisz 1 (podpowiedź w pasku frameworka) dodaje do koszyka wszystkie pozycje listy zakupów, które ten sklep (aktualna strona z filtrem) sprzedaje. Wiedza: `Docs/Research/Shop.md`.

## Decyzje użytkownika (2026-11-28)

- Okno gry `ScrapWindow` w demie się nie pokazuje (`Show` zwraca True, okno nieaktywne, użytkownik nic nie widzi): robimy własne okno.
- Dostęp: E na `Scrap_Table_1`.
- Ekonomia: wzór gry `GetScrapFromItem` + szansa dla złomu; dobry przedmiot zawsze wartość z premią.
- Scrapowanie tylko z ekwipunku gracza. Wzór UI: karty GarageOS z BlastCoreOS (`08 Parts/`).
- E1 poprawki: węższe przyciski + "Select all", podpowiedź "E Use machine" w pasku skrótów frameworka, scrapowanie daje XP gry.
- E2: tylko `Repair_Table_1` (bez Body_Repair_Tool), naprawia wszystko poza złomem (stan < 20%), natychmiast, tylko z ekwipunku. Porażka = część staje się złomem; perk łagodzi (Safety Net: 10 razy dziennie zostaje 25%). Koszt w scrapie rośnie z uszkodzeniem. 1 perk za poziom gry, dwie gałęzie (koszt, szansa). Minigra: wolna ręka agenta, użytkownik oceni.

## Wynik

E1 działa (G6, G8 ✔). E2 zakodowany, czeka na test G15–G24.
