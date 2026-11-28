// probe_shop2.cs: co sprzedaje dany sklep (ShopItemsProvider.GetItems) i ktore pozycje listy zakupow da sie w nim kupic. Tylko odczyt.
var gm = Il2Cpp.GameManager.Instance;
var sw = UnityEngine.Object.FindObjectOfType<Il2CppCMS.UI.Windows.ShopWindow>(true);
var prov = sw.shopItemsProvider;
var listIds = new System.Collections.Generic.List<string>();
foreach (var it in gm.ShopListManager.listItems) listIds.Add(it.ItemID);
foreach (var st in new[] { Il2CppCMS.UI.Logic.ShopType.Engine, Il2CppCMS.UI.Logic.ShopType.Main, Il2CppCMS.UI.Logic.ShopType.Wheels, Il2CppCMS.UI.Logic.ShopType.Gearbox, Il2CppCMS.UI.Logic.ShopType.Body })
{
    try
    {
        var items = prov.GetItems("", st, 0);
        var ids = new System.Collections.Generic.HashSet<string>();
        string firstType = "-";
        foreach (var si in items)
        {
            if (firstType == "-") firstType = si.GetType().Name;
            var pp = si.TryCast<Il2Cpp.PartProperty>();
            if (pp != null) ids.Add(pp.ID);
        }
        var hits = listIds.Where(ids.Contains).ToList();
        Print($"{st}: {items.Count} items (type {firstType}, PartProperty ids {ids.Count}); list items sold here: {hits.Count} [{string.Join(", ", hits)}]");
    }
    catch (Exception ex) { Print($"{st}: ex {ex.Message}"); }
}
foreach (var id in listIds) { try { Print($"  GetShopTypeForItem({id}) = {gm.ShopListManager.GetShopTypeForItem(id)}"); } catch (Exception ex) { Print("  ex " + ex.Message); } }
