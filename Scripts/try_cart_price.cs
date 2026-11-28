// try_cart_price.cs: TEST E3. Poprawia cene pozycji koszyka dodanej w try_cart_add2 (cena z BuyLogic byla nieaktualna) na katalogowa z rabatem gry
// i sprawdza, czy ShopCartItem.Price to cena za sztuke (ShopCartManager.GetPrices.TotalPrice). Tylko koszyk.
var gm = Il2Cpp.GameManager.Instance;
var sw = UnityEngine.Object.FindObjectOfType<Il2CppCMS.UI.Windows.ShopWindow>(true);
var pp = sw.partsPage;
var cm = gm.ShopCartManager;
var dm = gm.ShopDiscountManager;
var st = pp.ShopType;
Print($"discount {st}: GetDiscount={dm.GetDiscount(st)} supports={Il2CppCMS.UI.Logic.Shop.Managers.ShopDiscountManager.SupportsDiscount(st)}");
foreach (var it in gm.ShopListManager.listItems) Print($"  list {it.ItemID}: hasDiscount={dm.ItemHasDiscount(st, it.ItemID)}");
foreach (var c in cm.cartItems)
{
    if (c.ShopType != st) continue;
    var prop = Il2CppCMS.Core.GameInventory.Instance.GetItemProperty(c.ItemID);
    int catalog = prop != null ? prop.Price : 0;
    bool disc = dm.ItemHasDiscount(st, c.ItemID);
    int price = disc ? Mathf.RoundToInt(catalog * (1f - dm.GetDiscount(st))) : catalog;
    Print($"  CART {c.ItemID} x{c.Amount} price {c.Price} -> {price} (catalog {catalog}, discount {disc})");
    c.Price = (uint)price;
    c.SavedMoney = (uint)Math.Max(0, catalog - price);
}
try { pp.shopCart.UpdateItems(st); } catch (Exception ex) { Print("UpdateItems ex " + ex.Message); }
var pr = cm.GetPrices(st, Il2Cpp.DeliveryType.Standard);
Print($"GetPrices: Total={pr.TotalPrice} Transport={pr.TransportFee} Discount={pr.Discount}");
