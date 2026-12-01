// TheBucket.cs
using CMS2026UITKFramework;
using MelonLoader;
using System;
using System.Collections.Generic;
using UnityEngine;

[assembly: MelonInfo(typeof(TheBucket.TheBucketPlugin), "TheBucket", "2.0.0", "iBlaster")]
[assembly: MelonGame("Red Dot Games", "Car Mechanic Simulator 2027 Demo")]
[assembly: MelonGame("Red Dot Games", "Car Mechanic Simulator 2027")]

namespace TheBucket
{
    // ── Shared popup helper ───────────────────────────────────────────────
    internal static class GameUI
    {
        internal static void Popup(string msg)
        {
            try
            {
                Il2CppCMS.UI.UIManager.Get()
                    .ShowPopup(msg, Il2Cpp.PopupType.Normal);
            }
            catch { }
        }
    }

    public class TheBucketPlugin : MelonMod
    {
        internal static MelonLogger.Instance Log => Melon<TheBucketPlugin>.Logger;

        private Il2CppCMS.Core.GameScript _gameScript;
        private float _gsNextTry;

        private const string HintKey = "E", HintMachine = "Use machine", HintWash = "Wash car", HintPaint = "Paint car";
        private ShopBulk _shopBulk;

        private WashPanel _washPanel;
        private PaintPanel _paintPanel;
        private ScrapPanel _scrapPanel;
        private RepairPanel _repairPanel;

        private PartsUnlocker _partsUnlocker;

        public override void OnSceneWasInitialized(int buildIndex, string sceneName)
        {
            if (!sceneName.ToLower().Contains("garage")) return;
            if (!FrameworkAPI.IsReady) return;

            _gsNextTry = 0f;
            _gameScript = null;
            SetMachineHint(null);
            _shopBulk ??= new ShopBulk();
            _shopBulk.Reset();

            _washPanel = new WashPanel();
            _paintPanel = new PaintPanel();
            _washPanel.Build();
            _paintPanel.Build();
            _scrapPanel = new ScrapPanel();
            _scrapPanel.Build();
            _repairPanel = new RepairPanel();
            _repairPanel.Build();
            Perks.OnSceneReset();
            ConsoleBridge.TryRegister();   // opcjonalnie: komenda addscrap, gdy jest Simple Console
            SkillsUnlocker.OnSceneReset(); // First Glance i Visual Inspection w demie

            // ── NOWE: reset unlockera przy kazdym wejsciu do garazu ──
            _partsUnlocker ??= new PartsUnlocker();
            _partsUnlocker.OnSceneReset();
        }

        public override void OnUpdate()
        {
            float dt = Time.deltaTime;
            _washPanel?.Tick(dt);
            _paintPanel?.Tick(dt);
            _scrapPanel?.Tick(dt);
            _repairPanel?.Tick(dt);
            _partsUnlocker?.Tick();
            if (_scrapPanel != null) // tylko w garazu (panele budowane w scenie garage)
            {
                UpdateMachineHint();
                _shopBulk?.Tick(); // E3: klawisz 1 w otwartym sklepie gry
                SkillsUnlocker.Tick();
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (_repairPanel != null && _repairPanel.IsVisible) { _repairPanel.Close(); return; }
                if (_scrapPanel != null && _scrapPanel.IsVisible) { _scrapPanel.Close(); return; }
                if (_paintPanel != null && _paintPanel.IsVisible) { _paintPanel.Close(); return; }
                if (_washPanel != null && _washPanel.IsVisible) { _washPanel.Close(); return; }
            }

            if (!Input.GetKeyDown(KeyCode.E)) return;

            EnsureGameScript();
            if (_gameScript == null) return;

            try
            {
                var hit = _gameScript.raycast.hit;
                var t = hit.transform;
                if (t == null) return;

                string localPath = GetLocalPath(t, 4);

                // Maszyna do odzysku (Tools/Scrap_Table_1(Clone)/...): wlasny panel, bo okno gry w demie sie nie pokazuje
                // Stol naprawy czesci (Tools/Repair_Table_1(Clone)/...); Body_Repair_Tool pomijamy
                if (IsRepairMachine(t))
                {
                    if (_repairPanel != null && !_repairPanel.IsVisible) _repairPanel.Open();
                    return;
                }

                if (IsScrapMachine(t))
                {
                    if (_scrapPanel != null && !_scrapPanel.IsVisible) _scrapPanel.Open();
                    return;
                }

                if (localPath.Contains("Bucket_1_With_Water"))
                {
                    var car = FindNearestCar(t.position, 5f);
                    if (car == null)
                    {
                        Log.Msg("[TheBucket] Wash: no car within 5m");
                        GameUI.Popup("<color=#ff6060>No car nearby to wash!</color>");
                        return;
                    }
                    _washPanel?.OpenFor(car);
                    return;
                }

                if (localPath.Contains("Spray_Paint"))
                {
                    var car = FindNearestCar(t.position, 5f);
                    if (car == null)
                    {
                        Log.Msg("[TheBucket] Paint: no car within 5m");
                        GameUI.Popup("<color=#ff6060>No car nearby to paint!</color>");
                        return;
                    }
                    _paintPanel?.OpenFor(car);
                    return;
                }
            }
            catch { }
        }

