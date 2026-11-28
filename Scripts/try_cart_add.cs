// try_cart_add.cs: TEST E3. Dodaje DO KOSZYKA (bez zakupu, bez pieniedzy) pierwsza pozycje listy zakupow sprzedawana na aktualnej stronie sklepu,
// droga gry: BuyLogic.SetForShopListItem + AddToShopCart. Wypisuje koszyk i liste przed i po. Koszyk mozna potem oproznic w grze.
var gm = Il2Cpp.GameManager.Instance;
var sw = UnityEngine.Object.FindObjectOfType<Il2CppCMS.UI.Windows.ShopWindow>(true);
var pp = sw.partsPage;
var bl = pp.buyLogic;
var cm = gm.ShopCartManager;
var items = pp.ShopFilter != null ? pp.ItemProvider.GetItems("", pp.ShopType, 0, pp.ShopFilter) : pp.ItemProvider.GetItems("", pp.ShopType, 0);
var ids = new System.Collections.Generic.HashSet<string>();
foreach (var si in items) { var p = si.TryCast<Il2Cpp.PartProperty>(); if (p != null) ids.Add(p.ID); }
Il2CppCMS.UI.Logic.Shop.List_.Containers.IShopListItem target = null;
foreach (var it in gm.ShopListManager.listItems) if (ids.Contains(it.ItemID) && it.InCart < it.Amount) { target = it; break; }
if (target == null) { Print("no list item sold on this page"); return; }
Action dump = () =>
{
    Print($"  cart {pp.ShopType}: {cm.GetItemsAmountForShop(pp.ShopType)} item(s)");
    foreach (var c in cm.cartItems) Print($"    CART {c.ItemID} x{c.Amount} price={c.Price} saved={c.SavedMoney} shop={c.ShopType} {c.GetType().Name}");
    Print($"  list {target.ItemID}: amount={target.Amount} inCart={target.InCart}");
};
Print($"Target {target.ItemID} x{target.Amount} (list shop {target.ShopType}), page shop {pp.ShopType}, money {Il2CppCMS.Shared.SharedGameDataManager.GetMoney()}");
dump();
try { bl.SetForShopListItem(target); Print($"SetForShopListItem ok: inBuyMode={bl.IsInBuyMode} amount={bl.currentAmount} price={bl.currentPrice} discount={bl.currentDiscount} shop={bl.currentShopType} type={bl.type}"); }
catch (Exception ex) { Print("SetForShopListItem ex " + ex.Message); return; }
try { bl.AddToShopCart(pp.ShopType); Print("AddToShopCart ok, inBuyMode=" + bl.IsInBuyMode); }
catch (Exception ex) { Print("AddToShopCart ex " + ex.Message); }
dump();
Print("money after " + Il2CppCMS.Shared.SharedGameDataManager.GetMoney());
