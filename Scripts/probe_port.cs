// probe_port.cs: sprawdzenie API uzywanego przez TheBucket w 2027 (CarDebug, palety, dekoracje, myjnia/lakiernia). Tylko odczyt.
foreach (var cl in UnityEngine.Object.FindObjectsOfType<CarLoader>(true))
{
    if (string.IsNullOrWhiteSpace(cl.CarID)) continue;
    var dbg = cl.gameObject.GetComponent<Il2Cpp.CarDebug>();
    string wf = "-";
    try { if (dbg != null) wf = dbg.WashFactor.ToString(); } catch (Exception ex) { wf = "ex " + ex.Message; }
    int ac = -1; try { ac = cl.AllowedColors == null ? -1 : cl.AllowedColors.Count; } catch { }
    Print($"{cl.gameObject.name} {cl.CarID} CarDebug={(dbg != null)} WashFactor={wf} AllowedColors={ac} CurrentColor={cl.CurrentColor} pos={cl.GetRootTransform().position}");
}
int nb = 0, ns = 0;
foreach (var t in UnityEngine.Object.FindObjectsOfType<Transform>(true))
{
    string n = t.name;
    if (n.Contains("Bucket") && nb++ < 8) Print("Bucket-like: " + n + " parent=" + (t.parent != null ? t.parent.name : "-") + " active=" + t.gameObject.activeInHierarchy + " pos=" + t.position);
    if (n.Contains("Spray") && ns++ < 8) Print("Spray-like: " + n + " parent=" + (t.parent != null ? t.parent.name : "-") + " active=" + t.gameObject.activeInHierarchy + " pos=" + t.position);
}
Print($"Bucket total={nb} Spray total={ns}");
foreach (var tn in new[] { "Il2CppCMS.CarWash.CarWashController", "Il2CppCMS.PaintShop.PaintShopController" })
{
    var ty = typeof(CarLoader).Assembly.GetType(tn);
    if (ty == null) { Print(tn + ": type missing"); continue; }
    var arr = UnityEngine.Object.FindObjectsOfType(Il2CppInterop.Runtime.Il2CppType.From(ty), true);
    Print(tn + ": count=" + arr.Length);
    foreach (var o in arr) { var c = o.TryCast<Component>(); if (c != null) Print("  " + c.gameObject.name + " active=" + c.gameObject.activeInHierarchy + " pos=" + c.transform.position); }
}
Print("Money=" + Il2CppCMS.Shared.SharedGameDataManager.GetMoney());