        private void EnsureGameScript()
        {
            // Podpowiedz pyta co klatke: ponawiamy najwyzej raz na sekunde, dopoki GameScript nie istnieje
            if (_gameScript != null || Time.unscaledTime < _gsNextTry) return;
            _gsNextTry = Time.unscaledTime + 1f;
            try { _gameScript = Il2CppCMS.Core.GameScript.Get(); }
            catch (Exception ex) { Log.Warning($"[TheBucket] GameScript: {ex.Message}"); }
        }

        // Maszyny z wlasnym panelem (sciezka obiektu jak w GetLocalPath, bez alokacji)
        private static bool IsScrapMachine(Transform t) => NameInParents(t, 4, "Scrap_Table");
        private static bool IsRepairMachine(Transform t) => NameInParents(t, 4, "Repair_Table");

        private static bool NameInParents(Transform t, int depth, string part)
        {
            for (int i = 0; i < depth && t != null; i++, t = t.parent)
                if (t.name.Contains(part)) return true;
            return false;
        }

        private bool AnyPanelVisible =>
            (_scrapPanel != null && _scrapPanel.IsVisible) ||
            (_repairPanel != null && _repairPanel.IsVisible) ||
            (_paintPanel != null && _paintPanel.IsVisible) ||
            (_washPanel != null && _washPanel.IsVisible);

        // "E  Use machine" w pasku skrotow frameworka, dopoki gracz patrzy na maszyne (wzor BlastCoreComputerHint)
        // Podpowiedz E w pasku skrotow frameworka, dopoki gracz patrzy na obiekt z akcja moda (maszyny, wiadro, puszka)
        private void UpdateMachineHint()
        {
            string label = null;
            if (!AnyPanelVisible)
            {
                EnsureGameScript();
                if (_gameScript != null)
                {
                    try { var t = _gameScript.raycast.hit.transform; if (t != null) label = HintFor(t); }
                    catch { }
                }
            }
            SetMachineHint(label);
        }

        // Napis podpowiedzi dla obiektu albo null (sciezki jak w obsludze E w OnUpdate)
        private static string HintFor(Transform t)
        {
            if (IsScrapMachine(t) || IsRepairMachine(t)) return HintMachine;
            if (NameInParents(t, 4, "Bucket_1_With_Water")) return HintWash;
            if (NameInParents(t, 4, "Spray_Paint")) return HintPaint;
            return null;
        }

        // Wspolny pasek podpowiedzi (HintBar w ShopBulk.cs): "E ..." obok "1 Add shopping list"
        private static void SetMachineHint(string label) => HintBar.Set(HintKey, label ?? "", label != null);

        private static string GetLocalPath(Transform t, int depth)
        {
            var parts = new List<string>();
            var cur = t;
            for (int i = 0; i < depth && cur != null; i++)
            {
                parts.Insert(0, cur.name);
                cur = cur.parent;
            }
            return string.Join("/", parts);
        }

