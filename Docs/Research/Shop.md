# Sklep gry, lista zakupów i koszyk (E3, masowe kupowanie)

> Stan 2026-11-28. Źródło: zrzut `cms2027assembly`, skrypty `Scripts/probe_shop.cs`, `probe_shop2.cs`, `probe_shop3.cs` (otwarty sklep silników). Wiedza o liście zakupów z BlastCoreOS (`04 ShopingListModule/BlastCoreShopListGameBridge.cs`). Legenda: ✔ potwierdzone, ? do sprawdzenia.

## Otwarty sklep

- ✔ `FindObjectOfType<Il2CppCMS.UI.Windows.ShopWindow>(true)`: `currentShopType` (np. `Engine`), `currentShopMode` (`Normal`), `currentPage` (`PartsPage`), `partsPage`, `shopItemsProvider`. Okno aktywne: `WindowManager.Instance.IsWindowActive(WindowID.Shop)`.
- ✔ `ShopType`: Main, Body, Wheels, Interior, LicensePlates, Gearbox, DecorationsTools, UsedParts, Addons, Junkyard, ShopList, Barn, Engine.
- ✔ `PartsPage`: `ItemProvider`, `ShopType`, `ShopFilter` (np. filtr wybranego silnika), `currentSearchText`, `currentCategoryIndex`, `buyLogic`, `cartItemsHandler`, `shopCart`, `isInUsedPartsShop`.

## Co sprzedaje sklep

- ✔ `ShopItemsProvider.GetItems("", shopType, 0[, filter])` → `List<IShopItem>`, element = `Il2Cpp.PartProperty` (`TryCast`), ID w `PartProperty.ID`. Bez filtra: Main 382, Body 159, Wheels 11, **Engine 0 i Gearbox 0** (sklep silników pokazuje części wybranego silnika: trzeba filtra strony).
- ✔ **Strona sklepu:** `partsPage.ItemProvider.GetItems("", partsPage.ShopType, 0, partsPage.ShopFilter)`: sklep silników z silnikiem i4 = 42 części, z listy pasują `i4_kolektor_dolotowy`, `r4_gearbox_short`, `i4_glowica`.
- ✔ `IShopListItem.ShopType` z listy (i `ShopListManager.GetShopTypeForItem`) to sklep, z którego dodano pozycję (części silnika mają `Main`), **nie** jedyny sklep, który je sprzedaje. Dopasowanie po przedmiotach strony, nie po `ShopType`.

## Lista zakupów i koszyk

- ✔ `Il2Cpp.GameManager.Instance.ShopListManager.listItems`: `IShopListItem` (`ItemID`, `Amount`, `InCart`, `ShopType`); typy `ShopListItem`, `ShopListTire`, `ShopListRim`, `ShopListLicensePlate`.
- ✔ `GameManager.Instance.ShopCartManager`: `cartItems` (`IShopCartItem`: `ItemID`, `Amount`, `Price`, `SavedMoney`, `ShopType`), `AddToCart(IShopCartItem)`, `CanAddMoreItems(itemID, shopType)`, `GetItemsAmountForShop(shopType)`, `TryGetItem(id, shopType, out item)`, `RemoveAllItems(shopType)`. Koszyk osobny na sklep.
- ✘ **`BuyLogic.SetForShopListItem` + `AddToShopCart` nie nadaje się** (`try_cart_add.cs`): do koszyka trafił **inny przedmiot** (ostatnio oglądany `amortyzatorPrzod_1`) z ceną pozycji listy, a `currentPrice` zostaje nieaktualna przy kolejnej pozycji (półoś 245 dostała 420).
- `Il2CppCMS.UI.Logic.Shop.Controllers.BuyFromShopListShopExternalController`: gra ma własny tryb kupowania z listy (`ShopWindow.OpenPartsPageForShopList`). ? czy jest dostępny w demie.
- ✔ **Działa (`try_cart_add2.cs`, `try_cart_price.cs`, 2026-11-28):** `new ShopCartItem { ItemID, Amount, ShopType = strona, Price, SavedMoney }`, `.Cast<IShopCartItem>()`, `ShopCartManager.AddToCart`, potem `partsPage.shopCart.UpdateItems(shopType)`: koszyk w UI się odświeża i **lista zakupów sama przelicza `InCart`** (Drive_Shaft_4: `inCart` 0 → 2). `ShopCartItemsHandler.OnItemAdded` zwraca False (niepotrzebne).
- ✔ **`ShopCartItem.Price` = cena za sztukę**: `GetPrices(Main, Standard).TotalPrice` = 490 dla 2 × 245. Cena = `PartProperty.Price` z katalogu; rabat: `GameManager.Instance.ShopDiscountManager.ItemHasDiscount(shopType, id)` i `GetDiscount(shopType)` (w teście 0, ? jednostka: ułamek czy procent).
- Kod: `ShopBulk.cs` (E3). Opony, felgi i tablice (`ShopListTire/Rim/LicensePlate`) pomijane: wymagają `ShopCartTire/Rim/LicensePlate` z rozmiarami (? do zbadania).
- ✔ **`IShopListItem.InCart` jest niewiarygodny** (2026-11-28, log G33 + `probe_shop.cs`): po dodaniu przez `AddToCart` + `UpdateItems` zostaje 0 dla większości pozycji, a stary wpis z `BuyLogic` zostawił 1 (zapisany w save gracza), choć w koszyku były 2. `ShopBulk` liczy brakującą ilość z `cartItems` **wszystkich sklepów** (koszyk jest osobny na sklep: te same części dodane w sklepie silników i w Main dublowały się) i ustawia `InCart` (setter jest) na to, co naprawdę jest w koszykach.
- ✔ **Odświeżenie kart strony sklepu:** `PartsPage.UpdateItems()` przerysowuje siatkę z aktualnymi danymi (2026-11-28: po zmianie `PartProperty.Availability` karty Body Shop przestały pokazywać "unavailable" od razu). `PartsUnlocker` patchuje przy otwarciu strony i przy zmianie `ShopType` / `ShopFilter` (inne auto), potem woła `UpdateItems()`.

## Body Shop a ShopName części (2026-12-08, `Scripts/probe_unlock.cs`)

- `ItemProvider.GetItems` zwraca te same obiekty `PartProperty` co `GameInventory.Instance.PartPropertyList` (zmiana w słowniku = zmiana na karcie).
- Strona Body Shop pokazuje części z `ShopName` **`"BodyShop"` i `"BodyTuningShop"`**. W katalogu `OnlyUsed` mają tylko `BodyTuningShop` (673 z 673; z ImportAnyCar), `BodyShop` 0 z 23 028.
- Inne wartości `ShopName`: `MainShop`, `EngineShop`, `InteriorShop`, `RimsShop`, `TireShop`, `ElectronicsShop` (żadna część `OnlyUsed`).
- `GetItems` przegląda cały katalog: ok. 450 ms na wywołanie przy 27 tys. wpisów, a przebieg po słowniku zajmuje ok. 18 ms. Parts Unlocker używa przebiegu.
