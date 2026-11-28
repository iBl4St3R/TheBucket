// try_cart_add2.cs: TEST E3, plan B. Usuwa zla pozycje z try_cart_add (amortyzatorPrzod_1 dodany przez BuyLogic), potem dla pozycji listy
// sprzedawanej na stronie (najlepiej z Amount > 1) bierze cene z BuyLogic.SetForShopListItem i buduje ShopCartItem z wlasciwym ID.
// Tylko koszyk, bez zakupu i pieniedzy.
var gm = Il2Cpp.GameManager.Instance;
var sw = UnityEngine.Object.FindObjectOfType<Il2CppCMS.UI.Windows.ShopWindow>(true);
var pp = sw.partsPage;
var bl = pp.buyLogic;
var cm = gm.ShopCartManager;
var st = pp.ShopType;
try { cm.TryRemoveItem("amortyzatorPrzod_1", st); Print("removed wrong amortyzatorPrzod_1 from " + st); } catch (Exception ex) { Print("remove ex " + ex.Message); }
var items = pp.ShopFilter != null ? pp.ItemProvider.GetItems("", st, 0, pp.ShopFilter) : pp.ItemProvider.GetItems("", st, 0);
var ids = new System.Collections.Generic.HashSet<string>();
foreach (var si in items) { var p = si.TryCast<Il2Cpp.PartProperty>(); if (p != null) ids.Add(p.ID); }
Il2CppCMS.UI.Logic.Shop.List_.Containers.IShopListItem target = null;
foreach (var it in gm.ShopListManager.listItems) if (ids.Contains(it.ItemID) && it.InCart < it.Amount && it.ItemID != "amortyzatorPrzod_1" && (target == null || it.Amount > target.Amount)) target = it;
if (target == null) { Print("no list item sold on this page"); return; }
Action dump = () =>
{
    Print($"  cart {st}: {cm.GetItemsAmountForShop(st)} item(s)");
    foreach (var c in cm.cartItems) Print($"    CART {c.ItemID} x{c.Amount} price={c.Price} saved={c.SavedMoney} shop={c.ShopType} {c.GetType().Name}");
    Print($"  list {target.ItemID}: amount={target.Amount} inCart={target.InCart} hasInCart={gm.ShopListManager.HasShopListItemInCart(target.ItemID)}");
};
Print($"Target {target.ItemID} x{target.Amount}, page shop {st}");
dump();
bl.SetForShopListItem(target);
Print($"BuyLogic: amount={bl.currentAmount} price={bl.currentPrice} saved={bl.savedMoney} discount={bl.currentDiscount}");
var item = new Il2CppCMS.UI.Logic.Shop.Cart.Containers.ShopCartItem();
item.ItemID = target.ItemID;
item.Amount = target.Amount - target.InCart;
item.ShopType = st;
item.Price = (uint)Mathf.RoundToInt(bl.currentPrice);
item.SavedMoney = (uint)Mathf.RoundToInt(bl.savedMoney);
var ci = item.Cast<Il2CppCMS.UI.Logic.Shop.Cart.Containers.IShopCartItem>();
try { cm.AddToCart(ci); Print("AddToCart ok"); } catch (Exception ex) { Print("AddToCart ex " + ex.Message); }
dump();
try { var h = pp.cartItemsHandler; Print("handler=" + (h != null ? h.GetType().Name : "null")); var sh = h?.TryCast<Il2CppCMS.UI.Logic.Shop.Handlers.ShopCartItemsHandler>(); if (sh != null) { Print("OnItemAdded=" + sh.OnItemAdded(ci)); } } catch (Exception ex) { Print("handler ex " + ex.Message); }
try { pp.shopCart.UpdateItems(st); Print("shopCart.UpdateItems ok"); } catch (Exception ex) { Print("UpdateItems ex " + ex.Message); }
dump();
try { var prices = cm.GetPrices(st, Il2Cpp.DeliveryType.Standard); Print("prices: " + prices.ToString()); } catch (Exception ex) { Print("GetPrices ex " + ex.Message); }
