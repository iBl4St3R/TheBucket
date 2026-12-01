// RepairPanel.cs
using CMS2026UITKFramework;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TheBucket
{
    // ════════════════════════════════════════════════════════════════
    //  REPAIR TABLE (Docs/Design/repair.md): E na Repair_Table_1.
    //  Quick repair i Tune-up naprawiaja tak samo (ten sam koszt i szansa z perkow);
    //  XP daje tylko Tune-up (minigra), wg trafien.
    // ════════════════════════════════════════════════════════════════
    internal class RepairPanel
    {
        private const string ID = "Repair Table";

        // Zasady naprawy
        private const int BaseChance = 50;
        private const byte RepairedCondition = 255;
        private const float JunkAfterFail = 0.10f, SafetyNetCondition = 0.25f;

        // XP minigry: za udana naprawe baza + trafienia (+ Flawless), x seria; za porazke polowa XP z trafien
        private const int XpRepair = 5, XpPerPerfect = 3, XpPerGood = 1, XpFlawless = 10;
        // Trafienia podnosza szanse naprawy (uzytkownik 2026-11-28, po zrzucie ss1: 3x srodek i porazka bylo niezrozumiale)
        // Losowy bonus za trafienie (uzytkownik 2026-11-28): PERFECT 5..15%, GOOD 1..5%
        private const int PerfectMin = 5, PerfectMax = 15, GoodMin = 1, GoodMax = 5;

        // Minigra
        private const float ZoneBase = 0.20f, PerfectShare = 0.30f, NeedleBase = 0.8f, SpeedUpPerHit = 0.10f;
        private const float RollSeconds = 0.6f, HitDebounce = 0.08f, ResultKeyDelay = 0.5f;

        // Uklad
        private const float W = 980f, H = 660f, GridX = 20f, ViewY = 50f;
        private const int Cols = 6, Rows = 3;
        private const float CardW = 150f, CardH = 172f;
        private const float FooterY = Rows * (CardH + 8f) + 4f; // wzgledem widoku
        private const float ViewH = H - Ui.TitleH - ViewY;
        private const float BarX = 60f, BarY = 170f, BarW = W - 120f, BarH = 40f;

        private enum Tab { Repair, Perks, Options }
        private enum Phase { Idle, Aiming, Rolling, Result }

        private static MelonLogger.Instance Log => Melon<TheBucketPlugin>.Logger;

        private UIPanel _panel;
        private bool _isVisible;
        private IntPtr _tabRepairBtn, _tabPerksBtn;
        private UILabelHandle _scrapLbl, _levelLbl;
        private object _repairView, _perksView, _gameView, _optionsView;
        private object _optionsList;
        private UILabelHandle _optionsNoticeLbl, _helpRuleLbl;

        // Repair
        private PartGrid _grid;
        private UILabelHandle _statusLbl, _pageLbl;
        private string _notice;
        private readonly System.Random _rng = new();
        private int _streak;

        // Perks
        private UILabelHandle _perksInfoLbl, _perksNoticeLbl;
        private object _perksList;

        // Minigra
        private Phase _phase = Phase.Idle;
        private readonly List<PartCard> _queue = new();
        private int _qIndex;
        private PartCard _cur;
        private int _curCost, _curChance, _hitsTotal, _hitsDone, _perfects, _goods, _misses, _bonusChance;
        private bool _secondChanceUsed;
        private float _needle, _dir = 1f, _speed, _zoneCenter, _zoneW, _perfW, _timer, _lastHit;
        private int _runRepaired, _runFailed, _runXp;
        private object _bar, _zoneVE, _perfVE, _needleVE, _thumbVE;
        private UILabelHandle _gTitleLbl, _gHitsLbl, _gChanceLbl, _gXpLbl, _gFeedbackLbl, _gStreakLbl, _gCostLbl, _gRunLbl;
        private IntPtr _hitBtn, _cancelBtn, _backBtn, _nextBtn;
        private bool _runOver;        // wynik ostatniej czesci albo przerwanie: zostaje tylko GO BACK
        private float _resultAt;      // od kiedy widac wynik (Spacja przechodzi dalej dopiero po chwili)

        public bool IsVisible => _isVisible;

        // ── Budowa ────────────────────────────────────────────────────────

        public void Build()
        {
            _panel = Ui.CreatePanel(ID, W, H, Close, out var win);
            if (_panel == null) return;

            _tabRepairBtn = Ui.Button(_panel, win, "Repair", GridX, 8f, 100f, 30f, () => SwitchTab(Tab.Repair), false, hover: false);
            _tabPerksBtn = Ui.Button(_panel, win, "Perks", GridX + 106f, 8f, 100f, 30f, () => SwitchTab(Tab.Perks), false, hover: false);
            float sx = Ui.ScrapIcon(win, GridX + 230f, 8f, 30f) ? GridX + 266f : GridX + 230f;
            _scrapLbl = Ui.Label(_panel, win, "Scrap: 0", sx, 8f, 200f, 30f, 18, Ui.ScrapColor, bold: true);
            _levelLbl = Ui.Label(_panel, win, "", W - GridX - 420f, 8f, 420f, 30f, 13, Ui.TextDim, align: TextAnchor.MiddleRight);

            _repairView = Ui.Box(win, 0f, ViewY, W, ViewH, Ui.Clear);
            _perksView = Ui.Box(win, 0f, ViewY, W, ViewH, Ui.Clear);
            _gameView = Ui.Box(win, 0f, ViewY, W, ViewH, Ui.Clear);
            _optionsView = Ui.Box(win, 0f, ViewY, W, ViewH, Ui.Clear);
            BuildRepairView();
            BuildPerksView();
            BuildGameView();
            BuildOptionsView();
            Ui.Show(_perksView, false);
            Ui.Show(_gameView, false);
            Ui.Show(_optionsView, false);
            _isVisible = false;
        }

        private void BuildRepairView()
        {
            var v = _repairView;
            _grid = new PartGrid(_panel, v, 0f, 0f, W, Cols, Rows, CardW, CardH)
            {
                InfoLine = c => c.Junk ? ("Junk: scrap only", Ui.JunkText) : c.Condition >= 99.5f ? ("Perfect condition", Ui.TextDim) : AtLimit(c) ? ($"At repair limit ({RepairLimit.MinPercent}%+)", Ui.TextDim) : ($"{RepairCost(c)} scrap, from {Chance(c)}%", Ui.ScrapColor),
                CanSelect = c => !c.Junk && !AtLimit(c),
                OnBlockedClick = c => { _notice = c.Junk ? "Junk parts cannot be repaired. Scrap them on the Scrap Salvage machine." : c.Condition >= 99.5f ? "This part is already in perfect condition." : $"This part is already at the repair limit ({RepairLimit.MinPercent}% or more). Change it in Perks, Options."; UpdateFooter(); },
                EmptyText = "Your inventory has no parts. Carry parts in your inventory to repair them here.",
                OnChanged = UpdateFooter,
            };

            float y = FooterY;
            Ui.Button(_panel, v, "< Prev", GridX, y, 76f, 32f, () => _grid.GoPage(_grid.Page - 1), false);
            _pageLbl = Ui.Label(_panel, v, "Page 1 / 1", GridX + 82f, y, 96f, 32f, 13, Ui.TextDim, align: TextAnchor.MiddleCenter);
            Ui.Button(_panel, v, "Next >", GridX + 184f, y, 76f, 32f, () => _grid.GoPage(_grid.Page + 1), false);
            _statusLbl = Ui.Label(_panel, v, "", GridX + 270f, y, 250f, 32f, 12, Ui.Text, wrap: true);
            // Od prawej: TUNE-UP 100, QUICK REPAIR 110, Unselect 84, Select all 88, odstep 6
            float bx = W - GridX - 100f;
            Ui.Button(_panel, v, "TUNE-UP", bx, y, 100f, 32f, StartTuneUp, true);
            bx -= 6f + 110f;
            Ui.Button(_panel, v, "QUICK REPAIR", bx, y, 110f, 32f, QuickRepair, false);
            bx -= 6f + 84f;
            Ui.Button(_panel, v, "Unselect", bx, y, 84f, 32f, () => { _notice = null; _grid.Unselect(); }, false);
            bx -= 6f + 88f;
            Ui.Button(_panel, v, "Select all", bx, y, 88f, 32f, () => { _notice = null; _grid.SelectWhere(c => true); }, false);
        }

        private void BuildPerksView()
        {
            var v = _perksView;
            _perksInfoLbl = Ui.Label(_panel, v, "", GridX, 0f, W - 2f * GridX, 24f, 13, Ui.Text);
            _perksList = Ui.Box(v, 0f, 28f, W, 480f, Ui.Clear);
            _perksNoticeLbl = Ui.Label(_panel, v, "", GridX, FooterY, W - 2f * GridX - 246f, 32f, 12, Ui.TextDim, wrap: true);
            // Maly przycisk opcji obok resetu perkow (uzytkownik 2026-11-30)
            Ui.Button(_panel, v, "Options", W - GridX - 130f - 6f - 90f, FooterY, 90f, 32f, () => SwitchTab(Tab.Options), false);
            Ui.Button(_panel, v, "Reset perks", W - GridX - 130f, FooterY, 130f, 32f, () => { Perks.ResetAll(); _perksNoticeLbl.SetText("All perk points returned."); RebuildPerks(); UpdateHeader(); }, false);
        }

        private void BuildOptionsView()
        {
            var v = _optionsView;
            Ui.Label(_panel, v, "REPAIR LIMIT", GridX, 0f, W - 2f * GridX, 24f, 14, Ui.Text, bold: true);
            Ui.Label(_panel, v, "The highest condition the Repair Table can bring a part to. A successful repair rolls a condition in the chosen range and never lowers a part. Saved for all games.", GridX, 26f, W - 2f * GridX, 40f, 12, Ui.TextDim, wrap: true);
            _optionsList = Ui.Box(v, 0f, 74f, W, 300f, Ui.Clear);
            _optionsNoticeLbl = Ui.Label(_panel, v, "", GridX, FooterY, W - 2f * GridX - 150f, 32f, 12, Ui.TextDim, wrap: true);
            Ui.Button(_panel, v, "< Perks", W - GridX - 130f, FooterY, 130f, 32f, () => SwitchTab(Tab.Perks), false);
        }

        private void RebuildOptions()
        {
            Ui.ClearChildren(_optionsList);
            const float BoxW = 440f, BoxH = 56f, Gap = 8f;
            float x = GridX;
            var cur = RepairLimit.Current;
            for (int i = 0; i < RepairLimit.All.Length; i++)
            {
                var l = RepairLimit.All[i];
                bool on = l == cur;
                Color bg = on ? Ui.AccentDark : Ui.SurfaceRaised;
                var box = Ui.Box(_optionsList, x, i * (BoxH + Gap), BoxW, BoxH, bg, on ? Ui.Accent : Ui.Border, 6f);
                var ptr = UIRuntime.GetPtr(box);
                if (!on) _panel.WireHover(ptr, bg, Ui.SurfaceHover, Ui.SurfacePress);
                _panel.WireClick(ptr, () => OnLimitClick(l));
                string title = l == RepairLimitLevel.Full ? "100%  (default)" : $"{RepairLimit.Name(l)}:  {RepairLimit.Range(l)}";
                string desc = l == RepairLimitLevel.Full ? "Repaired parts are like new." : $"Repaired parts end up between {RepairLimit.Range(l)}.";
                Ui.PickIgnore(Ui.VE(Ui.Label(_panel, box, title, 12f, 4f, BoxW - 110f, 24f, 14, Ui.Text, bold: true)));
                Ui.PickIgnore(Ui.VE(Ui.Label(_panel, box, on ? "Selected" : "Select", BoxW - 104f, 4f, 92f, 24f, 11, on ? Ui.Accent : Ui.TextDim, bold: true, align: TextAnchor.MiddleRight)));
                Ui.PickIgnore(Ui.VE(Ui.Label(_panel, box, desc, 12f, 28f, BoxW - 24f, 22f, 11, Ui.TextDim)));
            }
        }

        private void OnLimitClick(RepairLimitLevel l)
        {
            RepairLimit.Current = l;
            _optionsNoticeLbl.SetText($"Repair limit: {RepairLimit.Name(l)} ({RepairLimit.Range(l)}).");
            UpdateHelpRule();
            RebuildOptions();
        }

        private void UpdateHelpRule()
        {
            _helpRuleLbl?.SetText($"After the last hit the repair is rolled with the chance shown on the right. All PERFECT = guaranteed repair. Repaired = {RepairLimit.Range(RepairLimit.Current)}, failed = junk.");
        }

        // Czesc na dolnej granicy limitu lub wyzej: naprawa moglaby nic nie dac, wiec jest zablokowana (uzytkownik 2026-11-30)
        private static bool AtLimit(PartCard c) => c.Condition >= RepairLimit.MinPercent - 0.5f;

        private void BuildGameView()
        {
            var v = _gameView;
            _gTitleLbl = Ui.Label(_panel, v, "", GridX, 0f, W - 2f * GridX, 30f, 18, Ui.Text, bold: true);
            _thumbVE = Ui.Box(v, GridX, 40f, 96f, 96f, Ui.Clear);
            Ui.PickIgnore(_thumbVE);
            _gCostLbl = Ui.Label(_panel, v, "", GridX + 110f, 44f, 440f, 22f, 13, Ui.ScrapColor);
            _gHitsLbl = Ui.Label(_panel, v, "", GridX + 110f, 70f, 440f, 22f, 13, Ui.TextDim);
            _gStreakLbl = Ui.Label(_panel, v, "", GridX + 110f, 96f, 440f, 22f, 13, Ui.Gold);
            _gChanceLbl = Ui.Label(_panel, v, "", W - GridX - 380f, 40f, 380f, 34f, 24, Ui.Text, bold: true, align: TextAnchor.MiddleRight);
            _gXpLbl = Ui.Label(_panel, v, "", W - GridX - 380f, 78f, 380f, 30f, 18, Ui.Gold, bold: true, align: TextAnchor.MiddleRight);
            _gFeedbackLbl = Ui.Label(_panel, v, "", 0f, 230f, W, 50f, 30, Ui.Text, bold: true, align: TextAnchor.MiddleCenter);

            _bar = Ui.Box(v, BarX, BarY, BarW, BarH, new Color(0.05f, 0.06f, 0.08f, 1f), Ui.Border, 6f);
            _zoneVE = Ui.Box(_bar, 0f, 0f, 10f, BarH, Ui.Warning, null, 4f);   // GOOD: pomaranczowe boki
            _perfVE = Ui.Box(_bar, 0f, 0f, 4f, BarH, Ui.Accent, null, 3f);    // PERFECT: zielony srodek
            _needleVE = Ui.Box(_bar, 0f, -8f, 6f, BarH + 16f, Color.white, null, 3f);
            foreach (var ve in new[] { _zoneVE, _perfVE, _needleVE }) Ui.PickIgnore(ve);
            _panel.WireClick(UIRuntime.GetPtr(_bar), Hit);

            _hitBtn = Ui.Button(_panel, v, "HIT  (Space)", (W - 240f) / 2f, 286f, 240f, 44f, Hit, true, fontSize: 16);
            // Instrukcja na stale pod paskiem: gracz musi wiedziec, co daje kazde trafienie
            var help = Ui.Box(v, GridX + 60f, 344f, W - 2f * GridX - 120f, 150f, Ui.Surface, Ui.Border, 6f);
            Ui.Label(_panel, help, "HOW TUNE-UP WORKS", 14f, 8f, 600f, 22f, 14, Ui.Text, bold: true);
            Ui.Label(_panel, help, "Press Space (or click the bar) when the white needle is over a colored zone. Worse parts need more hits (2 to 4).", 14f, 32f, W - 2f * GridX - 150f, 20f, 13, Ui.TextDim);
            Ui.Label(_panel, help, $"GREEN center = PERFECT: +{PerfectMin} to {PerfectMax}% repair chance (random), +{XpPerPerfect} XP", 14f, 56f, 700f, 20f, 13, Ui.Accent, bold: true);
            Ui.Label(_panel, help, $"ORANGE edge = GOOD: +{GoodMin} to {GoodMax}% repair chance (random), +{XpPerGood} XP", 14f, 78f, 700f, 20f, 13, Ui.Warning, bold: true);
            Ui.Label(_panel, help, "Anywhere else = MISS: nothing.", 14f, 100f, 700f, 20f, 13, Ui.Danger, bold: true);
            _helpRuleLbl = Ui.Label(_panel, help, "", 14f, 122f, W - 2f * GridX - 150f, 20f, 12, Ui.TextDim);
            UpdateHelpRule();
            _gRunLbl = Ui.Label(_panel, v, "", GridX, 500f, W - 2f * GridX, 26f, 14, Ui.Text, align: TextAnchor.MiddleCenter);
            // Stopka: w trakcie celowania Cancel; po wyniku czesc zostaje na ekranie do kliku (uzytkownik 2026-11-28: wynik znikal za szybko)
            _cancelBtn = Ui.Button(_panel, v, "Cancel", W - GridX - 140f, FooterY, 140f, 32f, () => FinishRun("Tune-up cancelled."), false);
            _nextBtn = Ui.Button(_panel, v, "NEXT PART", W - GridX - 140f, FooterY, 140f, 32f, Advance, true);
            _backBtn = Ui.Button(_panel, v, "GO BACK", W - GridX - 140f - 6f - 120f, FooterY, 120f, 32f, () => FinishRun(null), false);
        }

        // ── Otwieranie, zakladki ──────────────────────────────────────────

        public void Open()
        {
            if (_panel == null) return;
            Perks.EnsureLoaded();
            _notice = null;
            _grid.Unselect();
            _grid.ResetPage();
            Reload();
            SwitchTab(Tab.Repair);
            _isVisible = true;
            _panel.SetVisible(true);
            Log.Msg($"[TheBucket] Repair panel opened: {_grid.All.Count} part(s), scrap {PlayerParts.GetScraps()}, level {Perks.Level}, perks {Perks.Spent}/{Perks.TotalPoints}");
        }

        public void Close()
        {
            if (_phase != Phase.Idle) FinishRun("Tune-up cancelled.");
            _isVisible = false;
            _panel?.SetVisible(false);
        }

        private void SwitchTab(Tab t)
        {
            if (_phase != Phase.Idle) return; // w trakcie minigry zakladki nieaktywne
            Ui.Show(_repairView, t == Tab.Repair);
            Ui.Show(_perksView, t == Tab.Perks);
            Ui.Show(_optionsView, t == Tab.Options);
            Ui.Show(_gameView, false);
            Ui.SetButtonBg(_tabRepairBtn, t == Tab.Repair ? Ui.AccentDark : Ui.SurfaceRaised);
            Ui.SetButtonBg(_tabPerksBtn, t != Tab.Repair ? Ui.AccentDark : Ui.SurfaceRaised); // Options to podstrona Perks
            if (t == Tab.Perks) { _perksNoticeLbl.SetText(""); RebuildPerks(); }
            else if (t == Tab.Options) { _optionsNoticeLbl.SetText(""); RebuildOptions(); }
            else Reload(); // karty z aktualnymi kosztami i szansami po zmianie perkow
            UpdateHeader();
        }

        private void UpdateHeader()
        {
            _scrapLbl?.SetText($"Scrap: {PlayerParts.GetScraps()}");
            int free = Perks.FreePoints;
            int streak = Math.Min(_streak, Perks.MaxStreak);
            _levelLbl?.SetText($"Level {Perks.Level}   Perk points: {free} free" + (streak > 0 ? $"   Streak x{streak}" : ""));
            _levelLbl?.SetColor(free > 0 ? Ui.Gold : Ui.TextDim);
        }

        private void Reload()
        {
            var cards = PlayerParts.Read().OrderBy(c => c.Junk).ThenBy(c => c.Condition >= 99.5f).ThenBy(c => c.Condition).ThenBy(c => c.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
            _grid.SetCards(cards);
        }

        // ── Koszt i szansa (wspolne dla Quick repair i Tune-up) ──────────

        // Koszt rosnie z uszkodzeniem: koszt gry (GetCostToRepairItem) x brakujacy stan / 50%, po perkach, minimum 1
        private static int RepairCost(PartCard c)
        {
            int gameCost;
            try { gameCost = Il2CppCMS.Core.MiniGames.ScrapRepairMiniGameHelper.GetCostToRepairItem(c.Item); }
            catch { gameCost = 2; }
            // Brakujacy stan liczony do gornej granicy naprawy (nizszy limit = taniej)
            float missing = Mathf.Clamp(RepairLimit.MaxPercent - c.Condition, 0f, 100f);
            return Math.Max(1, Mathf.CeilToInt(Math.Max(1, gameCost) * missing / 50f * Perks.RepairCostMult));
        }

        private static int Chance(PartCard c) => Mathf.Clamp(BaseChance + Perks.ChanceBonus(c.Condition), 5, 100);

        private static int HitsFor(PartCard c)
        {
            int n = c.Condition < 30f ? 4 : c.Condition < 60f ? 3 : 2;
            if (Perks.FewerHits) n--;
            return Math.Max(1, n);
        }

        // Drozsze czesci: wezsze strefy i szybsza wskazowka
        private static void Difficulty(PartCard c, out float widthMult, out float speedMult)
        {
            if (c.CatalogPrice >= 500) { widthMult = 0.7f; speedMult = 1.2f; }
            else if (c.CatalogPrice >= 150) { widthMult = 0.85f; speedMult = 1.1f; }
            else { widthMult = 1f; speedMult = 1f; }
        }

        private void UpdateFooter()
        {
            if (_statusLbl == null) return;
            UpdateHeader();
            _pageLbl?.SetText($"Page {_grid.Page + 1} / {_grid.PageCount}");
            if (_notice != null) { _statusLbl.SetText(_notice); _statusLbl.SetColor(Ui.Text); return; }
            var sel = _grid.Selected;
            if (sel.Count == 0) { _statusLbl.SetText("Quick repair: starting chance, no XP. Tune-up: hits raise the chance and give XP."); _statusLbl.SetColor(Ui.TextDim); return; }
            int cost = sel.Sum(RepairCost);
            int have = PlayerParts.GetScraps();
            _statusLbl.SetText($"{sel.Count} selected: {cost} scrap (you have {have})");
            _statusLbl.SetColor(cost > have ? Ui.Danger : Ui.Text);
        }

        // ── Wynik naprawy (wspolny dla Quick i Tune-up) ──────────────────

        // Pobiera scrap, rzuca szansa (z Second Opinion drugi rzut) i zmienia stan czesci. Null = naprawa sie nie odbyla.
        private bool? Resolve(PartCard c, int cost, int chance, string mode, out string outcome)
        {
            outcome = "";
            var inv = PlayerParts.FindInventory();
            if (PlayerParts.FindLive(inv, c) == null) { outcome = "part is gone"; return null; }
            int have = PlayerParts.GetScraps();
            if (have < cost) { outcome = "not enough scrap"; return null; }

            // Garage Manager: szansa, ze naprawa nic nie kosztuje (rzut przed platnoscia)
            bool free = Perks.FreeRepairChance > 0f && _rng.NextDouble() < Perks.FreeRepairChance;
            if (free) cost = 0;
            else
            {
                try { Il2CppCMS.Shared.SharedGameDataManager.AddScraps(-cost); }
                catch (Exception ex) { Log.Warning($"[TheBucket] Repair: AddScraps(-{cost}) failed: {ex.Message}"); outcome = "payment failed"; return null; }
            }

            bool ok = _rng.Next(100) < chance;
            bool reroll = false;
            if (!ok && Perks.SecondOpinion) { reroll = true; ok = _rng.Next(100) < chance; }
            float before = c.Condition;
            if (ok)
            {
                // Stan z przedzialu limitu (Options), nigdy nizej niz byl.
                // Karoseria: gra pokazuje min(Condition, 1 - Dent/255), wiec ustawiamy tez wgniecenie.
                int target = RepairLimit.Roll(_rng);
                if (target > before)
                {
                    float t = target / 100f;
                    c.Item.Condition = target >= 100 ? RepairedCondition : (byte)Mathf.RoundToInt(255f * t);
                    c.Item.Dent = (byte)Math.Min((int)c.Item.Dent, Mathf.RoundToInt(255f * (1f - t)));
                }
                outcome = (reroll ? "repaired on Second Opinion" : "repaired") + (target < 100 ? $", limit {RepairLimit.Name(RepairLimit.Current)} rolled {target}%" : "");
            }
            else
            {
                int refund = Perks.FailRefund > 0f ? Mathf.CeilToInt(cost * Perks.FailRefund) : 0;
                if (refund > 0) { try { Il2CppCMS.Shared.SharedGameDataManager.AddScraps(refund); } catch { refund = 0; } }
                if (Perks.TryUseSafetyNet())
                {
                    c.Item.Condition = (byte)Mathf.RoundToInt(255f * SafetyNetCondition);
                    outcome = $"Safety Net kept it at 25% ({Perks.SafetyNetLeft} left today)";
                }
                else
                {
                    c.Item.Condition = (byte)Mathf.RoundToInt(255f * JunkAfterFail);
                    outcome = "the part is junk now";
                }
                if (refund > 0) outcome += $", {refund} scrap back";
            }
            if (free) outcome += ", free (Garage Manager)";
            PlayerParts.Refresh(c);
            Log.Msg($"[TheBucket] Repair ({mode}): {c.Id} {before:F0}% -> {c.Condition:F0}% chance {chance}% cost {cost} {(ok ? "OK" : "FAIL")}{(reroll ? " (rerolled)" : "")} ({outcome}), scrap {have} -> {PlayerParts.GetScraps()}");
            return ok;
        }

        // ── Quick repair: ta sama szansa i koszt, bez XP ────────────────

        private void QuickRepair()
        {
            if (_grid.Selected.Count == 0) { _notice = "Select parts to repair first"; UpdateFooter(); return; }
            int ok = 0, fail = 0, skipped = 0;
            foreach (var c in _grid.Visible.Where(c => _grid.Selected.Contains(c)).ToList())
            {
                var r = Resolve(c, RepairCost(c), Chance(c), "quick", out _);
                if (r == null) { skipped++; continue; }
                if (r.Value) ok++; else fail++;
            }
            string msg = $"Quick repair: {ok} repaired, {fail} failed" + (skipped > 0 ? $", {skipped} skipped (not enough scrap)" : "") + ". No XP; use Tune-up for XP.";
            Log.Msg($"[TheBucket] {msg}");
            GameUI.Popup($"<color={(fail > 0 ? "#ffb060" : "#60e080")}>{msg}</color>");
            _grid.Unselect();
            Reload();
            _notice = msg;
            UpdateFooter();
        }

        // ── Tune-up (minigra) ────────────────────────────────────────────

        private void StartTuneUp()
        {
            if (_grid.Selected.Count == 0) { _notice = "Select parts to repair first"; UpdateFooter(); return; }
            _queue.Clear();
            _queue.AddRange(_grid.Visible.Where(c => _grid.Selected.Contains(c))); // kolejnosc jak w siatce
            _qIndex = -1;
            _runRepaired = _runFailed = _runXp = 0;
            _runOver = false;
            Ui.Show(_repairView, false);
            Ui.Show(_gameView, true);
            NextPart();
        }

        private void NextPart()
        {
            _qIndex++;
            if (_qIndex >= _queue.Count) { FinishRun(null); return; }
            _cur = _queue[_qIndex];
            _curCost = RepairCost(_cur);
            _curChance = Chance(_cur);
            _gTitleLbl.SetText($"Tune-up: {_cur.Name}   ({_qIndex + 1} / {_queue.Count})");
            if (PlayerParts.GetScraps() < _curCost) { ShowRunOver($"Not enough scrap for {_cur.Name}: {_curCost} needed, you have {PlayerParts.GetScraps()}."); return; }

            Difficulty(_cur, out float wMult, out float sMult);
            _hitsTotal = HitsFor(_cur);
            _hitsDone = _perfects = _goods = _misses = _bonusChance = 0;
            _secondChanceUsed = false;
            _zoneW = Mathf.Clamp(ZoneBase * wMult * Perks.ZoneWidthMult, 0.06f, 0.6f);
            _perfW = _zoneW * PerfectShare;
            _speed = NeedleBase * sMult * Perks.NeedleSpeedMult;
            _needle = 0f; _dir = 1f;
            PlaceZone();

            Ui.Thumbnail(_thumbVE, _cur.Id);
            _gCostLbl.SetText($"Condition {Mathf.RoundToInt(_cur.Condition)}%   Cost {_curCost} scrap   You have {PlayerParts.GetScraps()}   Start chance {_curChance}%");
            int streak = Math.Min(_streak, Perks.MaxStreak);
            _gStreakLbl.SetText(streak > 0 ? $"Streak x{streak}: +{streak * 10}% XP" : "");
            // Szansa startowa (perki), rosnie z trafieniami: UpdateGameLabels
            _gFeedbackLbl.SetText("");
            Ui.Bg(_bar, new Color(0.05f, 0.06f, 0.08f, 1f));
            UpdateGameLabels();
            UpdateRunLabel();
            _phase = Phase.Aiming;
            UpdateGameButtons();
        }

        private bool IsLastPart => _qIndex >= _queue.Count - 1;

        // Celowanie: HIT i Cancel. Wynik: GO BACK, a gdy sa kolejne czesci, takze NEXT PART.
        private void UpdateGameButtons()
        {
            bool result = _phase == Phase.Result;
            Ui.Show(UIRuntime.WrapVE(_hitBtn), !result);
            Ui.Show(UIRuntime.WrapVE(_cancelBtn), !result);
            Ui.Show(UIRuntime.WrapVE(_backBtn), result);
            Ui.Show(UIRuntime.WrapVE(_nextBtn), result && !_runOver && !IsLastPart);
        }

        private void UpdateRunLabel()
        {
            string left = _runOver || IsLastPart ? "" : $"   {_queue.Count - _qIndex - 1} part(s) left";
            _gRunLbl.SetText(_runRepaired + _runFailed == 0 && left == "" ? "" : $"This session: {_runRepaired} repaired, {_runFailed} failed, +{_runXp} XP{left}");
        }

        // Koniec bez naprawy biezacej czesci (brak scrapu, czesc zniknela): komunikat zostaje do GO BACK
        private void ShowRunOver(string message)
        {
            _runOver = true;
            Feedback(message, Ui.Warning);
            Ui.Bg(_bar, new Color(0.05f, 0.06f, 0.08f, 1f));
            UpdateRunLabel();
            _phase = Phase.Result;
            _resultAt = Time.unscaledTime;
            UpdateGameButtons();
        }

        // NEXT PART albo Spacja / Enter na ekranie wyniku
        private void Advance()
        {
            if (_phase != Phase.Result) return;
            if (_runOver || IsLastPart) FinishRun(null);
            else NextPart();
        }

        // Strefa w losowym miejscu, nie pod wskazowka (inaczej trafienie bez celowania)
        private void PlaceZone()
        {
            float half = _zoneW / 2f;
            for (int i = 0; i < 12; i++)
            {
                _zoneCenter = Mathf.Lerp(half + 0.03f, 1f - half - 0.03f, (float)_rng.NextDouble());
                if (Mathf.Abs(_zoneCenter - _needle) >= 0.25f) break;
            }
            Ui.Left(_zoneVE, (_zoneCenter - half) * BarW);
            Ui.Width(_zoneVE, _zoneW * BarW);
            Ui.Left(_perfVE, (_zoneCenter - _perfW / 2f) * BarW);
            Ui.Width(_perfVE, Mathf.Max(4f, _perfW * BarW));
        }

        private bool Flawless => _hitsDone >= _hitsTotal && _perfects == _hitsTotal;
        private int HitXp => _perfects * XpPerPerfect + _goods * XpPerGood;
        private float StreakMult => 1f + 0.1f * Math.Min(_streak, Perks.MaxStreak);
        private int SuccessXpPreview => Mathf.RoundToInt((XpRepair + HitXp + (Flawless ? XpFlawless : 0)) * StreakMult * Perks.XpMult);

        // Szansa w Tune-up: startowa z perkow + trafienia; same PERFECT = 100%
        private int TuneChance => Flawless ? 100 : Mathf.Clamp(_curChance + _bonusChance, 5, 100);

        private void UpdateGameLabels()
        {
            _gHitsLbl.SetText($"Hit {Math.Min(_hitsDone + 1, _hitsTotal)} / {_hitsTotal}   Perfect {_perfects}   Good {_goods}   Miss {_misses}");
            int ch = TuneChance;
            _gChanceLbl.SetText($"Repair chance {ch}%");
            _gChanceLbl.SetColor(ch >= 80 ? Ui.Accent : ch >= 50 ? Ui.Warning : Ui.Danger);
            _gXpLbl.SetText($"+{SuccessXpPreview} XP if repaired");
        }

        private void Hit()
        {
            if (_phase != Phase.Aiming) return;
            // Spacja na przycisku z fokusem klika go drugi raz: odrzucamy podwojne uderzenie
            if (Time.unscaledTime - _lastHit < HitDebounce) return;
            _lastHit = Time.unscaledTime;

            float d = Mathf.Abs(_needle - _zoneCenter);
            if (d <= _perfW / 2f) { _perfects++; int b = _rng.Next(PerfectMin, PerfectMax + 1); _bonusChance += b; Feedback($"PERFECT  +{b}% chance  +{XpPerPerfect} XP", Ui.Accent); }
            else if (d <= _zoneW / 2f) { _goods++; int b = _rng.Next(GoodMin, GoodMax + 1); _bonusChance += b; Feedback($"GOOD  +{b}% chance  +{XpPerGood} XP", Ui.Warning); }
            else if (Perks.SecondChance && !_secondChanceUsed) { _secondChanceUsed = true; _hitsDone--; Feedback("MISS, SECOND CHANCE", Ui.Warning); }
            else { _misses++; Feedback("MISS  no bonus", Ui.Danger); }

            _hitsDone++;
            if (_hitsDone >= _hitsTotal)
            {
                if (Flawless) Feedback($"FLAWLESS  repair guaranteed  +{XpFlawless} XP", Ui.Gold);
                UpdateGameLabels();
                _phase = Phase.Rolling;
                _timer = RollSeconds;
                return;
            }
            _speed *= 1f + SpeedUpPerHit;
            PlaceZone();
            UpdateGameLabels();
        }

        private void Feedback(string text, Color c) { _gFeedbackLbl.SetText(text); _gFeedbackLbl.SetColor(c); }

        public void Tick(float dt)
        {
            if (_phase == Phase.Idle || !_isVisible) return;
            float udt = Time.unscaledDeltaTime;
            switch (_phase)
            {
                case Phase.Aiming:
                    _needle += _dir * _speed * udt;
                    if (_needle >= 1f) { _needle = 1f; _dir = -1f; }
                    else if (_needle <= 0f) { _needle = 0f; _dir = 1f; }
                    Ui.Left(_needleVE, _needle * BarW - 3f);
                    if (Input.GetKeyDown(KeyCode.Space)) Hit();
                    break;
                case Phase.Rolling:
                    _timer -= udt;
                    if (_timer <= 0f) ResolveCurrent();
                    break;
                case Phase.Result:
                    // Wynik czeka na gracza; Spacja / Enter dopiero po chwili, zeby szybkie uderzenia go nie przeskoczyly
                    if (Time.unscaledTime - _resultAt >= ResultKeyDelay && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))) Advance();
                    break;
            }
        }

        private void ResolveCurrent()
        {
            int successXp = SuccessXpPreview; // liczone przed zmiana serii
            int chance = TuneChance;
            var r = Resolve(_cur, _curCost, chance, "tune-up", out string outcome);
            if (r == null) { ShowRunOver($"{_cur.Name}: {outcome}."); return; }
            if (r.Value)
            {
                _streak++;
                int given = PlayerParts.GiveXp(Mathf.RoundToInt(successXp / Perks.XpMult), "tune-up"); // GiveXp sam dolicza Fast Learner
                _runXp += given;
                _runRepaired++;
                Feedback($"REPAIRED at {chance}% chance  +{given} XP", Ui.Accent);
                Ui.Bg(_bar, new Color(0.10f, 0.35f, 0.14f, 1f));
            }
            else
            {
                _streak = 0;
                int given = PlayerParts.GiveXp(HitXp / 2, "tune-up fail");
                _runXp += given;
                _runFailed++;
                Feedback($"FAILED at {chance}% chance: {outcome}" + (given > 0 ? $"  +{given} XP" : ""), Ui.Danger);
                Ui.Bg(_bar, new Color(0.40f, 0.08f, 0.07f, 1f));
            }
            UpdateHeader();
            _phase = Phase.Result;
            _resultAt = Time.unscaledTime;
            UpdateRunLabel();
            UpdateGameButtons();
        }

        private void FinishRun(string reason)
        {
            _phase = Phase.Idle;
            string msg = $"Tune-up: {_runRepaired} repaired, {_runFailed} failed" + (_runXp > 0 ? $", +{_runXp} XP" : "") + ".";
            if (!string.IsNullOrEmpty(reason)) msg = reason + " " + msg;
            if (_runRepaired + _runFailed > 0)
            {
                Log.Msg($"[TheBucket] {msg} streak {_streak}");
                GameUI.Popup($"<color={(_runFailed > 0 ? "#ffb060" : "#60e080")}>{msg}</color>");
            }
            _queue.Clear();
            _cur = null;
            Ui.Show(_gameView, false);
            Ui.Show(_repairView, true);
            _grid.Unselect();
            Reload();
            _notice = msg;
            UpdateFooter();
        }

        // ── Perki: trzy kolumny po 5 + dwa zwienczenia ──────────────────

        private void RebuildPerks()
        {
            Ui.ClearChildren(_perksList);
            _perksInfoLbl.SetText($"Level {Perks.Level}. Perk points: {Perks.FreePoints} free of {Perks.TotalPoints}. One point per game level. Learn each branch in order.");
            const float ColW = 300f, ColGap = 20f, BoxH = 62f, Gap = 8f;
            float x0 = (W - 3f * ColW - 2f * ColGap) / 2f;
            var heads = new[] { ("THRIFT  (scrap cost)", Ui.ScrapColor), ("PRECISION  (repair chance)", Ui.Accent), ("TECHNIQUE  (Tune-up hits)", Ui.Gold) };
            for (int i = 0; i < 3; i++)
                Ui.Label(_panel, _perksList, heads[i].Item1, x0 + i * (ColW + ColGap), 0f, ColW, 24f, 14, heads[i].Item2, bold: true);
            float capY = 28f + 5 * (BoxH + Gap) + 10f;
            foreach (var p in Perks.All)
            {
                float x, y;
                if (p.Branch == PerkBranch.Capstone)
                {
                    // Dwa zwienczenia pod kolumnami, wysrodkowane
                    float cx0 = (W - 2f * ColW - ColGap) / 2f;
                    x = cx0 + p.Tier * (ColW + ColGap); y = capY;
                }
                else { x = x0 + (int)p.Branch * (ColW + ColGap); y = 28f + (p.Tier - 1) * (BoxH + Gap); }
                BuildPerkBox(p, x, y, ColW, BoxH);
            }
        }

        private void BuildPerkBox(PerkDef p, float x, float y, float w, float h)
        {
            bool owned = Perks.Has(p.Id);
            bool avail = Perks.IsAvailable(p);
            bool canBuy = avail && Perks.FreePoints > 0;
            Color bg = owned ? Ui.AccentDark : canBuy ? Ui.SurfaceRaised : Ui.Surface;
            var box = Ui.Box(_perksList, x, y, w, h, bg, owned ? Ui.Accent : canBuy ? Ui.Gold : Ui.Border, 6f);
            var ptr = UIRuntime.GetPtr(box);
            if (canBuy) _panel.WireHover(ptr, bg, Ui.SurfaceHover, Ui.SurfacePress);
            _panel.WireClick(ptr, () => OnPerkClick(p));

            string state = owned ? "Learned" : canBuy ? "Learn: 1 point" : avail ? "No points" : "Locked";
            Color stateColor = owned ? Ui.Accent : canBuy ? Ui.Gold : Ui.TextDim;
            Color nameColor = owned || avail ? Ui.Text : Ui.TextDim;
            string name = p.Branch == PerkBranch.Capstone ? p.Name + "  (" + string.Join(" + ", p.Requires) + ")" : p.Name;
            Ui.PickIgnore(Ui.VE(Ui.Label(_panel, box, name, 10f, 4f, w - 110f, 22f, 13, nameColor, bold: true)));
            Ui.PickIgnore(Ui.VE(Ui.Label(_panel, box, state, w - 104f, 4f, 96f, 22f, 11, stateColor, bold: true, align: TextAnchor.MiddleRight)));
            string desc = p.Desc;
            if (p.Id == "T4" && owned) desc += $" {Perks.SafetyNetLeft} left today.";
            Ui.PickIgnore(Ui.VE(Ui.Label(_panel, box, desc, 10f, 26f, w - 20f, 34f, 11, owned || avail ? Ui.TextDim : new Color(0.45f, 0.48f, 0.52f, 1f), wrap: true, align: TextAnchor.UpperLeft)));
        }

        private void OnPerkClick(PerkDef p)
        {
            if (Perks.Has(p.Id)) { _perksNoticeLbl.SetText($"{p.Name} is already learned."); return; }
            if (Perks.TryBuy(p.Id, out string reason))
            {
                _perksNoticeLbl.SetText($"Learned {p.Name}.");
                GameUI.Popup($"<color=#f2c230>Perk learned: {p.Name}</color>");
            }
            else _perksNoticeLbl.SetText(reason);
            RebuildPerks();
            UpdateHeader();
        }
    }
}
