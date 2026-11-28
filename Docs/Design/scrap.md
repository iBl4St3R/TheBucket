# Scrap Salvage (E1)

> 2026-11-28. Kod: `ScrapPanel.cs`. Wiedza o API: `Docs/Research/Scrap.md`.

## Przepływ

1. Gracz patrzy na `Scrap_Table_1` (stoi w garażu demo, można kupić drugą w sklepie narzędzi) i naciska E. `TheBucketPlugin.OnUpdate` rozpoznaje ścieżkę obiektu z `Scrap_Table` (jak wiadro i puszkę) i otwiera `ScrapPanel`.
2. Panel czyta ekwipunek gracza: `Inventory.ItemsManager.TryGetAllItems(NormalItemsOnly)`, tylko `Item` (bez grup, silników, narzędzi, tablic). Jedna karta = jedna sztuka.
3. Karta jak w GarageOS: miniatura z gry, nazwa, pasek i procent stanu (`ConditionToShow`), czerwone tło dla złomu (`IsJunk`), w dolnej linii nagroda.
4. Klik zaznacza / odznacza kartę. Filtry All / Junk / Good, "Select junk", "Unselect", strony po 18 kart.
5. "SCRAP": gdy w zaznaczeniu są dobre części, pierwszy klik tylko uzbraja przycisk ("CONFIRM" przez 5 s), drugi wykonuje. Sam złom idzie od razu.

## Nagroda (2026-11-28, druga wersja: scrapu było za mało)

- Złom: **zawsze** `ceil(GetScrapFromItem(item, false) × 2 × Recycler 1.5)`, minimum 1. Junk Whisperer: 25% szans na podwójnie.
- Dobra część: `ceil(GetScrapFromItem(item, true) × 2 × Master Mechanic 1.5)`, minimum 1.
- Scrap dopisywany raz, sumą: `SharedGameDataManager.AddScraps(total)`, log `[TheBucket] Scrap:`.
- XP: 2 za sztukę + 1 za każdy scrap (było 2, scrapu jest teraz 2x więcej).

## Zasady

- Przedmiot usuwany przez `Inventory.Delete(IBaseItem)` dopiero przy wykonaniu; przed usunięciem sprawdzenie, że sztuka nadal jest w ekwipunku (`TryFindItem(uid, stackUID)`).
- Panel balansuje `CursorManager` (Request po `Build`, jak `GlideUi.CreatePanel`).
- Bez emoji w panelu i popupach.
- ? Do sprawdzenia w grze: czy `Inventory.Delete` usuwa sztukę i stos, czy gra pokazuje scrap (pasek `StatsContainer`), czy raycast trafia w maszynę.