        internal static Il2CppCMS.Core.Car.CarLoader FindNearestCar(Vector3 origin, float maxDist)
        {
            // 2027: brak CarLoaderOnCar. Transform samego CarLoader stoi w (0,0,0),
            // pozycja auta to GetRootTransform() (null dla pustych slotow). Sprawdzone probe_cars.cs.
            var loaders = UnityEngine.Object.FindObjectsOfType<Il2CppCMS.Core.Car.CarLoader>(true);

            Il2CppCMS.Core.Car.CarLoader best = null;
            float bestD = float.MaxValue;

            foreach (var cl in loaders)
            {
                if (cl == null) continue;
                if (string.IsNullOrWhiteSpace(cl.CarID)) continue;
                var rt = cl.GetRootTransform();
                if (rt == null) continue;

                float d = Vector3.Distance(origin, rt.position);
                if (d <= maxDist && d < bestD) { bestD = d; best = cl; }
            }
            return best;
        }
    }

    // ════════════════════════════════════════════════════════════════
    //  WASH PANEL
    // ════════════════════════════════════════════════════════════════
    internal class WashPanel
    {
        private const string ID = "TheBucket_Wash";
        private UIPanel _panel;
        private UILabelHandle _lblCar;
        private bool _isVisible;
        private Il2CppCMS.Core.Car.CarLoader _car;

        public bool IsVisible => _isVisible;
        public void Close() { _isVisible = false; _panel?.SetVisible(false); }

        public void Build()
        {
            FrameworkAPI.DestroyPanel(ID);
            const int W = 340, H = 160;
            _panel = UIPanel.Create(ID, 60, 60, W, H);
            _panel.AddTitleButton("X", Close, new Color(0.42f, 0.08f, 0.08f, 1f));
            _panel.Build(9999);
            _panel.SetScrollbarVisible(false);
            _panel.SetDragWhenScrollable(true);

            {
                var ve = UIRuntime.WrapVE(_panel.GetPanelRawPtr());
                var st = UIRuntime.GetStyle(ve);
                S.BgColor(st, new Color(0.04f, 0.10f, 0.16f, 0.97f));
                S.BorderRadius(st, 12f);
                S.BorderColor(st, new Color(0.20f, 0.55f, 1.00f, 0.60f));
                S.BorderWidth(st, 1.5f);
            }

            var hdr = _panel.AddRow(28f, 5f).AddLabel(
                "WASH CAR", 320f, new Color(0.35f, 0.80f, 1.00f, 1f));
            hdr.SetFontSize(14);
            _panel.AddSeparator();

            _lblCar = _panel.AddRow(24f, 4f).AddLabel(
                "", 320f, new Color(0.65f, 0.65f, 0.75f, 1f));
            _lblCar.SetFontSize(12);
            _panel.AddSpace(6f);

            var row = _panel.AddRow(32f, 6f);
            row.AddButton("Wash (free)", 200f, OnWash,
                new Color(0.08f, 0.22f, 0.38f, 1f));
            row.AddButton("Close", 110f, Close,
                new Color(0.35f, 0.08f, 0.08f, 1f));

            _panel.SetVisible(false);
        }

        public void OpenFor(Il2CppCMS.Core.Car.CarLoader car)
        {
            _car = car;
            _lblCar.SetText($"Car: {car.CarID}");
            _lblCar.SetColor(new Color(0.65f, 0.65f, 0.75f, 1f));
            _isVisible = true;
            _panel.SetVisible(true);
        }

        public void Tick(float dt) { }

        private void OnWash()
        {
            if (_car == null) return;
            try
            {
                var dbg = _car.gameObject.GetComponent<Il2Cpp.CarDebug>();
                if (dbg == null)
                {
                    Melon<TheBucketPlugin>.Logger.Warning("[TheBucket] CarDebug null");
                    GameUI.Popup("<color=#ff6060>Wash failed: CarDebug not found.</color>");
                    return;
                }

                InvokeFloat(dbg, "SetDirtness", 0f);
                InvokeFloat(dbg, "SetDustLevel", 0f);

                bool washed = GetWashFactor(dbg);
                if (!washed)
                    InvokeVoid(dbg, "ToggleWashFactor");

                _lblCar.SetText($"{_car.CarID} washed!");
                _lblCar.SetColor(new Color(0.20f, 0.90f, 0.40f, 1f));

                GameUI.Popup($"<color=#40e870>{_car.CarID} has been washed!</color>");
            }
            catch (Exception ex)
            {
                Melon<TheBucketPlugin>.Logger.Warning($"[TheBucket] Wash err: {ex.Message}");
                GameUI.Popup("<color=#ff6060>Wash failed. See MelonLoader log.</color>");
            }
        }

