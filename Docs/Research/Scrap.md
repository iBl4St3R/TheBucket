# Scrap i maszyna do odzysku w CMS 2027 Demo

> Stan 2026-11-28. Źródło: zrzut `cms2027assembly`, skrypty `Scripts/probe_scrap.cs`, `Scripts/probe_scraptable.cs` (Agent Bridge). Legenda: ✔ potwierdzone, ? do sprawdzenia.

## Scrap to statystyka, nie przedmiot

- ✔ Licznik gracza jak pieniądze: `Il2CppCMS.Shared.SharedGameDataManager.GetScraps()` (int), `AddScraps(int)`, `SetScraps(int)` (statyczne). W zapisie `CommonState.Scraps` (uint). Pasek UI odświeża się przez `StatsContainer.OnScrapsChanged`. Na zapisie testowym `Scraps=0`.
- ✔ Scrapowanie w grze (G8, 2026-11-28): `Inventory.Delete(IBaseItem)` usuwa sztukę z ekwipunku, `AddScraps` działa (12 złomu, 6 trafień, scrap 11 → 17).
- ✔ XP i poziom: `Il2CppCMS.Player.PlayerData` (statyczne): `AddPlayerExp(int, bool instant)`, `PlayerExp`, `PlayerLevel` (0 na zapisie testowym), `RealPlayerLevel` (1), `GetCapToNextLvl(l)` (150, 450, 825, 1350, 2025, 2700 dla l = 1..6). ? który poziom pokazuje gra.
- ✔ Stoły: `Tools/Repair_Table_1(Clone)/Logic` (`RepairTable.ForBodyParts = False`, (5.6, 0, -9.4)), `Body_Repair_Tool_1/2` (`ForBodyParts = True`). Profil: `ProfileManager.GetSelectedProfile()` = slot (1), `GetSelectedProfileName()`.
- ✔ `Il2Cpp.StatType.Scraps`, `Il2Cpp.ScrapType { Default, Bonus, BigBonus }` (premia z minigry).

## Wzory gry (do użycia zamiast własnych)

- ✔ `Il2CppCMS.Core.MiniGames.ScrapRepairMiniGameHelper.GetScrapFromItem(Item, bool withMiniGameBonus)` → ushort. Próbki: `mostTylnySztywny_1` stan 113/255 (44%), cena 199 → 1 (z premią 2); maska `IsJunk` stan 33/255 (13%), cena 45 → 1 (z premią 2).
- ✔ `ScrapRepairMiniGameHelper.GetCostToRepairItem(Item)` → ushort (koszt naprawy w scrapie): obie próbki 2.
- `CalculateScrapValueForQuality(baseValue, baseTuningValue, quality)`, `CalculateCostForQuality(...)`, `GlobalData.GetCostForScrapUpgrade(targetQuality, itemValue)`: ? wzór i jednostki.
- ✔ `Il2Cpp.DevSettings.EnableScrapPerCondition = True`.
- ? Za mało próbek: jak wartość rośnie z ceną i stanem (dobry, drogi przedmiot).

## Które przedmioty gra uznaje za "do scrapu" / "do naprawy"

- ✔ `Il2CppCMS.Player.Inventory.GetItemsForScrapProduction()`: na próbie oba przedmioty (44% i złom 13%). Wersja z progami: `InventoryHelper.GetItemsForScrapProduction(stacks, float min, float max)`. ? progi domyślne.
- ✔ `Inventory.GetItemsForRepairTable(bool bodyParts)`: `false` → 1 (most 44%), `true` → 0 (maska złom nie wchodzi). ? czy `IsJunk` wyklucza naprawę.
- ✔ Inwentarz gracza: `FindObjectOfType<Il2CppCMS.Player.Inventory>(true).ItemsManager`, `TryGetAllItems(StackSearchMode.All, out list)`, typ elementów `Il2CppCMS.Player.Containers.IBaseItem` (nie `Il2CppCMS.Items`), `TryCast<Il2CppCMS.Player.Containers.Item>()`. Usuwanie: `ItemContainerManager.Delete(IBaseItem)` (BlastCoreOS używa `SellItem`).

- ✔ **Stosy są mieszane** (2026-12-17, `Scripts/probe_inv_stacks.cs`): gra trzyma w jednym `ItemStack` sztuki złomowe i dobre tej samej części (np. `cewka_1`: 8%, 1%, 52%, 64%), bez naszej naprawy. `Inventory.TryFindItem(uid, stackUID)` zwraca tę sztukę, a `Inventory.Delete(sztuka)` usuwa tylko ją (stos 4 → 3); pusty stos znika.
- ✔ `Item.Condition = 255` (naprawa do 100%): `ConditionToShow = 1.0`, `IsJunk = False`, `IsPerfectCondition = True`; 254 = 0.996, nie perfect.

## Maszyna w garażu

- ✔ W garażu demo stoi `Tools/Scrap_Table_1(Clone)` (pozycja (2.5, 0, -9.4)), widoczna (15/24 rendererów), 3 aktywne collidery, komponent `Il2CppCMS.Garage.Tools.ScrapTable` na dziecku `Logic` (`PartsToolBase` → `GarageTool`). `upgradableTool.UnlockedUpgradesCount = 0`, `IsUnlocked(0) = True`, `IsAvailable(0) = False`; `scrapsContainer` i `config` ustawione.
- ✔ Sklep narzędzi (`ShopHelper.SearchDecorationsTools`, `ObjectType = Tool`): `Scrap_Table_1` 875, `Repair_Table_1` 1200, `Body_Repair_Tool_1` / `_2` 1600, `CoffeeMachine` 5000.
- Gra ma własne okno: `Il2CppCMS.UI.Windows.ScrapWindow` (`PartsToolsMiniGameWindowBase`, parametry `ScrapWindowParams.ScrapTable`), `ScrapTable.Use()`, `GameScriptHelper.ScrapTableCollectAction(GameObject)`. Naprawa: `Il2CppUI.Windows.MiniGames.RepairWindow`. ? czy w demie da się je otworzyć skryptem.
- ✔ (2026-11-30, `probe_part_dent.cs`) Części karoserii: `Item.ConditionToShow = min(Condition/255, 1 - Dent/255)`. Drzwi po naprawie: `Condition=255`, `Dent=155` → pokazuje 39%, `IsPerfectCondition=False`, `GetCondition()=1.0`. Pełna naprawa = `Condition=255` **i** `Dent=0`. Szyby, lampy i lusterka mają `Dent=0`.
