// probe_shop.cs: otwarty sklep gry (ShopWindow.currentShopType), lista zakupow gry (ShopListManager.listItems) i koszyk (ShopCartManager.cartItems). Tylko odczyt.
var gm = Il2Cpp.GameManager.Instance;
Print("GameManager=" + (gm != null));
var wm = Il2CppCMS.UI.WindowManager.Instance;
var sw = UnityEngine.Object.FindObjectOfType<Il2CppCMS.UI.Windows.ShopWindow>(true);
Print("ShopWindow=" + (sw != null) + (sw != null ? $" active={sw.gameObject.activeInHierarchy} shopType={sw.currentShopType} mode={sw.currentShopMode} page={(sw.currentPage != null ? sw.currentPage.GetType().Name : "-")} partsPage={(sw.partsPage != null)} buyLogic={(sw.partsPage != null && sw.partsPage.buyLogic != null)} external={(sw.ExternalController != null ? sw.ExternalController.GetType().Name : "-")}" : ""));
try { if (sw != null) Print("WindowManager says shop active=" + wm.IsWindowActive(Il2CppCMS.UI.WindowID.Shop)); } catch (Exception ex) { Print("IsWindowActive ex " + ex.Message); }
var sl = gm.ShopListManager;
Print("Shop list items=" + (sl.listItems == null ? -1 : sl.listItems.Count));
if (sl.listItems != null) foreach (var it in sl.listItems)
    Print($"  LIST {it.ItemID} x{it.Amount} inCart={it.InCart} shop={it.ShopType} type={it.GetType().Name} canAdd={gm.ShopCartManager.CanAddMoreItems(it.ItemID, it.ShopType)}");
var cm = gm.ShopCartManager;
Print("Cart items=" + (cm.cartItems == null ? -1 : cm.cartItems.Count));
if (cm.cartItems != null) foreach (var c in cm.cartItems)
    Print($"  CART {c.ItemID} x{c.Amount} price={c.Price} saved={c.SavedMoney} shop={c.ShopType} type={c.GetType().Name}");
try { var prop = Il2CppCMS.Core.GameInventory.Instance; foreach (var it in sl.listItems) { var p = prop.GetItemProperty(it.ItemID); Print($"  CATALOG {it.ItemID} price={(p != null ? p.Price.ToString() : "-")} shopName={(p != null ? p.ShopName : "-")}"); } } catch (Exception ex) { Print("catalog ex " + ex.Message); }
