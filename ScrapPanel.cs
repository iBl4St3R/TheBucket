// ScrapPanel.cs
using CMS2026UITKFramework;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TheBucket
{
    // ════════════════════════════════════════════════════════════════
    //  SCRAP PANEL (Docs/Design/scrap.md): E na Scrap_Table_1
    // ════════════════════════════════════════════════════════════════
    internal class ScrapPanel
    {
        private const string ID = "Scrap Salvage";
        private const float ConfirmSeconds = 5f;
        private const float ConfirmLockSeconds = 1f; // CONFIRM nie reaguje przez chwile po uzbrojeniu: podwojny klik SCRAP nie scrapuje dobrych czesci (bug 2026-12-17)
        private const int XpPerPart = 2, XpPerScrap = 1; // scrapu jest 2x wiecej niz przed 2026-11-28, wiec XP za scrap o polowe nizsze

        private const float W = 980f, H = 660f, GridX = 20f, GridY = 50f;
        private const int Cols = 6, Rows = 3;
        private const float CardW = 150f, CardH = 172f;
        private const float FooterY = GridY + Rows * (CardH + 8f) + 4f;

        private enum Filter { All, Junk, Good }

        private UIPanel _panel;
        private PartGrid _grid;
        private UILabelHandle _scrapLbl, _hintLbl, _statusLbl, _pageLbl;
        private IntPtr _scrapBtn;
        private readonly Dictionary<Filter, IntPtr> _filterBtns = new();
        private bool _isVisible;
        private Filter _filter = Filter.All;
        private float _armTimer;        // > 0: SCRAP uzbrojony, drugi klik wykonuje
        private string _notice;
        private readonly System.Random _rng = new();

        public bool IsVisible => _isVisible;

        private static MelonLogger.Instance Log => Melon<TheBucketPlugin>.Logger;

        public void Build()
        {
            _panel = Ui.CreatePanel(ID, W, H, Close, out var win);
            if (_panel == null) return;

            float sx = Ui.ScrapIcon(win, GridX, 9f, 30f) ? GridX + 36f : GridX;
            _scrapLbl = Ui.Label(_panel, win, "Scrap: 0", sx, 10f, 200f, 28f, 18, Ui.ScrapColor, bold: true);
            _hintLbl = Ui.Label(_panel, win, "", 250f, 10f, 420f, 28f, 12, Ui.TextDim, wrap: true);
            float fx = W - GridX - 3 * 90f - 2 * 6f;
            foreach (var f in new[] { Filter.All, Filter.Junk, Filter.Good })
            {
                var ff = f;
                _filterBtns[f] = Ui.Button(_panel, win, f.ToString(), fx, 8f, 90f, 30f, () => SetFilter(ff), false, hover: false);
                fx += 96f;
            }

            _grid = new PartGrid(_panel, win, 0f, GridY, W, Cols, Rows, CardW, CardH)
            {
                InfoLine = c => c.Junk
                    ? ($"{RewardFor(c)} scrap", Ui.ScrapColor)
                    : ($"{RewardFor(c)} scrap", Ui.ScrapColor),
                Filter = c => _filter == Filter.All || (_filter == Filter.Junk) == c.Junk,
                EmptyText = "Your inventory has no parts to scrap. Carry parts in your inventory to scrap them here.",
                OnChanged = () => { Disarm(); UpdateFooter(); },
            };

            float y = FooterY;
            Ui.Button(_panel, win, "< Prev", GridX, y, 76f, 32f, () => _grid.GoPage(_grid.Page - 1), false);
            _pageLbl = Ui.Label(_panel, win, "Page 1 / 1", GridX + 82f, y, 96f, 32f, 13, Ui.TextDim, align: TextAnchor.MiddleCenter);
            Ui.Button(_panel, win, "Next >", GridX + 184f, y, 76f, 32f, () => _grid.GoPage(_grid.Page + 1), false);
            _statusLbl = Ui.Label(_panel, win, "", GridX + 270f, y, 270f, 32f, 12, Ui.Text, wrap: true);
            // Od prawej: SCRAP 100, Unselect 84, Select junk 92, Select all 88, odstep 6
            float bx = W - GridX - 100f;
            _scrapBtn = Ui.Button(_panel, win, "SCRAP", bx, y, 100f, 32f, OnScrapClick, true, hover: false);
            bx -= 6f + 84f;
            Ui.Button(_panel, win, "Unselect", bx, y, 84f, 32f, () => { _notice = null; _grid.Unselect(); }, false);
            bx -= 6f + 92f;
            Ui.Button(_panel, win, "Select junk", bx, y, 92f, 32f, SelectJunk, false);
            bx -= 6f + 88f;
            Ui.Button(_panel, win, "Select all", bx, y, 88f, 32f, () => { _notice = null; _grid.SelectWhere(c => true); }, false);

            _isVisible = false;
        }

        public void Open()
        {
            if (_panel == null) return;
            Perks.EnsureLoaded();
            _notice = null;
            _grid.Unselect();
            _grid.ResetPage();
            _hintLbl.SetText("Every part gives scrap. Good parts give more, junk is the safe choice. Scrapping gives XP.");
            Reload();
            _isVisible = true;
            _panel.SetVisible(true);
            Log.Msg($"[TheBucket] Scrap panel opened: {_grid.All.Count} part(s) in inventory, scrap {PlayerParts.GetScraps()}");
        }

        public void Close()
        {
            _isVisible = false;
            Disarm();
            _panel?.SetVisible(false);
        }

        public void Tick(float dt)
        {
            if (_armTimer <= 0f) return;
            _armTimer -= dt;
            if (_armTimer <= 0f) { Disarm(); UpdateFooter(); }
        }

        private void Reload()
        {
            // Zlom najpierw, potem od najgorszego stanu; sztuki tej samej czesci obok siebie
            var cards = PlayerParts.Read().OrderByDescending(c => c.Junk).ThenBy(c => c.Condition).ThenBy(c => c.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
            _grid.SetCards(cards);
            foreach (var kv in _filterBtns) Ui.SetButtonBg(kv.Value, kv.Key == _filter ? Ui.AccentDark : Ui.SurfaceRaised);
        }

        // Wzor gry (ScrapRepairMiniGameHelper.GetScrapFromItem) razy mnoznik moda (2026-11-28: zlom x2 i zawsze, dobre czesci x2), po perkach; co najmniej 1
        private const float JunkScrapMult = 2f, GoodScrapMult = 2f;

        private static int RewardFor(PartCard c)
        {
            int baseValue;
            try { baseValue = Il2CppCMS.Core.MiniGames.ScrapRepairMiniGameHelper.GetScrapFromItem(c.Item, !c.Junk); }
            catch (Exception ex) { Log.Warning($"[TheBucket] Scrap: GetScrapFromItem({c.Id}) failed: {ex.Message}"); baseValue = 1; }
            float mult = c.Junk ? JunkScrapMult * Perks.JunkScrapMult : GoodScrapMult * Perks.GoodScrapMult;
            return Math.Max(1, Mathf.CeilToInt(baseValue * mult));
        }

        private void SetFilter(Filter f)
        {
            _filter = f;
            _grid.ResetPage();
            foreach (var kv in _filterBtns) Ui.SetButtonBg(kv.Value, kv.Key == _filter ? Ui.AccentDark : Ui.SurfaceRaised);
            _grid.Refilter();
        }

        // Zastepuje zaznaczenie samym zlomem (wczesniej dokladalo do "Select all" i scrapowalo wszystko, bug 2026-12-17)
        private void SelectJunk()
        {
            _notice = _grid.Visible.Any(c => c.Junk) ? null : "No junk parts here";
            _grid.Selected.Clear();
            _grid.SelectWhere(c => c.Junk);
        }

        private void UpdateFooter()
        {
            if (_statusLbl == null) return;
            _scrapLbl?.SetText($"Scrap: {PlayerParts.GetScraps()}");
            _pageLbl?.SetText($"Page {_grid.Page + 1} / {_grid.PageCount}");
            var sel = _grid.Selected;
            if (_armTimer > 0f)
            {
                _statusLbl.SetText($"{sel.Count(c => !c.Junk)} good part(s) selected. Click CONFIRM to scrap them.");
                _statusLbl.SetColor(Ui.Warning);
                return;
            }
            if (_notice != null) { _statusLbl.SetText(_notice); _statusLbl.SetColor(Ui.Text); return; }
            if (sel.Count == 0) { _statusLbl.SetText($"{_grid.Visible.Count} part(s). Click parts to select them."); _statusLbl.SetColor(Ui.TextDim); return; }
            _statusLbl.SetText($"{sel.Count} selected: {sel.Sum(RewardFor)} scrap");
            _statusLbl.SetColor(Ui.Text);
        }

        private void OnScrapClick()
        {
            if (_grid.Selected.Count == 0) { _notice = "Select parts to scrap first"; UpdateFooter(); return; }
            bool hasGood = _grid.Selected.Any(c => !c.Junk);
            if (hasGood && _armTimer > ConfirmSeconds - ConfirmLockSeconds) return; // swiezo uzbrojony: drugi klik podwojnego klikniecia
            if (hasGood && _armTimer <= 0f)
            {
                _armTimer = ConfirmSeconds;
                Ui.SetButtonText(_scrapBtn, "CONFIRM");
                Ui.SetButtonBg(_scrapBtn, Ui.Danger);
                UpdateFooter();
                return;
            }
            var targets = _grid.Selected.ToList();
            Disarm();
            DoScrap(targets, hasGood);
        }

        // goodConfirmed = gracz potwierdzil dobre czesci; bez tego dobra sztuka (tez zlom, ktory w miedzyczasie przestal nim byc) zostaje
        private void DoScrap(List<PartCard> targets, bool goodConfirmed)
        {
            var inv = PlayerParts.FindInventory();
            if (inv == null) { _notice = "Inventory not found"; UpdateFooter(); return; }

            int before = PlayerParts.GetScraps();
            int done = 0, junkDone = 0, doubled = 0, total = 0, missing = 0, kept = 0;
            foreach (var card in targets)
            {
                try
                {
                    var live = PlayerParts.FindLive(inv, card);
                    if (live == null) { missing++; continue; }
                    bool liveJunk = live.TryCast<Il2CppCMS.Player.Containers.Item>()?.IsJunk ?? card.Junk;
                    if (!goodConfirmed && (!card.Junk || !liveJunk)) { kept++; continue; }
                    int reward = RewardFor(card);
                    if (card.Junk)
                    {
                        junkDone++;
                        // Junk Whisperer: zlom moze dac podwojnie (zlom daje scrap zawsze, 2026-11-28)
                        if (_rng.NextDouble() < Perks.JunkDoubleChance) { reward *= 2; doubled++; }
                    }
                    inv.Delete(live);
                    total += reward;
                    done++;
                }
                catch (Exception ex) { Log.Warning($"[TheBucket] Scrap: {card.Id} failed: {ex.Message}"); }
            }

            if (total > 0)
            {
                try { Il2CppCMS.Shared.SharedGameDataManager.AddScraps(total); }
                catch (Exception ex) { Log.Warning($"[TheBucket] Scrap: AddScraps({total}) failed: {ex.Message}"); }
            }
            int xp = PlayerParts.GiveXp(done * XpPerPart + total * XpPerScrap, "scrap");
            Log.Msg($"[TheBucket] Scrap: {done} part(s) scrapped (junk {junkDone}, good {done - junkDone}, doubled {doubled}), +{total} scrap, before {before}, after {PlayerParts.GetScraps()}, missing {missing}, kept {kept}, +{xp} XP");

            string msg = done == 0 ? "Nothing was scrapped." : $"Scrapped {done} part(s): +{total} scrap, +{xp} XP.";
            if (doubled > 0) msg += $" {doubled} junk part(s) gave double.";
            if (kept > 0) msg += $" {kept} part(s) are not junk and were kept.";
            GameUI.Popup($"<color=#8cccff>{msg}</color>");
            _grid.Unselect();
            Reload();
            _notice = msg;
            UpdateFooter();
        }

        private void Disarm()
        {
            if (_armTimer <= 0f) return;
            _armTimer = 0f;
            Ui.SetButtonText(_scrapBtn, "SCRAP");
            Ui.SetButtonBg(_scrapBtn, Ui.AccentDark);
        }
    }
}
