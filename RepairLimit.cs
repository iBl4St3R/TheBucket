// RepairLimit.cs
using MelonLoader;
using System;

namespace TheBucket
{
    // ════════════════════════════════════════════════════════════════
    //  Gorna granica naprawy na stole (zakladka Options w Repair Table, uzytkownik 2026-11-30).
    //  Udana naprawa daje losowy stan z przedzialu poziomu; nigdy nie obniza stanu czesci.
    //  Zapis w MelonPreferences (UserData/MelonPreferences.cfg), wspolny dla wszystkich zapisow gry.
    // ════════════════════════════════════════════════════════════════
    internal enum RepairLimitLevel { Full = 0, Easy = 1, Medium = 2, Hard = 3 }

    internal static class RepairLimit
    {
        private static MelonLogger.Instance Log => Melon<TheBucketPlugin>.Logger;

        private static MelonPreferences_Category _cat;
        private static MelonPreferences_Entry<int> _entry;

        public static readonly RepairLimitLevel[] All = { RepairLimitLevel.Full, RepairLimitLevel.Easy, RepairLimitLevel.Medium, RepairLimitLevel.Hard };

        private static void Ensure()
        {
            if (_entry != null) return;
            _cat = MelonPreferences.CreateCategory("TheBucket", "TheBucket");
            _entry = _cat.CreateEntry("RepairLimit", 0, "Repair limit", "Repair Table upper limit: 0 = 100%, 1 = Easy 90-100%, 2 = Medium 80-90%, 3 = Hard 70-80%");
        }

        public static RepairLimitLevel Current
        {
            get { Ensure(); int v = _entry.Value; return v >= 0 && v <= 3 ? (RepairLimitLevel)v : RepairLimitLevel.Full; }
            set
            {
                Ensure();
                if ((int)value == _entry.Value) return;
                _entry.Value = (int)value;
                _cat.SaveToFile(false);
                Log.Msg($"[TheBucket] Repair limit set to {Name(value)} ({Range(value)})");
            }
        }

        // Przedzial w procentach (min, max)
        public static (int Min, int Max) Bounds(RepairLimitLevel l) => l switch
        {
            RepairLimitLevel.Easy => (90, 100),
            RepairLimitLevel.Medium => (80, 90),
            RepairLimitLevel.Hard => (70, 80),
            _ => (100, 100),
        };

        public static string Name(RepairLimitLevel l) => l switch
        {
            RepairLimitLevel.Easy => "Easy",
            RepairLimitLevel.Medium => "Medium",
            RepairLimitLevel.Hard => "Hard",
            _ => "Full",
        };

        public static string Range(RepairLimitLevel l)
        {
            var b = Bounds(l);
            return b.Min == b.Max ? $"{b.Max}%" : $"{b.Min} to {b.Max}%";
        }

        public static int MaxPercent => Bounds(Current).Max;
        // Od dolnej granicy przedzialu czesc jest juz "naprawiona": wyzej stol nie naprawia (bez spamowania napraw)
        public static int MinPercent => Bounds(Current).Min;

        // Losowy stan po udanej naprawie (procent), w przedziale biezacego poziomu
        public static int Roll(Random rng)
        {
            var b = Bounds(Current);
            return b.Min >= b.Max ? b.Max : rng.Next(b.Min, b.Max + 1);
        }
    }
}
