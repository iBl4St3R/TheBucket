// TheBucketUi.cs
using CMS2026UITKFramework;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TheBucket
{
    // ════════════════════════════════════════════════════════════════
    //  Wspolne helpery UI paneli maszyn (wzor BlastCoreTheme z BlastCoreOS)
    // ════════════════════════════════════════════════════════════════
    internal static class Ui
    {
        public const float TitleH = 24f;

        public static readonly Color WindowBg = Hex(0x14171B);
        public static readonly Color Surface = Hex(0x1C2026);
        public static readonly Color SurfaceRaised = Hex(0x252B33);
        public static readonly Color SurfaceHover = Hex(0x2E3540);
        public static readonly Color SurfacePress = Hex(0x171B20);
        public static readonly Color Border = Hex(0x323A44);
        public static readonly Color Text = Hex(0xE8EAED);
        public static readonly Color TextDim = Hex(0x9AA4AE);
        public static readonly Color Accent = Hex(0x3DBE4E);
        public static readonly Color AccentDark = Hex(0x1F5F28);
        public static readonly Color AccentHover = Hex(0x2A7A35);
        public static readonly Color Warning = Hex(0xE0A030);
        public static readonly Color Danger = Hex(0xD9483B);
        public static readonly Color Gold = Hex(0xF2C230);
        public static readonly Color ScrapColor = new Color(0.55f, 0.80f, 1.00f, 1f);
        public static readonly Color JunkBg = new Color(0.26f, 0.08f, 0.07f, 1f);
        public static readonly Color JunkBgHover = new Color(0.34f, 0.11f, 0.09f, 1f);
        public static readonly Color JunkBorder = new Color(0.55f, 0.16f, 0.14f, 1f);
        public static readonly Color JunkText = new Color(1f, 0.45f, 0.40f, 1f);
        public static readonly Color Clear = new Color(0f, 0f, 0f, 0f);

        private static MelonLogger.Instance Log => Melon<TheBucketPlugin>.Logger;

        public static Color Hex(int rgb) => new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);

        public static Color ConditionColor(float percent) => percent < 40f ? Danger : (percent < 75f ? Warning : Accent);

        // Panel frameworka z wyrownanym licznikiem CursorManager (zasada 7, wzor GlideUi.CreatePanel). Zwraca panel ukryty.
        public static UIPanel CreatePanel(string title, float w, float h, Action onClose, out object root)
        {
            root = null;
            FrameworkAPI.DestroyPanel(title);
            var p = UIPanel.Create(title, 120f, 60f, w, h);
            if (p == null) return null;
            p.AddTitleButton("X", onClose, new Color(0.42f, 0.08f, 0.08f, 1f));
            p.Build(9999);
            CursorManager.Request(); // panel rodzi sie widoczny bez Request(); SetVisible(false) robi Release()
            p.SetScrollbarVisible(false);
            p.SetDragWhenScrollable(false);

            var st = UIRuntime.GetStyle(UIRuntime.WrapVE(p.GetPanelRawPtr()));
            S.BgColor(st, WindowBg);
            S.BorderRadius(st, 8f);
            S.BorderColor(st, Border);
            S.BorderWidth(st, 1.5f);

            // Wnetrze jako nakladka pod paskiem tytulu (absolutne pozycje, bez wierszy frameworka)
            root = Box(null, 0f, TitleH, w, h - TitleH, Clear);
            p.AddOverlayToPanel(root);
            p.SetVisible(false);
            return p;
        }

        public static object Box(object parent, float x, float y, float w, float h, Color bg, Color? border = null, float radius = 0f)
        {
            var ve = UIRuntime.NewVE();
            var s = UIRuntime.GetStyle(ve);
            S.Position(s, "Absolute");
            S.Left(s, x); S.Top(s, y);
            S.Width(s, w); S.Height(s, h);
            S.BgColor(s, bg);
            if (border.HasValue) { S.BorderWidth(s, 1f); S.BorderColor(s, border.Value); }
            if (radius > 0f) S.BorderRadius(s, radius);
            if (parent != null) UIRuntime.AddChild(parent, ve);
            return ve;
        }

        public static UILabelHandle Label(UIPanel p, object container, string text, float x, float y, float w, float h, int fontSize, Color color, bool bold = false, bool wrap = false, TextAnchor align = TextAnchor.MiddleLeft)
        {
            var lbl = p.AddLabelToContainer(container, text, x, y, w, h, color);
            lbl.SetFontSize(fontSize);
            var s = UIRuntime.GetStyle(VE(lbl));
            S.TextAlign(s, align);
            if (bold) S.FontBold(s, true);
            if (wrap) S.WhiteSpaceNormal(s);
            return lbl;
        }

        public static object VE(UILabelHandle h) => UIRuntime.WrapVE(h.GetRawPtr());

        public static IntPtr Button(UIPanel p, object container, string text, float x, float y, float w, float h, Action onClick, bool primary, bool hover = true, int fontSize = 13)
        {
            Color bg = primary ? AccentDark : SurfaceRaised;
            Color hoverBg = primary ? AccentHover : SurfaceHover;
            var ptr = p.AddButtonToContainer(container, text, x, y, w, h, bg, onClick);
            if (hover) p.WireHover(ptr, bg, hoverBg, SurfacePress);
            var s = UIRuntime.GetStyle(UIRuntime.WrapVE(ptr));
            S.BorderRadius(s, 6f);
            S.FontSize(s, fontSize);
            S.Color(s, Text);
            return ptr;
        }

        // WrapVE daje VisualElement, a "text" jest wlasciwoscia Button: obiekt musi byc typu Button
        public static void SetButtonText(IntPtr ptr, string text)
        {
            if (ptr == IntPtr.Zero) return;
            try { UIRuntime.ButtonType.GetProperty("text").SetValue(Activator.CreateInstance(UIRuntime.ButtonType, new object[] { ptr }), text); }
            catch (Exception ex) { Log.Warning($"[TheBucket] UI button text: {ex.Message}"); }
        }

        public static void SetButtonBg(IntPtr ptr, Color c)
        {
            if (ptr == IntPtr.Zero) return;
            try { S.BgColor(UIRuntime.GetStyle(UIRuntime.WrapVE(ptr)), c); } catch { }
        }

        public static void PickIgnore(object ve)
        {
            try
            {
                var prop = UIRuntime.VisualElementType.GetProperty("pickingMode");
                if (prop != null) prop.SetValue(ve, Enum.Parse(prop.PropertyType, "Ignore"));
            }
            catch { }
        }

        public static void Show(object ve, bool show) { if (ve != null) S.Display(UIRuntime.GetStyle(ve), show); }
        public static void Left(object ve, float x) { if (ve != null) S.Left(UIRuntime.GetStyle(ve), x); }
        public static void Width(object ve, float w) { if (ve != null) S.Width(UIRuntime.GetStyle(ve), w); }
        public static void Bg(object ve, Color c) { if (ve != null) S.BgColor(UIRuntime.GetStyle(ve), c); }

        public static void ClearChildren(object ve)
        {
            if (ve == null) return;
            try { UIRuntime.VisualElementType.GetMethod("Clear")?.Invoke(ve, null); }
            catch (Exception ex) { Log.Warning($"[TheBucket] UI clear: {ex.Message}"); }
        }

        // Sprite UI gry po nazwie (np. "scrap_icon": 64x64 i 32x32 w atlasie UI, bierzemy najwiekszy). Skan Resources raz na sesje.
        private static readonly Dictionary<string, Sprite> _sprites = new();
        private static bool _spritesScanned;

        public static Sprite GameSprite(string name)
        {
            if (!_spritesScanned)
            {
                _spritesScanned = true;
                try
                {
                    foreach (var sp in Resources.FindObjectsOfTypeAll<Sprite>())
                    {
                        if (sp == null || string.IsNullOrEmpty(sp.name)) continue;
                        if (!_sprites.TryGetValue(sp.name, out var have) || have == null || sp.rect.width > have.rect.width) _sprites[sp.name] = sp;
                    }
                }
                catch (Exception ex) { Log.Warning($"[TheBucket] UI sprite scan: {ex.Message}"); }
            }
            return _sprites.TryGetValue(name, out var s) ? s : null;
        }

        // Ikona scrapu z gry (ta sama, co w menu gry); false, gdy jej brak
        public static bool ScrapIcon(object parent, float x, float y, float size)
        {
            var sp = GameSprite("scrap_icon");
            if (sp == null) return false;
            var ve = Box(parent, x, y, size, size, Clear);
            PickIgnore(ve);
            UIRuntime.SetBackgroundSprite(ve, sp);
            return true;
        }

        // Miniatura czesci z gry (sprite 512x512, kwadratowy, wiec bez ScaleMode, ktory wymagalby IMGUIModule)
        public static void Thumbnail(object ve, string itemId)
        {
            try
            {
                var sprite = Il2CppCMS.Core.GameInventory.Instance?.ThumbnailsProvider?.GetThumbnail(itemId);
                if (sprite != null) UIRuntime.SetBackgroundSprite(ve, sprite);
            }
            catch (Exception ex) { Log.Warning($"[TheBucket] UI thumbnail {itemId}: {ex.Message}"); }
        }
    }

    // ════════════════════════════════════════════════════════════════
    //  Czesci z ekwipunku gracza (wspolne dla scrapu i naprawy)
    // ════════════════════════════════════════════════════════════════
    internal class PartCard
    {
        public Il2CppCMS.Player.Containers.IBaseItem Raw;
        public Il2CppCMS.Player.Containers.Item Item;
        public ulong Uid;
        public string Id = "";
        public string Name = "";
        public float Condition = -1f;   // 0..100, tak jak pokazuje gra (ConditionToShow)
        public bool Junk;               // gra: stan ponizej GlobalData.JunkCondition (0.2)
        public int CatalogPrice;
    }

    internal static class PlayerParts
    {
        private static MelonLogger.Instance Log => Melon<TheBucketPlugin>.Logger;

        public static Il2CppCMS.Player.Inventory FindInventory()
        {
            try { return UnityEngine.Object.FindObjectOfType<Il2CppCMS.Player.Inventory>(true); }
            catch (Exception ex) { Log.Warning($"[TheBucket] Inventory lookup failed: {ex.Message}"); return null; }
        }

        // Zwykle czesci (Item) z ekwipunku gracza: bez grup, silnikow, narzedzi i tablic
        public static List<PartCard> Read()
        {
            var result = new List<PartCard>();
            var inv = FindInventory();
            if (inv == null) return result;
            try
            {
                if (!inv.ItemsManager.TryGetAllItems(Il2CppCMS.Items.StackSearchMode.NormalItemsOnly, out var list) || list == null) return result;
                foreach (var b in list)
                {
                    var it = b?.TryCast<Il2CppCMS.Player.Containers.Item>();
                    if (it == null) continue;
                    var card = new PartCard { Raw = b, Item = it, Uid = b.UID, Id = it.ID ?? "" };
                    try { card.Name = b.GetLocalizedName(); } catch { }
                    if (string.IsNullOrEmpty(card.Name)) card.Name = card.Id;
                    Refresh(card);
                    try { var prop = Il2CppCMS.Core.GameInventory.Instance?.GetItemProperty(card.Id); if (prop != null) card.CatalogPrice = prop.Price; } catch { }
                    result.Add(card);
                }
            }
            catch (Exception ex) { Log.Warning($"[TheBucket] Reading inventory failed: {ex.Message}"); }
            return result;
        }

        // Stan i zlom od nowa z przedmiotu gry (po naprawie / porazce)
        public static void Refresh(PartCard card)
        {
            try { float c = card.Item.ConditionToShow; card.Condition = c <= 1.01f ? c * 100f : c; } catch { }
            try { card.Junk = card.Item.IsJunk; } catch { }
        }

        // Sztuka nadal w ekwipunku (mogla zniknac od otwarcia panelu)
        public static Il2CppCMS.Player.Containers.IBaseItem FindLive(Il2CppCMS.Player.Inventory inv, PartCard card)
        {
            try { return inv != null && inv.TryFindItem(card.Raw.UID, card.Raw.StackUID, out var live) ? live : null; }
            catch { return null; }
        }

        public static int GetScraps()
        {
            try { return Il2CppCMS.Shared.SharedGameDataManager.GetScraps(); } catch { return 0; }
        }

        // XP gry (PlayerData.AddPlayerExp) z mnoznikiem perka Garage Manager. Zwraca przyznane XP.
        public static int GiveXp(int xp, string reason)
        {
            xp = Mathf.RoundToInt(xp * Perks.XpMult);
            if (xp <= 0) return 0;
            try { Il2CppCMS.Player.PlayerData.AddPlayerExp(xp, false); return xp; }
            catch (Exception ex) { Log.Warning($"[TheBucket] AddPlayerExp({xp}) for {reason} failed: {ex.Message}"); return 0; }
        }
    }

    // ════════════════════════════════════════════════════════════════
    //  Siatka kart w stylu GarageOS: strony, zaznaczanie, linia informacji
    // ════════════════════════════════════════════════════════════════
    internal class PartGrid
    {
        private readonly UIPanel _panel;
        private readonly object _ve;
        private readonly int _cols, _rows;
        private readonly float _w, _cardW, _cardH;
        private const float Gap = 8f, Thumb = 96f;

        public Func<PartCard, (string Text, Color Color)> InfoLine = c => ("", Ui.TextDim);
        public Func<PartCard, bool> CanSelect = c => true;
        public Func<PartCard, bool> Filter = c => true;
        public Action<PartCard> OnBlockedClick;
        public Action OnChanged;
        public string EmptyText = "Your inventory has no parts. Carry parts in your inventory to use them here.";
        public string NoMatchText = "No parts match this filter.";

        public List<PartCard> All { get; private set; } = new();
        public List<PartCard> Visible { get; private set; } = new();
        public readonly HashSet<PartCard> Selected = new();
        public int Page { get; private set; }
        public int PageSize => _cols * _rows;
        public int PageCount => Mathf.Max(1, Mathf.CeilToInt(Visible.Count / (float)PageSize));
        public object Root => _ve;

        private readonly Dictionary<PartCard, object> _overlays = new();

        public PartGrid(UIPanel panel, object parent, float x, float y, float w, int cols, int rows, float cardW, float cardH)
        {
            _panel = panel; _cols = cols; _rows = rows; _w = w; _cardW = cardW; _cardH = cardH;
            _ve = Ui.Box(parent, x, y, w, rows * (cardH + Gap), Ui.Clear);
        }

        // Nowa lista kart; zaznaczenie przezywa po UID sztuki
        public void SetCards(List<PartCard> cards)
        {
            var keep = new HashSet<ulong>(Selected.Select(c => c.Uid));
            All = cards ?? new List<PartCard>();
            Selected.Clear();
            foreach (var c in All) if (keep.Contains(c.Uid) && CanSelect(c)) Selected.Add(c);
            Refilter();
        }

        public void Refilter()
        {
            Visible = All.Where(Filter).ToList();
            Selected.RemoveWhere(c => !Visible.Contains(c));
            Page = Mathf.Clamp(Page, 0, PageCount - 1);
            Rebuild();
        }

        public void GoPage(int p)
        {
            p = Mathf.Clamp(p, 0, PageCount - 1);
            if (p == Page) return;
            Page = p;
            Rebuild();
        }

        public void ResetPage() => Page = 0;

        public void SelectWhere(Func<PartCard, bool> pred)
        {
            foreach (var c in Visible) if (CanSelect(c) && pred(c)) Selected.Add(c);
            RefreshSelection();
        }

        public void Unselect()
        {
            Selected.Clear();
            RefreshSelection();
        }

        public void Rebuild()
        {
            Ui.ClearChildren(_ve);
            _overlays.Clear();
            if (Visible.Count == 0)
            {
                Ui.Label(_panel, _ve, All.Count == 0 ? EmptyText : NoMatchText, 20f, 10f, _w - 40f, 60f, 14, Ui.TextDim, wrap: true, align: TextAnchor.UpperLeft);
                OnChanged?.Invoke();
                return;
            }
            float gridW = _cols * _cardW + (_cols - 1) * Gap;
            float startX = (_w - gridW) / 2f;
            int first = Page * PageSize;
            for (int i = 0; i < PageSize && first + i < Visible.Count; i++)
                BuildCard(Visible[first + i], startX + (i % _cols) * (_cardW + Gap), (i / _cols) * (_cardH + Gap));
            OnChanged?.Invoke();
        }

        // Zmiana zaznaczenia bez przebudowy kart
        public void RefreshSelection()
        {
            foreach (var kv in _overlays) Ui.Show(kv.Value, Selected.Contains(kv.Key));
            OnChanged?.Invoke();
        }

        private void Toggle(PartCard card)
        {
            if (!CanSelect(card)) { OnBlockedClick?.Invoke(card); return; }
            if (!Selected.Remove(card)) Selected.Add(card);
            RefreshSelection();
        }

        // Karta: tlo (zlom czerwony), miniatura, nazwa, linia informacji, pasek i procent stanu, nakladka zaznaczenia
        private void BuildCard(PartCard card, float x, float y)
        {
            float W = _cardW, H = _cardH;
            Color bg = card.Junk ? Ui.JunkBg : Ui.Surface;
            Color hover = card.Junk ? Ui.JunkBgHover : Ui.SurfaceHover;
            var c = Ui.Box(_ve, x, y, W, H, bg, card.Junk ? Ui.JunkBorder : Ui.Border, 6f);
            S.Overflow(UIRuntime.GetStyle(c), "Hidden");
            var ptr = UIRuntime.GetPtr(c);
            _panel.WireHover(ptr, bg, hover, Ui.SurfacePress);
            _panel.WireClick(ptr, () => Toggle(card));

            var thumb = Ui.Box(c, (W - Thumb) / 2f, 6f, Thumb, Thumb, Ui.Clear);
            Ui.PickIgnore(thumb);
            Ui.Thumbnail(thumb, card.Id);

            var name = Ui.Label(_panel, c, card.Name, 8f, Thumb + 8f, W - 16f, 34f, 12, card.Junk ? Ui.JunkText : Ui.Text, wrap: true, align: TextAnchor.UpperLeft);
            Ui.PickIgnore(Ui.VE(name));

            var (info, infoColor) = InfoLine(card);
            var rl = Ui.Label(_panel, c, info, 8f, H - 34f, W - 16f, 16f, 11, infoColor, bold: true);
            Ui.PickIgnore(Ui.VE(rl));

            float cond = card.Condition;
            var track = Ui.Box(c, 8f, H - 13f, W - 58f, 6f, new Color(0f, 0f, 0f, 0.45f), null, 3f);
            Ui.PickIgnore(track);
            if (cond >= 0f) Ui.PickIgnore(Ui.Box(track, 0f, 0f, (W - 58f) * Mathf.Clamp01(cond / 100f), 6f, Ui.ConditionColor(cond), null, 3f));
            var pct = Ui.Label(_panel, c, cond >= 0f ? $"{Mathf.RoundToInt(cond)}%" : "-", W - 48f, H - 21f, 40f, 20f, 12, cond >= 0f ? Ui.ConditionColor(cond) : Ui.TextDim, bold: true, align: TextAnchor.MiddleRight);
            Ui.PickIgnore(Ui.VE(pct));

            var ov = Ui.Box(c, 0f, 0f, W, H, new Color(Ui.Accent.r, Ui.Accent.g, Ui.Accent.b, 0.12f), Ui.Accent, 6f);
            S.BorderWidth(UIRuntime.GetStyle(ov), 2f);
            Ui.PickIgnore(ov);
            Ui.Show(ov, Selected.Contains(card));
            _overlays[card] = ov;
        }
    }
}