        private static bool GetWashFactor(Il2Cpp.CarDebug dbg)
        {
            try
            {
                var mi = dbg.GetType().GetMethod("get_WashFactor",
                    System.Reflection.BindingFlags.Public |
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance);
                if (mi == null)
                {
                    Melon<TheBucketPlugin>.Logger.Warning(
                        "[TheBucket] get_WashFactor not found");
                    return false;
                }
                return (bool)mi.Invoke(dbg, null);
            }
            catch (Exception ex)
            {
                Melon<TheBucketPlugin>.Logger.Warning(
                    $"[TheBucket] GetWashFactor err: {ex.Message}");
                return false;
            }
        }

        private static void InvokeVoid(Il2Cpp.CarDebug dbg, string name)
        {
            var mi = dbg.GetType().GetMethod(name,
                System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance);
            mi?.Invoke(dbg, null);
        }

        private static void InvokeFloat(Il2Cpp.CarDebug dbg, string name, float v)
        {
            var mi = dbg.GetType().GetMethod(name,
                System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance);
            mi?.Invoke(dbg, new object[] { v });
        }
    }

    // ════════════════════════════════════════════════════════════════
    //  PAINT PANEL
    // ════════════════════════════════════════════════════════════════
    internal class PaintPanel
    {
        private const string ID = "TheBucket_Paint";
        private const float REVERT_DELAY = 5f;
        private const float PAINT_COST = 1000f;

        private UIPanel _panel;
        private UILabelHandle _lblCar;
        private UILabelHandle _lblColorStatus;
        private UILabelHandle _lblRevertTimer;
        private bool _isVisible;

        private Il2CppCMS.Core.Car.CarLoader _car;
        private int _originalColorIdx = -1;
        private int _previewColorIdx = -1;
        private bool _committed = false;
        private bool _revertPending = false;
        private float _revertTimer = 0f;

        // Odliczanie w popupie — wysyłamy popup tylko gdy zmienia się sekunda
        private int _lastPopupSecond = -1;

        public bool IsVisible => _isVisible;

        public void Close()
        {
            _isVisible = false;
            _panel?.SetVisible(false);

            if (_previewColorIdx >= 0 && !_committed)
            {
                _revertPending = true;
                _revertTimer = REVERT_DELAY;
                _lastPopupSecond = (int)REVERT_DELAY; // wymuś popup od razu
            }
        }

        public void Build()
        {
            FrameworkAPI.DestroyPanel(ID);
            const int W = 680, H = 520;
            _panel = UIPanel.Create(ID, 100, 40, W, H);
            _panel.AddTitleButton("X", Close, new Color(0.42f, 0.08f, 0.08f, 1f));
            _panel.Build(9998);
            _panel.SetScrollbarVisible(true);
            _panel.SetDragWhenScrollable(true);

            {
                var ve = UIRuntime.WrapVE(_panel.GetPanelRawPtr());
                var st = UIRuntime.GetStyle(ve);
                S.BgColor(st, new Color(0.06f, 0.05f, 0.10f, 0.97f));
                S.BorderRadius(st, 12f);
                S.BorderColor(st, new Color(0.70f, 0.30f, 1.00f, 0.60f));
                S.BorderWidth(st, 1.5f);
            }

            _panel.SetVisible(false);
        }

