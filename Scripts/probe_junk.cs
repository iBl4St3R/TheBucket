// probe_junk.cs: prog zlomu (GlobalData.JunkCondition) a IsJunk/Condition czesci z ekwipunku, dzien gry (TimeManager). Tylko odczyt.
try { Print("GlobalData.JunkCondition=" + Il2Cpp.GlobalData.JunkCondition); } catch (Exception ex) { Print("JunkCondition ex " + ex.Message); }
try { var tm = UnityEngine.Object.FindObjectOfType<Il2CppCMS.Core.TimeManagement.TimeManager>(); Print("TimeManager=" + (tm != null) + (tm != null ? " day=" + tm.GetCurrentDay() : "")); } catch (Exception ex) { Print("TimeManager ex " + ex.Message); }
var inv = UnityEngine.Object.FindObjectOfType<Il2CppCMS.Player.Inventory>(true);
Il2CppSystem.Collections.Generic.List<Il2CppCMS.Player.Containers.IBaseItem> items;
if (inv != null && inv.ItemsManager.TryGetAllItems(Il2CppCMS.Items.StackSearchMode.NormalItemsOnly, out items) && items != null)
    foreach (var b in items)
    {
        var it = b.TryCast<Il2CppCMS.Player.Containers.Item>(); if (it == null) continue;
        Print($"  {it.ID} cond={it.Condition} ({it.Condition / 255f:F3}) GetCondition={it.GetCondition():F3} show={it.ConditionToShow:F3} junk={it.IsJunk} repairCost={Il2CppCMS.Core.MiniGames.ScrapRepairMiniGameHelper.GetCostToRepairItem(it)}");
    }
