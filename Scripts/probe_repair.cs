// probe_repair.cs: poziom i XP gracza, RepairTable w scenie, koszt naprawy wg gry dla czesci z ekwipunku, slot zapisu. Tylko odczyt.
try { Print($"Level={Il2CppCMS.Player.PlayerData.PlayerLevel} Real={Il2CppCMS.Player.PlayerData.RealPlayerLevel} Exp={Il2CppCMS.Player.PlayerData.PlayerExp} CapToNext={Il2CppCMS.Player.PlayerData.GetCapToNextLvl(Il2CppCMS.Player.PlayerData.PlayerLevel)} DiffToNext={Il2CppCMS.Player.PlayerData.GetDiffToNextLvl(Il2CppCMS.Player.PlayerData.PlayerLevel)} AddExpAmount={Il2CppCMS.Player.PlayerData.AddExpAmount}"); } catch (Exception ex) { Print("PlayerData ex " + ex.Message); }
try { for (int l = 1; l <= 6; l++) Print($"  lvl {l}: cap={Il2CppCMS.Player.PlayerData.GetCapToNextLvl(l)} diff={Il2CppCMS.Player.PlayerData.GetDiffToNextLvl(l)}"); } catch (Exception ex) { Print("caps ex " + ex.Message); }
foreach (var t in UnityEngine.Object.FindObjectsOfType<Il2CppCMS.Garage.Tools.RepairTable>(true))
{
    string path = t.gameObject.name; var p = t.transform.parent; int d = 0; while (p != null && d++ < 4) { path = p.name + "/" + path; p = p.parent; }
    Print($"RepairTable path={path} forBody={t.ForBodyParts} active={t.gameObject.activeInHierarchy} pos={t.transform.position}");
}
var inv = UnityEngine.Object.FindObjectOfType<Il2CppCMS.Player.Inventory>(true);
Il2CppSystem.Collections.Generic.List<Il2CppCMS.Player.Containers.IBaseItem> items;
if (inv != null && inv.ItemsManager.TryGetAllItems(Il2CppCMS.Items.StackSearchMode.NormalItemsOnly, out items) && items != null)
    foreach (var b in items)
    {
        var it = b.TryCast<Il2CppCMS.Player.Containers.Item>(); if (it == null) continue;
        string rc = "?"; try { rc = Il2CppCMS.Core.MiniGames.ScrapRepairMiniGameHelper.GetCostToRepairItem(it).ToString(); } catch (Exception ex) { rc = "ex " + ex.Message; }
        var prop = Il2CppCMS.Core.GameInventory.Instance.GetItemProperty(it.ID);
        Print($"  {it.ID} cond={it.Condition} show={it.ConditionToShow:F2} junk={it.IsJunk} repairCost={rc} catalogPrice={(prop != null ? prop.Price.ToString() : "-")} isBody={(prop != null && prop.IsBody)} value={Il2Cpp.Helper.GetPrice(b, 1f)}");
    }
try { var pm = UnityEngine.Object.FindObjectOfType<Il2CppCMS.SaveSystem.ProfileManager>(); Print("Profile slot=" + pm.GetSelectedProfile() + " name='" + pm.GetSelectedProfileName() + "'"); } catch (Exception ex) { Print("Profile ex " + ex.Message); }
Print("Scraps=" + Il2CppCMS.Shared.SharedGameDataManager.GetScraps());