        public void OpenFor(Il2CppCMS.Core.Car.CarLoader car)
        {
            _revertPending = false;
            _revertTimer = 0f;
            _lastPopupSecond = -1;

            _car = car;
            _committed = false;
            _previewColorIdx = -1;
            _originalColorIdx = -1;

            Build();

            var hdr = _panel.AddRow(28f, 5f).AddLabel(
                "SPRAY PAINT", 660f, new Color(0.85f, 0.50f, 1.00f, 1f));
            hdr.SetFontSize(14);
            _panel.AddSeparator();

            _lblCar = _panel.AddRow(22f, 3f).AddLabel(
                $"Car: {car.CarID}", 660f, new Color(0.65f, 0.65f, 0.75f, 1f));
            _lblCar.SetFontSize(12);

            _lblColorStatus = _panel.AddRow(22f, 3f).AddLabel(
                "Choose a color", 660f, new Color(0.55f, 0.55f, 0.65f, 1f));
            _lblColorStatus.SetFontSize(12);

            _lblRevertTimer = _panel.AddRow(18f, 2f).AddLabel(
                "", 660f, new Color(1f, 0.65f, 0.20f, 1f));
            _lblRevertTimer.SetFontSize(11);

            _panel.AddSeparator();
            _panel.AddSpace(4f);

            BuildColorPalette(car);

            _panel.AddSpace(8f);
            _panel.AddSeparator();
            var btnRow = _panel.AddRow(34f, 6f);
            btnRow.AddButton($"PAINT  (-{PAINT_COST:F0}$)", 260f,
                OnCommitPaint, new Color(0.28f, 0.08f, 0.32f, 1f));
            btnRow.AddButton("Close", 120f, Close,
                new Color(0.35f, 0.08f, 0.08f, 1f));

            _isVisible = true;
            _panel.SetVisible(true);
        }

        private void BuildColorPalette(Il2CppCMS.Core.Car.CarLoader cl)
        {
            try
            {
                var allColors = cl.AllowedColors;
                if (allColors == null || allColors.Count == 0)
                {
                    _panel.AddLabel("  No colors available")
                          .SetColor(new Color(0.5f, 0.5f, 0.6f, 1f));
                    return;
                }

                int total = allColors.Count;
                const float CBW = 36f, CBH = 26f;
                const int perRow = 15;
                int rowCount = (total + perRow - 1) / perRow;

                for (int ri = 0; ri < rowCount; ri++)
                {
                    var cbRow = _panel.AddRow(CBH + 4f, 3f);
                    for (int ci = 0; ci < perRow; ci++)
                    {
                        int gIdx = ri * perRow + ci;
                        if (gIdx >= total) break;

                        float cr = 0.5f, cg = 0.5f, cb = 0.5f;
                        string hexStr = "#888888";
                        try
                        {
                            var rawCol = allColors[gIdx].Color;
                            cr = rawCol.r; cg = rawCol.g; cb = rawCol.b;
                            if (cr > 1f || cg > 1f || cb > 1f)
                            { cr /= 255f; cg /= 255f; cb /= 255f; }
                            cr = Mathf.Clamp01(cr);
                            cg = Mathf.Clamp01(cg);
                            cb = Mathf.Clamp01(cb);
                            hexStr = $"#{Mathf.RoundToInt(cr * 255):X2}" +
                                     $"{Mathf.RoundToInt(cg * 255):X2}" +
                                     $"{Mathf.RoundToInt(cb * 255):X2}";
                        }
                        catch { }

                        int capIdx = gIdx;
                        var capCol = new Color(cr, cg, cb, 1f);
                        string capHex = hexStr;

                        cbRow.AddButton("", CBW,
                            () => OnPickColor(capIdx, capCol, capHex), capCol);
                    }
                }
            }
            catch (Exception ex)
            {
                Melon<TheBucketPlugin>.Logger.Warning(
                    $"[TheBucket] BuildColorPalette: {ex.Message}");
            }
        }

        private void OnPickColor(int idx, Color col, string hex)
        {
            if (_car == null) return;

            if (_originalColorIdx < 0)
                _originalColorIdx = GetCurrentColorIdx();

            _previewColorIdx = idx;
            _committed = false;

            ApplyColor(idx);

            _lblColorStatus.SetText($"Preview: #{idx}  {hex}. Close or click PAINT");
            _lblColorStatus.SetColor(col);
            _lblRevertTimer.SetText("");
        }

