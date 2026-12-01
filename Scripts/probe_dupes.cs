// Szuka duplikatow w ekwipunku: ten sam UID dwa razy albo ta sama czesc kilka razy (tylko odczyt)
var inv = UnityEngine.Object.FindObjectOfType<Il2CppCMS.Player.Inventory>(true);
if (inv == null) { Print("no inventory"); return; }
if (!inv.ItemsManager.TryGetAllItems(Il2CppCMS.Items.StackSearchMode.NormalItemsOnly, out var list) || list == null) { Print("no items"); return; }
var uids = new System.Collections.Generic.Dictionary<ulong, int>();
var ids = new System.Collections.Generic.Dictionary<string, int>();
int n = 0;
foreach (var b in list)
{
    if (b == null) continue;
    n++;
    var it = b.TryCast<Il2CppCMS.Player.Containers.Item>();
    string id = it != null ? it.ID : b.GetType().Name;
    uids[b.UID] = uids.TryGetValue(b.UID, out var u) ? u + 1 : 1;
    ids[id] = ids.TryGetValue(id, out var k) ? k + 1 : 1;
    Print($"uid={b.UID} stack={b.StackUID} {id} cond={(it != null ? it.Condition : -1)} dent={(it != null ? it.Dent : -1)}");
}
Print($"items {n}, unique uids {uids.Count}");
foreach (var kv in uids) if (kv.Value > 1) Print($"DUP UID {kv.Key} x{kv.Value}");
foreach (var kv in ids) if (kv.Value > 1) Print($"same part {kv.Key} x{kv.Value}");
