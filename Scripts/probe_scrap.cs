// probe_scrap.cs: scrap jako statystyka, wartosc scrapu i koszt naprawy wg wzorow gry dla przedmiotow gracza, ScrapTable w scenie. Tylko odczyt.
Print("Scraps=" + Il2CppCMS.Shared.SharedGameDataManager.GetScraps() + " Money=" + Il2CppCMS.Shared.SharedGameDataManager.GetMoney());
try { Print("DevSettings.EnableScrapPerCondition=" + Il2Cpp.DevSettings.EnableScrapPerCondition); } catch (Exception ex) { Print("DevSettings ex " + ex.Message); }
var inv = UnityEngine.Object.FindObjectOfType<Il2CppCMS.Player.Inventory>(true);
if (inv == null) { Print("Inventory null"); return; }
System.Collections.Generic.HashSet<ulong> forScrap = new System.Collections.Generic.HashSet<ulong>();
try { var fs = inv.GetItemsForScrapProduction(); Print("GetItemsForScrapProduction count=" + (fs == null ? -1 : fs.Count)); if (fs != null) foreach (var b in fs) forScrap.Add(b.UID); } catch (Exception ex) { Print("GetItemsForScrapProduction ex " + ex.Message); }
try { var fr = inv.GetItemsForRepairTable(false); Print("GetItemsForRepairTable(false) count=" + (fr == null ? -1 : fr.Count)); var fb = inv.GetItemsForRepairTable(true); Print("GetItemsForRepairTable(true) count=" + (fb == null ? -1 : fb.Count)); } catch (Exception ex) { Print("RepairTable ex " + ex.Message); }
Il2CppSystem.Collections.Generic.List<Il2CppCMS.Player.Containers.IBaseItem> items;
if (!inv.ItemsManager.TryGetAllItems(Il2CppCMS.Items.StackSearchMode.All, out items) || items == null) { Print("TryGetAllItems false"); return; }
Print("Inventory items=" + items.Count);
int n = 0;
foreach (var b in items)
{
    if (n++ >= 40) break;
    var it = b.TryCast<Il2CppCMS.Player.Containers.Item>();
    if (it == null) { Print($"  [{b.GetType().Name}] id={b.ID} (not Item)"); continue; }
    string sc = "?", sb = "?", rc = "?", pr = "?";
    try { sc = Il2CppCMS.Core.MiniGames.ScrapRepairMiniGameHelper.GetScrapFromItem(it, false).ToString(); } catch (Exception ex) { sc = "ex " + ex.Message; }
    try { sb = Il2CppCMS.Core.MiniGames.ScrapRepairMiniGameHelper.GetScrapFromItem(it, true).ToString(); } catch (Exception ex) { sb = "ex " + ex.Message; }
    try { rc = Il2CppCMS.Core.MiniGames.ScrapRepairMiniGameHelper.GetCostToRepairItem(it).ToString(); } catch (Exception ex) { rc = "ex " + ex.Message; }
    try { pr = Il2Cpp.Helper.GetPrice(b, 1f).ToString(); } catch (Exception ex) { pr = "ex " + ex.Message; }
    Print($"  {it.ID} cond={it.Condition} show={it.ConditionToShow:F2} q={it.Quality} junk={it.IsJunk} new={it.IsNew} forScrap={forScrap.Contains(it.UID)} scrap={sc} scrapBonus={sb} repairCost={rc} price={pr}");
}
var tables = UnityEngine.Object.FindObjectsOfType<Il2CppCMS.Garage.Tools.ScrapTable>(true);
Print("ScrapTable count=" + tables.Length);
foreach (var t in tables) Print("  " + t.gameObject.name + " active=" + t.gameObject.activeInHierarchy + " pos=" + t.transform.position);
