// probe_scraptable.cs: jak wyglada ScrapTable w scenie demo (hierarchia, widocznosc, collidery, stan), sklep dekoracji pod scrap/maszyny. Tylko odczyt.
var tables = UnityEngine.Object.FindObjectsOfType<Il2CppCMS.Garage.Tools.ScrapTable>(true);
foreach (var t in tables)
{
    var go = t.gameObject;
    string path = go.name; var p = go.transform.parent; int d = 0; while (p != null && d++ < 6) { path = p.name + "/" + path; p = p.parent; }
    Print("ScrapTable path=" + path + " activeSelf=" + go.activeSelf + " activeInHierarchy=" + go.activeInHierarchy + " enabled=" + t.enabled);
    var root = go.transform.parent != null ? go.transform.parent : go.transform;
    int rcount = 0, rvis = 0; foreach (var r in root.GetComponentsInChildren<Renderer>(true)) { rcount++; if (r.enabled && r.gameObject.activeInHierarchy) rvis++; }
    int ccount = 0, cen = 0; foreach (var c in root.GetComponentsInChildren<Collider>(true)) { ccount++; if (c.enabled && c.gameObject.activeInHierarchy) cen++; }
    Print($"  renderers={rcount} visible={rvis} colliders={ccount} enabled={cen} rootPos={root.position}");
    for (int i = 0; i < root.childCount && i < 15; i++) { var ch = root.GetChild(i); Print("  child: " + ch.name + " active=" + ch.gameObject.activeSelf); }
    try { var ut = t.upgradableTool; Print("  upgradableTool=" + (ut != null) + (ut != null ? " unlockedUpgrades=" + ut.UnlockedUpgradesCount + " isUnlocked0=" + ut.IsUnlocked(0) + " isAvailable0=" + ut.IsAvailable(0) : "")); } catch (Exception ex) { Print("  upgradableTool ex " + ex.Message); }
    try { Print("  container=" + (t.scrapsContainer != null) + " config=" + (t.config != null)); } catch (Exception ex) { Print("  container ex " + ex.Message); }
}
var list = Il2CppCMS.UI.Helpers.ShopHelper.SearchDecorationsTools("", 0);
foreach (var c in list)
{
    string s = (c.ObjectID ?? "") + "|" + (c.LoadName ?? "");
    if (s.IndexOf("scrap", StringComparison.OrdinalIgnoreCase) >= 0 || s.IndexOf("salvage", StringComparison.OrdinalIgnoreCase) >= 0 || s.IndexOf("repair", StringComparison.OrdinalIgnoreCase) >= 0 || s.IndexOf("machine", StringComparison.OrdinalIgnoreCase) >= 0)
        Print($"SHOP id={c.ObjectID} load={c.LoadName} price={c.Price} type={c.ObjectType} mod={c.IsMod}");
}
