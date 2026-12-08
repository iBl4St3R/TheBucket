// probe_unlock.cs: czy obiekty z ItemProvider.GetItems (aktualna strona sklepu) to te same PartProperty co w GameInventory.PartPropertyList, i jaka maja Availability / ShopName. Tylko odczyt.
var sw = UnityEngine.Object.FindObjectOfType<Il2CppCMS.UI.Windows.ShopWindow>(true);
var pg = sw.partsPage;
var ppl = Il2CppCMS.Core.GameInventory.Instance.PartPropertyList;
Print($"page active={pg.gameObject.activeInHierarchy} shop={pg.ShopType} filter={(pg.ShopFilter != null ? pg.ShopFilter.GetType().Name : "null")} provider={(pg.ItemProvider != null ? pg.ItemProvider.GetType().Name : "null")} ppl={ppl.Count}");
int total = 0, same = 0, diff = 0, missing = 0, onlyUsed = 0, notBody = 0;
var shopNames = new System.Collections.Generic.Dictionary<string, int>();
for (byte c = 0; c < 16; c++)
{
    var items = pg.ShopFilter != null ? pg.ItemProvider.GetItems("", pg.ShopType, c, pg.ShopFilter) : pg.ItemProvider.GetItems("", pg.ShopType, c);
    if (items == null) continue;
    foreach (var si in items)
    {
        var p = si?.TryCast<Il2Cpp.PartProperty>();
        if (p == null) { Print("  non-PartProperty item: " + (si != null ? si.GetType().Name : "null")); continue; }
        total++;
        string sn = p.ShopName ?? "null";
        shopNames[sn] = shopNames.TryGetValue(sn, out var n) ? n + 1 : 1;
        if (sn != "BodyShop") notBody++;
        if (p.Availability == Il2Cpp.PartAvailability.OnlyUsed) onlyUsed++;
        Il2Cpp.PartProperty d;
        if (!ppl.TryGetValue(p.ID, out d)) { missing++; if (missing <= 3) Print($"  missing in ppl: {p.ID}"); continue; }
        if (d.Pointer == p.Pointer) same++;
        else { diff++; if (diff <= 5) Print($"  diff obj {p.ID}: item={p.Availability} ppl={d.Availability} shopName={sn}"); }
    }
}
Print($"items={total} sameObj={same} diffObj={diff} missing={missing} onlyUsed={onlyUsed} notBodyShopName={notBody}");
foreach (var kv in shopNames) Print($"  ShopName '{kv.Key}': {kv.Value}");
