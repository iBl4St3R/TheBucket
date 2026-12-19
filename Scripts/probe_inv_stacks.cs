// probe_inv_stacks.cs (bug "Junk only removes everything"): stosy ekwipunku gracza, sztuki w stosie z UID, stanem i IsJunk. Tylko odczyt.
// Pytanie: czy w jednym stosie leza sztuki zlom i dobre, i co zwraca TryFindItem (sztuke czy stos).
var inv = UnityEngine.Object.FindObjectOfType<Il2CppCMS.Player.Inventory>(true);
var mgr = inv.ItemsManager;
foreach (var s in mgr.Stacks)
{
    if (s == null) continue;
    var items = s.Items;
    var line = "stack " + s.UID + " " + s.ItemID + " count=" + s.ItemsCount + " groups=" + s.ContainsGroups + ":";
    if (items != null) foreach (var b in items)
    {
        var it = b.TryCast<Il2CppCMS.Player.Containers.Item>();
        line += " [uid=" + b.UID + " suid=" + b.StackUID + (it != null ? " c=" + it.Condition + " show=" + it.ConditionToShow.ToString("F2") + " junk=" + it.IsJunk : "") + "]";
    }
    Print(line);
}
Print("all stacks: " + mgr.Stacks.Count);
