// probe_shop3.cs: przedmioty na aktualnej stronie sklepu (PartsPage: ItemProvider + ShopType + ShopFilter) i ktore pozycje listy zakupow sa wsrod nich. Tylko odczyt.
var gm = Il2Cpp.GameManager.Instance;
var sw = UnityEngine.Object.FindObjectOfType<Il2CppCMS.UI.Windows.ShopWindow>(true);
var pp = sw.partsPage;
Print($"window shopType={sw.currentShopType} page.ShopType={pp.ShopType} mode={pp.mode} filter={(pp.ShopFilter != null ? pp.ShopFilter.GetType().Name : "null")} provider={(pp.ItemProvider != null ? pp.ItemProvider.GetType().Name : "null")} category={pp.currentCategoryIndex} search='{pp.currentSearchText}' usedParts={pp.isInUsedPartsShop}");
try
{
    var items = pp.ShopFilter != null ? pp.ItemProvider.GetItems("", pp.ShopType, 0, pp.ShopFilter) : pp.ItemProvider.GetItems("", pp.ShopType, 0);
    var ids = new System.Collections.Generic.HashSet<string>();
    foreach (var si in items) { var p = si.TryCast<Il2Cpp.PartProperty>(); if (p != null) ids.Add(p.ID); }
    Print("page items=" + items.Count + " ids=" + ids.Count + " sample: " + string.Join(", ", ids.Take(8)));
    foreach (var it in gm.ShopListManager.listItems) Print($"  {it.ItemID} x{it.Amount} listShop={it.ShopType} soldOnPage={ids.Contains(it.ItemID)}");
}
catch (Exception ex) { Print("GetItems ex " + ex); }
