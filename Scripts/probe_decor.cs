// probe_decor.cs: czy sklep dekoracji 2027 ma wiadro z woda i puszke sprayu (nazwy LoadName dla wykrywania E). Tylko odczyt.
var list = Il2CppCMS.UI.Helpers.ShopHelper.SearchDecorationsTools("", 0);
Print("Decorations/tools total: " + (list == null ? -1 : list.Count));
int shown = 0;
if (list != null)
    foreach (var c in list)
    {
        string s = (c.ObjectID ?? "") + "|" + (c.LoadName ?? "") + "|" + (c.Localization ?? "");
        if (s.IndexOf("bucket", StringComparison.OrdinalIgnoreCase) >= 0 || s.IndexOf("spray", StringComparison.OrdinalIgnoreCase) >= 0 || s.IndexOf("paint", StringComparison.OrdinalIgnoreCase) >= 0 || s.IndexOf("water", StringComparison.OrdinalIgnoreCase) >= 0)
        { Print($"MATCH id={c.ObjectID} load={c.LoadName} loc={c.Localization} price={c.Price} type={c.ObjectType}"); shown++; }
    }
Print("Matches: " + shown);
