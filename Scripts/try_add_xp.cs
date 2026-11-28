// try_add_xp.cs: TEST perkow. Dodaje XP gry (do zmiany ponizej) i wypisuje poziom przed i po. Zmienia stan gry (zapisz gre przed).
int add = 500;
Print($"Before: PlayerLevel={Il2CppCMS.Player.PlayerData.PlayerLevel} RealPlayerLevel={Il2CppCMS.Player.PlayerData.RealPlayerLevel} Exp={Il2CppCMS.Player.PlayerData.PlayerExp}");
Il2CppCMS.Player.PlayerData.AddPlayerExp(add, true);
Print($"After +{add}: PlayerLevel={Il2CppCMS.Player.PlayerData.PlayerLevel} RealPlayerLevel={Il2CppCMS.Player.PlayerData.RealPlayerLevel} Exp={Il2CppCMS.Player.PlayerData.PlayerExp}");
