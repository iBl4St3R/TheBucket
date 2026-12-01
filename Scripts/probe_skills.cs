// Lista umiejetnosci gry: ID, nazwa, demo, poziom, CanUnlock (tylko odczyt)
var prov = Il2CppCMS.Core.GameInventory.Instance?.PlayerSkillsProvider;
if (prov == null) { Print("no provider"); return; }
var sys = UnityEngine.Object.FindObjectOfType<Il2CppCMS.Player.Skills.PlayerSkillSystem>(true);
Print($"loaded={prov.DataLoaded} system={(sys != null)} points={(sys != null ? sys.AvailablePoints : 0)}");
var list = prov.SkillsData;
for (int i = 0; i < list.Count; i++)
{
    var s = list[i];
    if (s == null) continue;
    string name = ""; try { name = s.SkillName; } catch { }
    string lvl = "-", can = "-", val = "-";
    if (sys != null)
    {
        try { lvl = sys.GetCurrentSkillLevel(s.ID).ToString(); } catch { }
        try { can = sys.CanUnlock(s.ID).ToString(); } catch { }
        try { val = sys.GetSkillValue(s.ID).ToString("F2"); } catch { }
    }
    Print($"{s.ID} | {name} | demo={s.AvailableInDemo} levels={s.GetAvailableLevels()} lvl={lvl} can={can} val={val} base={s.BaseValue}");
}
