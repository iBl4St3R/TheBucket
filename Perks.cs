// Perks.cs
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

namespace TheBucket
{
    internal enum PerkBranch { Thrift, Precision, Technique, Capstone }

    internal class PerkDef
    {
        public string Id = "";
        public string Name = "";
        public string Desc = "";
        public PerkBranch Branch;
        public int Tier;                 // 1..5 w galezi; dla zwienczenia numer kolumny (0, 1)
        public string[] Requires = Array.Empty<string>();
    }

    // ════════════════════════════════════════════════════════════════
    //  Drzewko perkow stolu naprawy (Docs/Design/repair.md pkt 3).
    //  1 punkt na poziom gry. Zapis per slot zapisu gry: Mods/TheBucket/Profiles/Profile{slot}.txt
    // ════════════════════════════════════════════════════════════════
    internal static class Perks
    {
        public static readonly PerkDef[] All =
        {
            // Thrift: koszt w scrapie i odzysk
            new PerkDef { Id = "T1", Branch = PerkBranch.Thrift, Tier = 1, Name = "Penny Pincher", Desc = "Repairs cost 15% less scrap." },
            new PerkDef { Id = "T2", Branch = PerkBranch.Thrift, Tier = 2, Name = "Salvager", Desc = "A failed repair gives back half of the scrap.", Requires = new[] { "T1" } },
            new PerkDef { Id = "T3", Branch = PerkBranch.Thrift, Tier = 3, Name = "Recycler", Desc = "Junk gives 50% more scrap.", Requires = new[] { "T2" } },
            new PerkDef { Id = "T4", Branch = PerkBranch.Thrift, Tier = 4, Name = "Safety Net", Desc = "10 times a day a failed repair leaves the part at 25% instead of junk.", Requires = new[] { "T3" } },
            new PerkDef { Id = "T5", Branch = PerkBranch.Thrift, Tier = 5, Name = "Master Mechanic", Desc = "Repairs cost 35% less in total. Good parts give 50% more scrap.", Requires = new[] { "T4" } },
            // Precision: szansa naprawy (ta sama w Quick repair i Tune-up)
            new PerkDef { Id = "P1", Branch = PerkBranch.Precision, Tier = 1, Name = "Steady Hands", Desc = "+10% repair chance." },
            new PerkDef { Id = "P2", Branch = PerkBranch.Precision, Tier = 2, Name = "Good Tools", Desc = "+10% repair chance.", Requires = new[] { "P1" } },
            new PerkDef { Id = "P3", Branch = PerkBranch.Precision, Tier = 3, Name = "Gentle Touch", Desc = "+10% repair chance for parts at 50% or better.", Requires = new[] { "P2" } },
            new PerkDef { Id = "P4", Branch = PerkBranch.Precision, Tier = 4, Name = "Second Opinion", Desc = "A failed repair is rolled once more before it counts.", Requires = new[] { "P3" } },
            new PerkDef { Id = "P5", Branch = PerkBranch.Precision, Tier = 5, Name = "Expert", Desc = "+10% repair chance.", Requires = new[] { "P4" } },
            // Technique: minigra Tune-up (XP), bez wplywu na szanse
            new PerkDef { Id = "K1", Branch = PerkBranch.Technique, Tier = 1, Name = "Fast Learner", Desc = "+25% XP from scrapping and Tune-up." },
            new PerkDef { Id = "K2", Branch = PerkBranch.Technique, Tier = 2, Name = "Wide Focus", Desc = "Tune-up target zones are 35% wider.", Requires = new[] { "K1" } },
            new PerkDef { Id = "K3", Branch = PerkBranch.Technique, Tier = 3, Name = "Slow Motion", Desc = "The Tune-up needle moves 30% slower.", Requires = new[] { "K2" } },
            new PerkDef { Id = "K4", Branch = PerkBranch.Technique, Tier = 4, Name = "Second Chance", Desc = "The first miss in every Tune-up does not count.", Requires = new[] { "K3" } },
            new PerkDef { Id = "K5", Branch = PerkBranch.Technique, Tier = 5, Name = "Rhythm", Desc = "Tune-up needs one hit less. Repair streak goes up to x10.", Requires = new[] { "K4" } },
            // Zwienczenia: wymagaja dwoch galezi
            new PerkDef { Id = "GM", Branch = PerkBranch.Capstone, Tier = 0, Name = "Garage Manager", Desc = "20% chance that a repair costs no scrap.", Requires = new[] { "P3", "K3" } },
            new PerkDef { Id = "JW", Branch = PerkBranch.Capstone, Tier = 1, Name = "Junk Whisperer", Desc = "Each junk part has a 25% chance to give double scrap.", Requires = new[] { "T3", "P3" } },
        };

