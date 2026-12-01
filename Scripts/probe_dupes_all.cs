// Duplikaty we wszystkich kontenerach (ekwipunek + magazyny): ten sam obiekt / UID w kilku miejscach, liczby sztuk wg ID (tylko odczyt)
var uidWhere = new System.Collections.Generic.Dictionary<ulong, System.Collections.Generic.List<string>>();
var idCount = new System.Collections.Generic.Dictionary<string, int>();
int total = 0;
System.Action<string, Il2CppCMS.Items.ItemContainerManager> scan = (name, mgr) =>
{
    if (mgr == null) { Print($"{name}: no manager"); return; }
    int n = 0;
    var stacks = mgr.Stacks;
    for (int i = 0; i < stacks.Count; i++)
    {
        var st = stacks[i];
        if (st == null || st.Items == null) continue;
        for (int j = 0; j < st.Items.Count; j++)
        {
            var b = st.Items[j];
            if (b == null) continue;
            n++; total++;
            var it = b.TryCast<Il2CppCMS.Player.Containers.Item>();
            string id = it != null ? it.ID : ("[" + b.GetType().Name + "]");
            idCount[id] = idCount.TryGetValue(id, out var k) ? k + 1 : 1;
            if (!uidWhere.TryGetValue(b.UID, out var l)) uidWhere[b.UID] = l = new System.Collections.Generic.List<string>();
            l.Add($"{name}:{id}:stack{st.UID}");
        }
    }
    Print($"{name}: {n} item(s), {stacks.Count} stack(s)");
};
var inv = UnityEngine.Object.FindObjectOfType<Il2CppCMS.Player.Inventory>(true);
scan("Inventory", inv?.ItemsManager);
var wh = UnityEngine.Object.FindObjectOfType<Il2CppCMS.Warehouse.Warehouse>();
if (wh != null)
{
    var ws = wh.Warehouses;
    for (int i = 0; i < ws.Count; i++) { var wo = ws[i]; if (wo != null) scan($"WH{i}:{wo.name}", wo.ItemsManager); }
}
Print($"total {total}, unique uids {uidWhere.Count}");
foreach (var kv in uidWhere) if (kv.Value.Count > 1) Print($"DUP UID {kv.Key}: {string.Join(" | ", kv.Value)}");
foreach (var kv in idCount) if (kv.Value >= 3) Print($"{kv.Key} x{kv.Value}");
