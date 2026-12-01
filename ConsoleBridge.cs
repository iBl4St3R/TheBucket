using System;
using MelonLoader;

namespace TheBucket
{
    // Miekka zaleznosc od Simple Console (nazwy typow zostaja "CMS2026"): wszystko przez refleksje.
    // Bez konsoli mod dziala normalnie, tylko komendy nie istnieja. Wzor: GlideRail/GlideConsoleBridge.cs.
    internal static class ConsoleBridge
    {
        private static MelonLogger.Instance Log => Melon<TheBucketPlugin>.Logger;

        private static bool _resolved, _registered;
        private static Type _apiType;
        private static System.Reflection.MethodInfo _print;

        private static void Resolve()
        {
            if (_resolved) return;
            _resolved = true;
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                try { _apiType = asm.GetType("CMS2026SimpleConsole.ConsoleAPI", false); } catch { }
                if (_apiType != null) break;
            }
            _print = _apiType?.GetMethod("Print", new[] { typeof(string), typeof(string) });
        }

        public static void Print(string msg)
        {
            Resolve();
            try { _print?.Invoke(null, new object[] { msg, "TheBucket" }); } catch { }
        }

        // Raz na sesje gry; konsola i tak ignoruje druga rejestracje tej samej nazwy
        public static void TryRegister()
        {
            if (_registered) return;
            try
            {
                Resolve();
                if (_apiType == null) return;
                var reg = _apiType.GetMethod("RegisterCommand");
                if (reg == null) { Log.Warning("[TheBucket] Simple Console found, but RegisterCommand is missing."); return; }
                reg.Invoke(null, new object[] { "addscrap", "addscrap [amount]: cheat, adds scrap (default 100, negative removes)", (Action<string[]>)AddScrapCommand });
                _registered = true;
                Log.Msg("[TheBucket] Console command registered: addscrap");
            }
            catch (Exception ex) { Log.Warning($"[TheBucket] Console registration failed: {ex.Message}"); }
        }

        private static void AddScrapCommand(string[] args)
        {
            int amount = 100;
            if (args.Length > 1 && !int.TryParse(args[1], out amount)) { Print("Usage: addscrap [amount], for example addscrap 50"); return; }
            int before = PlayerParts.GetScraps();
            // Nie schodzimy ponizej zera
            if (before + amount < 0) amount = -before;
            if (amount == 0) { Print($"Nothing to change, scrap {before}."); return; }
            try { Il2CppCMS.Shared.SharedGameDataManager.AddScraps(amount); }
            catch (Exception ex) { Print($"addscrap failed: {ex.Message}"); Log.Warning($"[TheBucket] addscrap({amount}) failed: {ex.Message}"); return; }
            int after = PlayerParts.GetScraps();
            Print($"Scrap: {before} -> {after}");
            Log.Msg($"[TheBucket] Cheat addscrap {amount}: scrap {before} -> {after}");
        }
    }
}