        public const int SafetyNetPerDay = 10;

        private static MelonLogger.Instance Log => Melon<TheBucketPlugin>.Logger;

        private static readonly HashSet<string> _owned = new(StringComparer.Ordinal);
        private static int _slot = int.MinValue;
        private static string _profile = "";
        private static int _safetyDay = -1, _safetyUsed;
        private static float _nextProfileCheck;

        // Przy wejsciu do garazu: wymus ponowne rozpoznanie slotu (inny zapis gry)
        public static void OnSceneReset() { _slot = int.MinValue; _nextProfileCheck = 0f; }

        // ── Efekty ────────────────────────────────────────────────────────

        public static bool Has(string id) { EnsureLoaded(); return _owned.Contains(id); }

        public static float RepairCostMult => Has("T5") ? 0.65f : Has("T1") ? 0.85f : 1f;
        public static float FailRefund => Has("T2") ? 0.5f : 0f;
        public static float JunkScrapMult => Has("T3") ? 1.5f : 1f;
        public static float GoodScrapMult => Has("T5") ? 1.5f : 1f;
        // Premia do szansy naprawy (procenty) dla czesci o danym stanie 0..100
        public static int ChanceBonus(float condition) =>
            (Has("P1") ? 10 : 0) + (Has("P2") ? 10 : 0) + (Has("P5") ? 10 : 0) + (Has("P3") && condition >= 50f ? 10 : 0);
        public static bool SecondOpinion => Has("P4");
        public static float ZoneWidthMult => Has("K2") ? 1.35f : 1f;
        public static float NeedleSpeedMult => Has("K3") ? 0.7f : 1f;
        public static bool SecondChance => Has("K4");
        public static int MaxStreak => Has("K5") ? 10 : 5;
        public static bool FewerHits => Has("K5");
        // Fast Learner na poczatku galezi Technique: bonus XP dziala, gdy gracz jeszcze awansuje (uzytkownik 2026-11-28)
        public static float XpMult => Has("K1") ? 1.25f : 1f;
        public static float FreeRepairChance => Has("GM") ? 0.2f : 0f;
        public static float JunkDoubleChance => Has("JW") ? 0.25f : 0f;

        // Safety Net: licznik uzyc na dzien gry (TimeManager.GetCurrentDay)
        public static int SafetyNetLeft
        {
            get
            {
                if (!Has("T4")) return 0;
                return _safetyDay == GameDay() ? Math.Max(0, SafetyNetPerDay - _safetyUsed) : SafetyNetPerDay;
            }
        }

        public static bool TryUseSafetyNet()
        {
            if (SafetyNetLeft <= 0) return false;
            int day = GameDay();
            if (_safetyDay != day) { _safetyDay = day; _safetyUsed = 0; }
            _safetyUsed++;
            Save();
            return true;
        }

        private static int GameDay()
        {
            try { var tm = UnityEngine.Object.FindObjectOfType<Il2CppCMS.Core.TimeManagement.TimeManager>(); return tm != null ? tm.GetCurrentDay() : 0; }
            catch { return 0; }
        }

        // ── Punkty ────────────────────────────────────────────────────────

        // Poziom jak w grze: RealPlayerLevel (na starcie 1). Punkty = awanse od poziomu 1.
        public static int Level
        {
            get { try { return Math.Max(1, Il2CppCMS.Player.PlayerData.RealPlayerLevel); } catch { return 1; } }
        }

        public static int TotalPoints => Math.Max(0, Level - 1);
        public static int Spent { get { EnsureLoaded(); return _owned.Count; } }
        public static int FreePoints => Math.Max(0, TotalPoints - Spent);

        public static PerkDef Get(string id) => All.FirstOrDefault(p => p.Id == id);

        public static bool IsAvailable(PerkDef p) => !Has(p.Id) && p.Requires.All(Has);