        private void OnCommitPaint()
        {
            if (_car == null || _previewColorIdx < 0)
            {
                GameUI.Popup("<color=#ff6060>Select a color first!</color>");
                return;
            }

            try
            {
                long money = Il2CppCMS.Shared.SharedGameDataManager.GetMoney();
                if (money < PAINT_COST)
                {
                    string msg = $"<color=#ff6060>Not enough money! " +
                                 $"({money:F0} / {PAINT_COST:F0}$)</color>";
                    _lblColorStatus.SetText(
                        $"Not enough money! ({money:F0} / {PAINT_COST:F0}$)");
                    _lblColorStatus.SetColor(new Color(1f, 0.3f, 0.3f, 1f));
                    GameUI.Popup(msg);
                    return;
                }
                // 2027: AddMoneyRpc usuniete, statyczne AddMoney(long)
                Il2CppCMS.Shared.SharedGameDataManager.AddMoney(-(long)PAINT_COST);
                Melon<TheBucketPlugin>.Logger.Msg(
                    $"[TheBucket] Paint: charged {PAINT_COST:F0}$ (money before: {money})");
            }
            catch (Exception ex)
            {
                // bez pobrania oplaty nie lakierujemy (podglad cofnie sie sam)
                Melon<TheBucketPlugin>.Logger.Warning(
                    $"[TheBucket] Money: {ex.Message}");
                return;
            }

            ApplyColor(_previewColorIdx);
            _committed = true;
            _revertPending = false;
            _revertTimer = 0f;
            _lastPopupSecond = -1;
            _originalColorIdx = _previewColorIdx;

            _lblColorStatus.SetText(
                $"Painted! #{_previewColorIdx}  (-{PAINT_COST:F0}$)");
            _lblColorStatus.SetColor(new Color(0.20f, 0.90f, 0.40f, 1f));
            _lblRevertTimer.SetText("");

            GameUI.Popup($"<color=#40e870>{_car?.CarID} painted! " +
                         $"-{PAINT_COST:F0}$</color>");
        }

        public void Tick(float dt)
        {
            if (!_revertPending) return;

            _revertTimer -= dt;

            if (_revertTimer <= 0f)
            {
                RevertNow();
                return;
            }

            // Popup odliczający — wysyłamy tylko gdy zmienia się pełna sekunda
            int secs = Mathf.CeilToInt(_revertTimer);
            if (secs != _lastPopupSecond)
            {
                _lastPopupSecond = secs;
                string color = secs <= 2 ? "#ff6060" : "#ffaa30";
                GameUI.Popup(
                    $"<color={color}>Preview color reverts in {secs}s...</color>");
            }
        }

        private void RevertNow()
        {
            if (_originalColorIdx >= 0)
                ApplyColor(_originalColorIdx);

            _revertPending = false;
            _revertTimer = 0f;
            _lastPopupSecond = -1;
            _previewColorIdx = -1;

            GameUI.Popup("<color=#a0a0c0>Color preview reverted.</color>");
        }

        private int GetCurrentColorIdx()
        {
            if (_car == null) return 0;
            try
            {
                var current = _car.CurrentColor;
                var ac = _car.AllowedColors;
                if (ac == null || ac.Count == 0) return 0;

                int bestIdx = 0;
                float bestDist = float.MaxValue;
                for (int i = 0; i < ac.Count; i++)
                {
                    var c = ac[i].Color;
                    float dist = Math.Abs(c.r - current.r)
                               + Math.Abs(c.g - current.g)
                               + Math.Abs(c.b - current.b);
                    if (dist < bestDist) { bestDist = dist; bestIdx = i; }
                }
                Melon<TheBucketPlugin>.Logger.Msg(
                    $"[TheBucket] CurrentColor={current} -> idx={bestIdx} dist={bestDist}");
                return bestIdx;
            }
            catch (Exception ex)
            {
                Melon<TheBucketPlugin>.Logger.Warning(
                    $"[TheBucket] GetCurrentColorIdx err: {ex.Message}");
                return 0;
            }
        }

        private void ApplyColor(int idx)
        {
            if (_car == null) return;
            try
            {
                var ac = _car.AllowedColors;
                if (ac == null || idx < 0 || idx >= ac.Count) return;
                Il2CppCMS.Core.Car.CarLoaderExtension
                    .SetRandomCarColor(_car, ac[idx], false);
            }
            catch (Exception ex)
            {
                Melon<TheBucketPlugin>.Logger.Warning(
                    $"[TheBucket] ApplyColor: {ex.Message}");
            }
        }
    }
}