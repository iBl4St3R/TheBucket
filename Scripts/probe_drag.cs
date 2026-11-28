// probe_drag.cs: diagnoza "okno ucieka w lewo po kliknieciu". Przez 60 s loguje kazdy klik i kazda zmiane pozycji widocznych paneli frameworka
// (pola prywatne UIPanel przez refleksje) oraz pozycje myszy (stare Input i nowy Input System). Tylko odczyt.
var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static;
var fwAsm = typeof(CMS2026UITKFramework.UIPanel).Assembly;
var plugType = fwAsm.GetType("CMS2026UITKFramework.FrameworkPlugin");
var list = (System.Collections.IList)plugType.GetField("ActivePanels", bf).GetValue(null);
var pt = typeof(CMS2026UITKFramework.UIPanel);
var fX = pt.GetField("_x", bf); var fY = pt.GetField("_y", bf); var fT = pt.GetField("_title", bf); var fV = pt.GetField("_visible", bf);
var fD = pt.GetField("_dragging", bf); var fO = pt.GetField("_dragOffset", bf); var fW = pt.GetField("_width", bf);
Func<string> newMouse = () =>
{
    try
    {
        var mt = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("UnityEngine.InputSystem.Mouse")).FirstOrDefault(t => t != null);
        var cur = mt?.GetProperty("current")?.GetValue(null);
        var pos = cur?.GetType().GetProperty("position")?.GetValue(cur);
        var v = pos?.GetType().GetMethod("ReadValue", Type.EmptyTypes)?.Invoke(pos, null);
        return v?.ToString() ?? "n/a";
    }
    catch (Exception ex) { return "ex " + ex.Message; }
};
var last = new System.Collections.Generic.Dictionary<object, string>();
Log($"[drag] start: Screen {Screen.width}x{Screen.height}, panels {list.Count}, cursor lock={Cursor.lockState} visible={Cursor.visible}");
System.Collections.IEnumerator Run()
{
    float end = Time.unscaledTime + 60f;
    while (Time.unscaledTime < end)
    {
        bool down = Input.GetMouseButtonDown(0), up = Input.GetMouseButtonUp(0);
        foreach (var p in list)
        {
            if (!(bool)fV.GetValue(p)) continue;
            string pos = $"x={(float)fX.GetValue(p):F0} y={(float)fY.GetValue(p):F0} w={(float)fW.GetValue(p):F0} drag={fD.GetValue(p)} off={fO.GetValue(p)}";
            bool changed = !last.TryGetValue(p, out var prev) || prev != pos;
            if (down || up || changed)
                Log($"[drag] f{Time.frameCount} {(down ? "DOWN " : "")}{(up ? "UP " : "")}'{fT.GetValue(p)}' {pos} | legacy mouse={Input.mousePosition} new={newMouse()}");
            last[p] = pos;
        }
        yield return null;
    }
    Log("[drag] end");
}
MelonLoader.MelonCoroutines.Start(Run());
Print("[drag] logging 60 s: open a panel and click on it");
