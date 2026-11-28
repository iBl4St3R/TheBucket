// try_scraptable_open2.cs: bezposrednie ScrapWindow.Show<ScrapWindowParams>, powod bledu okna, stan gry. Samo otwarcie nie zmienia danych.
var t = UnityEngine.Object.FindObjectOfType<Il2CppCMS.Garage.Tools.ScrapTable>(true);
var wm = Il2CppCMS.UI.WindowManager.Instance;
var w = wm.GetWindowByID(Il2CppCMS.UI.WindowID.Scrap).TryCast<Il2CppCMS.UI.Windows.ScrapWindow>();
if (w == null) { Print("ScrapWindow cast null"); return; }
try { Print("GetErrorReason='" + w.GetErrorReason() + "'"); } catch (Exception ex) { Print("GetErrorReason ex " + ex.Message); }
try { var items = w.GetItems(); Print("GetItems count=" + (items == null ? -1 : items.Count)); } catch (Exception ex) { Print("GetItems ex " + ex.Message); }
try { Print("Title='" + w.GetWindowTitle() + "'"); } catch (Exception ex) { Print("Title ex " + ex.Message); }
var p = new Il2CppCMS.UI.WindowParams.ScrapWindowParams();
p.ScrapTable = t;
try { Print("w.Show<params> returned " + w.Show<Il2CppCMS.UI.WindowParams.ScrapWindowParams>(p)); } catch (Exception ex) { Print("w.Show ex " + ex.GetType().Name + ": " + ex.Message); }
Print("goActive after=" + w.gameObject.activeInHierarchy + " IsWindowActive=" + wm.IsWindowActive(Il2CppCMS.UI.WindowID.Scrap));
