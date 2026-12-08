// PartsUnlocker.cs
using MelonLoader;
using System;
using UnityEngine;

namespace TheBucket
{
    // ════════════════════════════════════════════════════════════════
    //  PARTS UNLOCKER: odblokowuje "Available only as a used part".
    //  Patchuje PartProperty.Availability (OnlyUsed -> Always) dla wszystkich czesci Body Shop
    //  (jeden przebieg po GameInventory.PartPropertyList, ShopName "BodyShop" albo "BodyTuningShop")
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
                var shop = _page.ShopType;
                if (shop != Il2CppCMS.UI.Logic.ShopType.Body) return; // Parts Unlocker dotyczy tylko Body Shop (readme, opis Nexus)
                var ppl = Il2CppCMS.Core.GameInventory.Instance?.PartPropertyList;
                if (ppl == null) return;

                // Jeden przebieg po katalogu (~18 ms przy 27 tys. wpisow) zamiast 16 x ItemProvider.GetItems
                // (kazde ~450 ms przy duzym katalogu z ImportAnyCar = zawieszenie ~7 s przy kazdym wejsciu).
                // Odblokowuje od razu czesci Body Shop wszystkich aut; kolejne wejscia znajda 0 i nie przerysowuja strony.
                int changed = 0;
                foreach (var kv in ppl)
                {
                    var pp = kv.Value;
                    // Body Shop pokazuje czesci z ShopName "BodyShop" i "BodyTuningShop" (probe_unlock.cs, 2026-12-08)
                    if (pp != null && (pp.ShopName == "BodyShop" || pp.ShopName == "BodyTuningShop") && pp.Availability == Il2Cpp.PartAvailability.OnlyUsed)
                    {
                        pp.Availability = Il2Cpp.PartAvailability.Always; // tylko w pamieci, nigdy odwrotnie (zasada 5)
                        changed++;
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
