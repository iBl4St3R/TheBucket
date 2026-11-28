// ShopBulk.cs
using CMS2026UITKFramework;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TheBucket
{
    // ════════════════════════════════════════════════════════════════
    //  Pasek skrotow frameworka wspolny dla calego moda: kilka podpowiedzi naraz
    //  (np. "E Use machine" i "1 Add shopping list"); pasek widoczny, gdy jest choc jedna.
    // ════════════════════════════════════════════════════════════════
    internal static class HintBar
    {
        private static readonly Dictionary<string, string> _shown = new();

        public static void Set(string key, string label, bool show)
        {
            bool has = _shown.TryGetValue(key, out var cur);
            if (show == has && (!show || cur == label)) return;
            try
            {
                if (has) { UIShortcutBar.Remove(key); _shown.Remove(key); }
                if (show)
                {
                    // false = klawisz juz jest na pasku (inny mod); probujemy w kolejnej klatce
                    if (UIShortcutBar.Add(key, label)) _shown[key] = label;
                }
                if (_shown.Count > 0) UIShortcutBar.Show(); else UIShortcutBar.Hide();
            }
            catch (Exception ex) { Melon<TheBucketPlugin>.Logger.Warning($"[TheBucket] Hint bar: {ex.Message}"); }
        }

        public static void ClearAll()
        {
            foreach (var k in _shown.Keys.ToList()) Set(k, "", false);
        }
    }

    // ════════════════════════════════════════════════════════════════
    //  E3: masowe kupowanie z listy zakupow gry (Docs/Research/Shop.md).
    //  W otwartym sklepie gry klawisz 1 dodaje do koszyka wszystkie pozycje listy,
    //  ktore sprzedaje aktualna strona sklepu (z jej filtrem, np. wybrany silnik).
    // ════════════════════════════════════════════════════════════════
    internal class ShopBulk
    {
        private const string HintKey = "1", HintLabel = "Add shopping list to cart";

        private static MelonLogger.Instance Log => Melon<TheBucketPlugin>.Logger;

        private Il2CppCMS.UI.Windows.ShopWindow _window;
        private float _nextLookup;

        public void Reset()
        {
            _window = null;
            _nextLookup = 0f;
            HintBar.Set(HintKey, HintLabel, false);
        }

        public void Tick()
        {
            var page = OpenPartsPage();
            HintBar.Set(HintKey, HintLabel, page != null);
            if (page == null) return;
            if (Input.GetKeyDown(KeyCode.Alpha1)) AddFromList(page);
        }

        // Strona czesci otwartego sklepu gry albo null (sklep zamkniety, inna strona, pisanie w wyszukiwarce, sklep uzywanych)
        private Il2CppCMS.UI.Logic.Shop.Pages.PartsPage OpenPartsPage()
        {
            try
            {
                if (_window == null)
                {
                    if (Time.unscaledTime < _nextLookup) return null;
                    _nextLookup = Time.unscaledTime + 1f;
                    _window = UnityEngine.Object.FindObjectOfType<Il2CppCMS.UI.Windows.ShopWindow>(true);
                    if (_window == null) return null;
                }
                var wm = Il2CppCMS.UI.WindowManager.Instance;
                if (wm == null || !wm.IsWindowActive(Il2CppCMS.UI.WindowID.Shop)) return null;
                var pp = _window.partsPage;
                if (pp == null || !pp.gameObject.activeInHierarchy) return null;
                if (pp.isInUsedPartsShop || pp.inputFieldHasFocus) return null;
                return pp;
            }
            catch { _window = null; return null; }
        }

        private void AddFromList(Il2CppCMS.UI.Logic.Shop.Pages.PartsPage pp)
        {
            var gm = Il2Cpp.GameManager.Instance;
            var list = gm?.ShopListManager?.listItems;
            var cm = gm?.ShopCartManager;
            if (list == null || cm == null) return;
            var st = pp.ShopType;

            if (list.Count == 0) { GameUI.Popup("Your shopping list is empty."); return; }

            // Co sprzedaje aktualna strona (dopasowanie po przedmiotach strony; ShopType pozycji listy to sklep, z ktorego ja dodano)
            var sold = new HashSet<string>(StringComparer.Ordinal);
            try
            {
                var items = pp.ShopFilter != null ? pp.ItemProvider.GetItems("", st, 0, pp.ShopFilter) : pp.ItemProvider.GetItems("", st, 0);
                foreach (var si in items) { var prop = si.TryCast<Il2Cpp.PartProperty>(); if (prop != null && !string.IsNullOrEmpty(prop.ID)) sold.Add(prop.ID); }
            }
            catch (Exception ex) { Log.Warning($"[TheBucket] Shop list: reading shop items failed: {ex.Message}"); return; }

            int lines = 0, pieces = 0, special = 0, full = 0;
            long total = 0;
            var added = new List<string>();
            var sync = new Dictionary<Il2CppCMS.UI.Logic.Shop.List_.Containers.IShopListItem, uint>();
            foreach (var li in list)
            {
                try
                {
                    if (li == null || !sold.Contains(li.ItemID ?? "")) continue;
                    // Opony, felgi i tablice maja rozmiary / tekst: zostaja do recznego dodania (? ShopCartTire/Rim, Docs/Research/Shop.md)
                    if (li.TryCast<Il2CppCMS.UI.Logic.Shop.List_.Containers.ShopListTire>() != null
                        || li.TryCast<Il2CppCMS.UI.Logic.Shop.List_.Containers.ShopListRim>() != null
                        || li.TryCast<Il2CppCMS.UI.Logic.Shop.List_.Containers.ShopListLicensePlate>() != null) { special++; continue; }
                    // Ile sztuk juz jest w koszykach WSZYSTKICH sklepow (gra ma osobny koszyk na sklep; ta sama czesc z listy
                    // dodana w sklepie silnikow i potem w Main dublowala sie). Licznik gry IShopListItem.InCart bywa nieaktualny
                    // (zostawal 1 po starym tescie, 0 po naszych dodaniach), wiec liczymy z koszykow i potem go wyrownujemy.
                    uint inCarts = CartAmount(cm, li.ItemID);
                    uint missing = li.Amount > inCarts ? li.Amount - inCarts : 0u;
                    sync[li] = Math.Min(li.Amount, inCarts);
                    if (missing == 0) continue;
                    if (!cm.CanAddMoreItems(li.ItemID, st)) { full++; continue; }

                    uint price = UnitPrice(gm, st, li.ItemID, out uint saved);
                    if (cm.TryGetItem(li.ItemID, st, out var existing) && existing != null)
                    {
                        existing.Amount += missing;
                    }
                    else
                    {
                        var ci = new Il2CppCMS.UI.Logic.Shop.Cart.Containers.ShopCartItem
                        {
                            ItemID = li.ItemID,
                            Amount = missing,
                            ShopType = st,
                            Price = price,
                            SavedMoney = saved,
                        };
                        cm.AddToCart(ci.Cast<Il2CppCMS.UI.Logic.Shop.Cart.Containers.IShopCartItem>());
                    }
                    sync[li] = Math.Min(li.Amount, inCarts + missing);
                    lines++;
                    pieces += (int)missing;
                    total += (long)price * missing;
                    added.Add($"{li.ItemID} x{missing}");
                }
                catch (Exception ex) { Log.Warning($"[TheBucket] Shop list: {li?.ItemID} failed: {ex.Message}"); }
            }

            // Odswiezenie koszyka w UI gry; to tez przelicza InCart na liscie zakupow (try_cart_add2)
            try { pp.shopCart.UpdateItems(st); } catch (Exception ex) { Log.Warning($"[TheBucket] Shop list: cart refresh failed: {ex.Message}"); }
            // Licznik "w koszyku" na liscie gry = to, co naprawde lezy w koszykach (po odswiezeniu, ktore moze go przeliczyc)
            int fixedCounters = 0;
            foreach (var kv in sync)
            {
                try { if (kv.Key.InCart != kv.Value) { kv.Key.InCart = kv.Value; fixedCounters++; } } catch { }
            }

            Log.Msg($"[TheBucket] Shop list -> cart ({st}): {lines} line(s), {pieces} piece(s), {total} CR; skipped tires/rims/plates {special}, cart full {full}, list counters fixed {fixedCounters}; [{string.Join(", ", added)}]");
            string msg = lines == 0
                ? "Nothing to add: no parts from your shopping list are sold here, or they are already in the cart."
                : $"Added {pieces} part(s) from your shopping list to the cart ({total} CR).";
            if (special > 0) msg += $" {special} tire, rim or plate entry(s) need to be added by hand.";
            if (full > 0) msg += $" {full} part(s) did not fit in the cart.";
            GameUI.Popup($"<color={(lines > 0 ? "#60e080" : "#ffb060")}>{msg}</color>");
        }

        // Sztuki danej czesci we wszystkich koszykach (cartItems: wszystkie sklepy)
        private static uint CartAmount(Il2CppCMS.UI.Logic.Shop.Cart.ShopCartManager cm, string id)
        {
            uint n = 0;
            try { foreach (var c in cm.cartItems) if (c != null && c.ItemID == id) n += c.Amount; } catch { }
            return n;
        }

        // Cena za sztuke (ShopCartItem.Price to cena jednostkowa: 2 x 245 = 490, try_cart_price) z rabatem gry, gdy przedmiot go ma
        private static uint UnitPrice(Il2Cpp.GameManager gm, Il2CppCMS.UI.Logic.ShopType st, string id, out uint saved)
        {
            saved = 0;
            int catalog = 0;
            try { var prop = Il2CppCMS.Core.GameInventory.Instance?.GetItemProperty(id); if (prop != null) catalog = prop.Price; } catch { }
            int price = catalog;
            try
            {
                var dm = gm.ShopDiscountManager;
                if (dm != null && dm.ItemHasDiscount(st, id))
                {
                    float d = dm.GetDiscount(st);
                    if (d > 1f) d /= 100f; // ? jednostka rabatu (ulamek czy procent) niepotwierdzona: rabatu nie bylo przy tescie
                    price = Mathf.RoundToInt(catalog * (1f - Mathf.Clamp01(d)));
                }
            }
            catch { }
            saved = (uint)Math.Max(0, catalog - price);
            return (uint)Math.Max(0, price);
        }
    }
}
