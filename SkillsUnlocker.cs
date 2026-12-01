// SkillsUnlocker.cs
using MelonLoader;
using System;
using UnityEngine;

namespace TheBucket
{
    // ════════════════════════════════════════════════════════════════
    //  SKILLS UNLOCKER: w demie gra blokuje czesc umiejetnosci flaga PlayerSkillData.availableInDemo
    //  (CanUnlock zwraca CanUnlockResult.Demo). Ustawiamy flage w pamieci dla wybranych umiejetnosci,
    //  bez zapisu na dysk; punkty i poziomy zapisuje sama gra. Sprawdzone 2026-11-30 (probe_skills.cs).
    // ════════════════════════════════════════════════════════════════
    internal static class SkillsUnlocker
    {
        private static MelonLogger.Instance Log => Melon<TheBucketPlugin>.Logger;

        // car_initial_examine = First Glance, fast_examine = Visual Inspection
        private static readonly string[] Ids = { "car_initial_examine", "fast_examine" };

        private static bool _done;
        private static float _nextTry;
        private static int _tries;

        public static void OnSceneReset() { _done = false; _nextTry = 0f; _tries = 0; }

        // Co klatke z OnUpdate; dane umiejetnosci laduja sie asynchronicznie, wiec probujemy co sekunde
        public static void Tick()
        {
            if (_done || Time.unscaledTime < _nextTry) return;
            _nextTry = Time.unscaledTime + 1f;
            if (++_tries > 120) { _done = true; Log.Warning("[TheBucket] Skills: skill data not loaded after 120 s, unlock skipped."); return; }
            try
            {
                var prov = Il2CppCMS.Core.GameInventory.Instance?.PlayerSkillsProvider;
                if (prov == null || !prov.DataLoaded || prov.SkillsData == null) return;
                var list = prov.SkillsData;
                int unlocked = 0, found = 0;
                for (int i = 0; i < list.Count; i++)
                {
                    var s = list[i];
                    if (s == null || Array.IndexOf(Ids, s.ID) < 0) continue;
                    found++;
                    if (s.availableInDemo) continue;
                    s.availableInDemo = true;
                    unlocked++;
                }
                _done = true;
                Log.Msg($"[TheBucket] Skills: {unlocked} skill(s) unlocked for the demo ({found} of {Ids.Length} found: {string.Join(", ", Ids)})");
            }
            catch (Exception ex) { _done = true; Log.Warning($"[TheBucket] Skills unlock failed: {ex.Message}"); }
        }
    }
}
