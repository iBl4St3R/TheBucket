// probe_icons.cs: sprite'y gry z "scrap" / "xp" / "exp" / "level" w nazwie (ikona scrapu do paneli). Tylko odczyt.
int n = 0;
foreach (var sp in Resources.FindObjectsOfTypeAll<Sprite>())
{
    if (sp == null) continue;
    string nm = sp.name ?? "";
    string l = nm.ToLowerInvariant();
    if (l.Contains("scrap") || l.Contains("level") || l.Contains("_xp") || l.Contains("exp_") || l.Contains("experience"))
    { Print($"{nm} rect={sp.rect.width}x{sp.rect.height} tex={(sp.texture != null ? sp.texture.name : "-")}"); if (++n > 40) break; }
}
Print("found " + n);
