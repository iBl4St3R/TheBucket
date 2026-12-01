// Czyta Condition, Dent i ConditionToShow czesci w ekwipunku (tylko odczyt)
var inv = UnityEngine.Object.FindObjectOfType<Il2CppCMS.Player.Inventory>(true);
if (inv == null) { Print("no inventory"); return; }
if (!inv.ItemsManager.TryGetAllItems(Il2CppCMS.Items.StackSearchMode.NormalItemsOnly, out var list) || list == null) { Print("no items"); return; }
foreach (var b in list)
{
    var it = b?.TryCast<Il2CppCMS.Player.Containers.Item>();
    if (it == null) continue;
    Print($"{it.ID}: cond={it.Condition} dent={it.Dent} show={it.ConditionToShow:F3} getCond={it.GetCondition():F3} perfect={it.IsPerfectCondition}");
}
