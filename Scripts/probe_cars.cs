// probe_cars.cs: lista CarLoader w scenie i ich pozycje (zamiennik CarLoaderOnCar z 2026). Tylko odczyt.
var all = UnityEngine.Object.FindObjectsOfType<CarLoader>(true);
Print("CarLoader count: " + all.Length);
var player = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
Print("Camera: " + player);
foreach (var cl in all)
{
    string id = cl.CarID;
    string self = cl.transform.position.ToString() + " go=" + cl.gameObject.name;
    string root = "null";
    try { var rt = cl.GetRootTransform(); if (rt != null) root = rt.position + " " + rt.name; } catch (Exception ex) { root = "ex " + ex.Message; }
    string body = "null";
    try { if (cl.Body != null) body = cl.Body.transform.position + " " + cl.Body.name; } catch (Exception ex) { body = "ex " + ex.Message; }
    string rootGo = "null";
    try { if (cl.root != null) rootGo = cl.root.transform.position + " " + cl.root.name; } catch (Exception ex) { rootGo = "ex " + ex.Message; }
    Print($"id='{id}' active={cl.gameObject.activeInHierarchy} self={self} | GetRootTransform={root} | Body={body} | root={rootGo} | distCam={Vector3.Distance(player, cl.transform.position):F1}");
}