        public static bool TryBuy(string id, out string reason)
        {
            reason = null;
            var p = Get(id);
            if (p == null) { reason = "Unknown perk"; return false; }
            if (Has(id)) { reason = "Already learned"; return false; }
            if (!p.Requires.All(Has)) { reason = "Learn the previous perks first"; return false; }
            if (FreePoints <= 0) { reason = "No free perk points. You get one with every game level."; return false; }
            _owned.Add(id);
            Save();
            Log.Msg($"[TheBucket] Perk learned: {id} {p.Name} (level {Level}, spent {Spent}/{TotalPoints})");
            return true;
        }

        public static void ResetAll()
        {
            EnsureLoaded();
            int n = _owned.Count;
            _owned.Clear();
            Save();
            Log.Msg($"[TheBucket] Perks reset: {n} point(s) returned");
        }

        // ── Zapis ─────────────────────────────────────────────────────────

        private static string Dir => Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) ?? "", "TheBucket", "Profiles");

        private static void ReadProfile(out int slot, out string name)
        {
            slot = -1; name = "";
            try
            {
                var pm = UnityEngine.Object.FindObjectOfType<Il2CppCMS.SaveSystem.ProfileManager>();
                if (pm == null) return;
                slot = pm.GetSelectedProfile();
                name = pm.GetSelectedProfileName() ?? "";
            }
            catch (Exception ex) { Log.Warning($"[TheBucket] Perks: profile lookup failed: {ex.Message}"); }
        }

        // Wczytanie przy zmianie slotu (wolane przy kazdym uzyciu; plik czytany tylko przy zmianie)
        public static void EnsureLoaded()
        {
            // FindObjectOfType jest drogie, a Has() idzie dla kazdej karty: profil sprawdzamy najwyzej co 2 s
            if (_slot != int.MinValue && Time.unscaledTime < _nextProfileCheck) return;
            _nextProfileCheck = Time.unscaledTime + 2f;
            ReadProfile(out int slot, out string name);
            if (slot == _slot && name == _profile) return;
            _slot = slot; _profile = name;
            _owned.Clear();
            _safetyDay = -1; _safetyUsed = 0;
            if (slot < 0) return;
            string file = Path.Combine(Dir, $"Profile{slot.ToString(CultureInfo.InvariantCulture)}.txt");
            try
            {
                if (!File.Exists(file)) { Log.Msg($"[TheBucket] Perks: no file for slot {slot}, starting empty"); return; }
                string savedName = "";
                var perks = new List<string>();
                foreach (var line in File.ReadAllLines(file))
                {
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = line.Substring(0, eq).Trim(), v = line.Substring(eq + 1).Trim();
                    switch (k)
                    {
                        case "profile": savedName = v; break;
                        case "perks": perks.AddRange(v.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim())); break;
                        case "safetyDay": int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out _safetyDay); break;
                        case "safetyUsed": int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out _safetyUsed); break;
                    }
                }
                // Inny profil na tym slocie = nowa kariera: drzewko od zera
                if (!string.Equals(savedName, name, StringComparison.Ordinal))
                {
                    Log.Msg($"[TheBucket] Perks: slot {slot} belonged to '{savedName}', now '{name}': starting empty");
                    _safetyDay = -1; _safetyUsed = 0;
                    return;
                }
                foreach (var id in perks) if (Get(id) != null) _owned.Add(id);
                Log.Msg($"[TheBucket] Perks loaded for slot {slot}: {string.Join(",", _owned)}");
            }
            catch (Exception ex) { Log.Warning($"[TheBucket] Perks: reading {file} failed: {ex.Message}"); }
        }

        private static void Save()
        {
            if (_slot < 0) return;
            try
            {
                Directory.CreateDirectory(Dir);
                string file = Path.Combine(Dir, $"Profile{_slot.ToString(CultureInfo.InvariantCulture)}.txt");
                File.WriteAllLines(file, new[]
                {
                    "profile=" + _profile,
                    "perks=" + string.Join(",", All.Where(p => _owned.Contains(p.Id)).Select(p => p.Id)),
                    "safetyDay=" + _safetyDay.ToString(CultureInfo.InvariantCulture),
                    "safetyUsed=" + _safetyUsed.ToString(CultureInfo.InvariantCulture),
                });
            }
            catch (Exception ex) { Log.Warning($"[TheBucket] Perks: save failed: {ex.Message}"); }
        }
    }
}
