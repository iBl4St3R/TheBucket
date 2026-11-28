// PartsUnlocker.cs
using MelonLoader;
using System;
using UnityEngine;

namespace TheBucket
{
    // ════════════════════════════════════════════════════════════════
    //  PARTS UNLOCKER: odblokowuje "Available only as a used part".
    //  Patchuje PartProperty.Availability (OnlyUsed -> Always) dla czesci aktualnej strony sklepu
    //  przy otwarciu strony ORAZ przy zmianie sklepu albo filtra (inne auto w Body Shop), potem
    //  przerysowuje karty (PartsPage.UpdateItems). Wczesniej karty zostawaly "unavailable" do
    //  ponownego otwarcia sklepu, choc dalo sie je kupic (uzytkownik 2026-11-28, potwierdzone w grze).
    // ════════════════════════════════════════════════════════════════
    internal class PartsUnlocker
    {
        private static MelonLogger.Instance Log => Melon<TheBucketPlugin>.Logger;

        private Il2CppCMS.UI.Logic.Shop.Pages.PartsPage _page;
        private float _nextLookup;
        private bool _wasActive;
        private Il2CppCMS.UI.Logic.ShopType _lastShop;
        private IntPtr _lastFilter;

        // wywolywac co klatke z OnUpdate()
        public void Tick()
        {
            if (_page == null)
            {
                if (Time.unscaledTime < _nextLookup) return;
                _nextLookup = Time.unscaledTime + 1f;
                TryResolvePage();
                if (_page == null) return;
            }

            try
            {
                bool active = _page.gameObject.activeInHierarchy;
                if (!active) { _wasActive = false; return; }

                // Otwarcie strony albo zmiana sklepu / filtra (Body Shop dla innego auta) = nowe czesci do odblokowania
                var shop = _page.ShopType;
                var filter = _page.ShopFilter;
                IntPtr filterPtr = filter != null ? filter.Pointer : IntPtr.Zero;
                if (!_wasActive || shop != _lastShop || filterPtr != _lastFilter)
                {
                    _wasActive = true;
                    _lastShop = shop;
                    _lastFilter = filterPtr;
                    TryUnlockCurrentPage();
                }
            }
            catch (Exception ex)
            {
                Log.Warning($"[PartsUnlocker] Tick err: {ex.Message}");
                _page = null; // strona mogla zostac zniszczona: szukamy od nowa
            }
        }

        // reset przy zaladowaniu sceny garazu, zeby wymusic ponowne szukanie strony sklepu
        public void OnSceneReset()
        {
            _page = null;
            _nextLookup = 0f;
            _wasActive = false;
            _lastFilter = IntPtr.Zero;
        }

        private void TryResolvePage()
        {
            try
            {
                var sw = UnityEngine.Object.FindObjectOfType<Il2CppCMS.UI.Windows.ShopWindow>(true);
                _page = sw != null ? sw.partsPage : null;
            }
            catch (Exception ex) { Log.Warning($"[PartsUnlocker] Resolve err: {ex.Message}"); }
        }

        private void TryUnlockCurrentPage()
        {
            try
            {
                var provider = _page.ItemProvider;
                var filter = _page.ShopFilter;
                var shop = _page.ShopType;
                if (provider == null || filter == null) return; // bez filtra (auto / silnik) nie ruszamy calego katalogu

                int changed = 0;
                for (byte category = 0; category < 16; category++)
                {
                    var items = provider.GetItems("", shop, category, filter);
                    if (items == null || items.Count == 0) continue;
                    foreach (var si in items)
                    {
                        var pp = si?.TryCast<Il2Cpp.PartProperty>();
                        if (pp != null && pp.Availability == Il2Cpp.PartAvailability.OnlyUsed)
                        {
                            pp.Availability = Il2Cpp.PartAvailability.Always; // tylko w pamieci, nigdy odwrotnie (zasada 5)
                            changed++;
                        }
                    }
                }

                if (changed > 0)
                {
                    // Karty sa juz narysowane ze stara dostepnoscia: przerysowanie strony
                    try { _page.UpdateItems(); } catch (Exception ex) { Log.Warning($"[PartsUnlocker] UpdateItems err: {ex.Message}"); }
                    try { _page.shopList?.UpdateItems(shop); } catch { }
                    Log.Msg($"[PartsUnlocker] Unlocked {changed} part(s) in {shop} shop, page refreshed.");
                }
            }
            catch (Exception ex) { Log.Warning($"[PartsUnlocker] Unlock err: {ex.Message}"); }
        }
    }
}
