> **ZROBIONE 2026-12-08** (prośba od ImportAnyCar): jeden przebieg po `PartPropertyList` zamiast 16 x `GetItems`, także `BodyTuningShop`; potwierdzone w grze. Opis: `Docs/Design/architecture.md`, `Docs/Research/Shop.md`.

# TheBucket: Parts Unlocker zawiesza grę na ~7 s przy każdym wejściu w Body Shop

Dla agenta repo `C:\Users\usmat\source\repos\TheBucket`. Treść przygotował agent ImportAnyCar (2026-12-08); pomiar w grze, CMS2027 Demo, TheBucket 2.1.0, ImportAnyCar 0.23.35 (401 aut z CMS2021).

## Objaw (użytkownik)

Każde wejście w Body Shop dowolnego auta (też Bolt Nevada z dema, też drugie wejście w to samo auto) = gra stoi 7-8 s, potem pokazują się części. Sklepy Wheels, Interior, License plates bez problemu.

## Pomiar

Haki Harmony ze stoperem (skrypty ImportAnyCar `Scripts/probe_bodyshop_time.cs`, `Scripts/probe_getitems_callers.cs`):

- Jedno wejście w Body Shop auta = **18 wywołań `ShopItemsProvider.GetItems`**, każde ~430-450 ms, klatka 7,8 s.
- **16 z nich woła TheBucket**: `PartsUnlocker.Tick` → `TryUnlockCurrentPage` → `IShopItemsProvider.GetItems("", shop, category, filter)` w pętli `category = 0..15`, wszystko w jednej klatce.
- 2 woła gra (`PartsPage.UpdateItems`, w tym jedno wywołane przez `_page.UpdateItems()` z TheBucket po odblokowaniu).
- Wejścia: 08:17:57 (Unlocked 47), 08:18:08 (bez odblokowania, i tak 7,55 s, bo pętla 16 x `GetItems` idzie zawsze), 08:18:21 Nevada (Unlocked 13, 7,86 s).

Dlaczego `GetItems` jest tak drogie: przegląda cały `GameInventory.PartPropertyList` (teraz **26 834 wpisy, w tym 23 028 części Body Shop**: demo ma ~160, reszta to karoseria aut z ImportAnyCar). Koszt rośnie z katalogiem, więc u graczy z większą liczbą aut z importu będzie jeszcze gorzej, a przy samym demie problem jest mały (dlatego nie było go widać).

Dla porównania: **jeden przebieg po całym `PartPropertyList`** z odczytem `ShopName` i `Availability` = **17,7 ms** (`Scripts/probe_onlyused_pass.cs`; w Body Shop 15 330 części `OnlyUsed`, poza Body Shop 669).

## Naprawa (propozycja)

W `PartsUnlocker.TryUnlockCurrentPage` zamiast 16 x `provider.GetItems(...)` jeden przebieg po katalogu:

```csharp
private void TryUnlockCurrentPage()
{
    try
    {
        var shop = _page.ShopType;
        if (shop != Il2CppCMS.UI.Logic.ShopType.Body) return; // Parts Unlocker dotyczy Body Shop (CLAUDE.md, readme)
        var ppl = Il2CppCMS.Core.GameInventory.Instance?.PartPropertyList;
        if (ppl == null) return;
        int changed = 0;
        // jeden przebieg (~18 ms przy 27 tys. wpisów) zamiast 16 x GetItems (~450 ms każde): odblokowuje od razu wszystkie auta Body Shop
        foreach (var kv in ppl)
        {
            var pp = kv.Value;
            if (pp != null && pp.ShopName == "BodyShop" && pp.Availability == Il2Cpp.PartAvailability.OnlyUsed)
            {
                pp.Availability = Il2Cpp.PartAvailability.Always; // tylko w pamięci, nigdy odwrotnie (zasada 5)
                changed++;
            }
        }
        if (changed > 0)
        {
            try { _page.UpdateItems(); } catch (Exception ex) { Log.Warning($"[PartsUnlocker] UpdateItems err: {ex.Message}"); }
            try { _page.shopList?.UpdateItems(shop); } catch { }
            Log.Msg($"[PartsUnlocker] Unlocked {changed} part(s) in {shop} shop, page refreshed.");
        }
    }
    catch (Exception ex) { Log.Warning($"[PartsUnlocker] Unlock err: {ex.Message}"); }
}
```

Uwagi:

- Pierwsze wejście odblokowuje wszystkie części Body Shop naraz (jeden log z dużą liczbą, np. ~15 tys. z ImportAnyCar), kolejne wejścia znajdą 0 i nie przerysowują strony (`UpdateItems` = jedno wywołanie gry ~450 ms, dziś jest przy każdym wejściu z nowymi częściami).
- Nazwy `ShopName`, `Availability`, `PartAvailability.OnlyUsed`, `GameInventory.Instance.PartPropertyList` sprawdzone w grze skryptem (wyżej). Wartość `"BodyShop"` w `ShopName` mają wszystkie części karoserii (też auta dema, np. `car_boltnevada-hood`).
- **Decyzja dla użytkownika:** dziś kod przyjmuje każdy sklep z filtrem (np. silnik w Engine Shop). Jeśli Parts Unlocker ma działać też poza Body Shop, warunek `shop != Body` zastąpić mapowaniem sklepu albo odblokować `OnlyUsed` w całym katalogu (669 części poza Body Shop). Pętla po `GetItems` jest droga w każdym sklepie, bo `GetItems` zawsze przegląda cały katalog.
- Katalog może zostać przebudowany przez grę (wpisy wracają do `OnlyUsed`), więc przebieg przy każdym otwarciu strony / zmianie filtra zostaje (tani). Detekcja otwarcia w `Tick` bez zmian.

## Sprawdzenie po naprawie

1. Body Shop: Bolt Nevada i auto z importu, kilka wejść: części od razu (zostaje ~0,5-0,9 s gry na `GetItems` przy dużym katalogu: to po stronie ImportAnyCar, BACKLOG 48).
2. Części "Available only as a used part" do kupienia jako nowe (jak dziś), log `[PartsUnlocker] Unlocked N part(s)` tylko przy pierwszym wejściu po wczytaniu sceny.
3. Opcjonalnie pomiar: ImportAnyCar `Scripts/probe_bodyshop_time.cs` (uruchomić, wejść w Body Shop, uruchomić drugi raz = raport), oczekiwane `GetItems` 1-2 wywołania na wejście, brak klatek > 1 s.
