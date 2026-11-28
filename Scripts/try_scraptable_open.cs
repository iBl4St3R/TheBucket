// try_scraptable_open.cs: proba otwarcia natywnego okna ScrapWindow przez WindowManager.Show<ScrapWindowParams>. Samo otwarcie nie zmienia danych; scrapowanie w oknie juz tak.
var t = UnityEngine.Object.FindObjectOfType<Il2CppCMS.Garage.Tools.ScrapTable>(true);
if (t == null) { Print("ScrapTable null"); return; }
var wm = Il2CppCMS.UI.WindowManager.Instance;
if (wm == null) { Print("WindowManager null"); return; }
var id = Il2CppCMS.UI.WindowID.Scrap;
Print("IsWindowDisabled(Scrap)=" + wm.IsWindowDisabled(id) + " IsWindowActive=" + wm.IsWindowActive(id) + " window=" + (wm.GetWindowByID(id) != null));
var p = new Il2CppCMS.UI.WindowParams.ScrapWindowParams();
p.ScrapTable = t;
bool shown = false;
try { shown = wm.Show<Il2CppCMS.UI.WindowParams.ScrapWindowParams>(id, p); Print("Show<params> returned " + shown); } catch (Exception ex) { Print("Show<params> ex " + ex.GetType().Name + ": " + ex.Message); }
Print("IsWindowActive after=" + wm.IsWindowActive(id));
