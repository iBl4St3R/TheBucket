// PartsUnlocker.cs
using MelonLoader;
using System;
using System.Reflection;
using UnityEngine;

namespace TheBucket
{
    // ════════════════════════════════════════════════════════════════
    //  PARTS UNLOCKER — odblokowuje "Available only as a used part"
    //  Patchuje PartProperty.Availability (OnlyUsed -> Always) za kazdym
    //  razem gdy gracz otworzy Body Shop dla danego auta.
    // ════════════════════════════════════════════════════════════════
    internal class PartsUnlocker
    {
        private static readonly BindingFlags Flags =
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

        private Il2CppCMS.UI.Logic.Shop.Pages.PartsPage _page;
        private bool _wasActive;

        // wywolywac co klatke z OnUpdate()
        public void Tick()
        {
            if (_page == null)
            {
                TryResolvePage();
                if (_page == null) return;
            }

            bool isActiveNow = _page.gameObject.activeInHierarchy;

            // wykryj moment otwarcia sklepu (false -> true)
            if (isActiveNow && !_wasActive)
            {
                TryUnlockCurrentCar();
            }

            _wasActive = isActiveNow;
        }

        // reset przy zaladowaniu sceny garazu, zeby wymusic ponowna probe FindObjectsOfType
        public void OnSceneReset()
        {
            _page = null;
            _wasActive = false;
        }

        private void TryResolvePage()
        {
            try
            {
                var pages = UnityEngine.Object.FindObjectsOfType<Il2CppCMS.UI.Logic.Shop.Pages.PartsPage>(true);
                if (pages == null || pages.Length == 0) return;

                foreach (var pg in pages)
                {
                    var provider = pg.GetType().GetProperty("itemsProvider", Flags)?.GetValue(pg);
                    if (provider != null) { _page = pg; break; }
                }
            }
            catch (Exception ex)
            {
                Melon<TheBucketPlugin>.Logger.Warning($"[PartsUnlocker] Resolve err: {ex.Message}");
            }
        }

        private void TryUnlockCurrentCar()
        {
            try
            {
                var pageType = _page.GetType();
                var provider = pageType.GetProperty("itemsProvider", Flags)?.GetValue(_page);
                var shopFilter = pageType.GetProperty("shopFilter", Flags)?.GetValue(_page);
                var shopTypeValue = pageType.GetProperty("ShopType", Flags)?.GetValue(_page);

                if (provider == null || shopFilter == null || shopTypeValue == null) return;

                MethodInfo getItemsMethod = null;
                foreach (var m in provider.GetType().GetMethods(Flags))
                {
                    if (m.Name == "GetItems" && m.GetParameters().Length == 4) { getItemsMethod = m; break; }
                }
                if (getItemsMethod == null) return;

                int changed = 0;
                for (byte category = 0; category < 16; category++)
                {
                    var result = getItemsMethod.Invoke(provider, new object[] { "", shopTypeValue, category, shopFilter });
                    if (result == null) continue;

                    var countProp = result.GetType().GetProperty("Count");
                    int count = (int)countProp.GetValue(result);
                    if (count == 0) continue;

                    var getItemMethod = result.GetType().GetMethod("get_Item", new Type[] { typeof(int) });
                    for (int i = 0; i < count; i++)
                    {
                        var it = getItemMethod.Invoke(result, new object[] { i });
                        var itPtrProp = it.GetType().GetProperty("Pointer", Flags);
                        IntPtr itPtr = (IntPtr)itPtrProp.GetValue(it);
                        var pp = new Il2Cpp.PartProperty(itPtr);

                        if (pp.Availability == Il2Cpp.PartAvailability.OnlyUsed)
                        {
                            pp.Availability = Il2Cpp.PartAvailability.Always;
                            changed++;
                        }
                    }
                }

                if (changed > 0)
                {
                    Melon<TheBucketPlugin>.Logger.Msg($"[PartsUnlocker] Odblokowano {changed} czesci.");

                    // wymus odswiezenie ikon w UI
                    var shopListProp = pageType.GetProperty("shopList", Flags);
                    var shopList = shopListProp?.GetValue(_page);
                    var updateMethod = shopList?.GetType().GetMethod("UpdateItems", Flags);
                    updateMethod?.Invoke(shopList, new object[] { shopTypeValue });
                }
            }
            catch (Exception ex)
            {
                Melon<TheBucketPlugin>.Logger.Warning($"[PartsUnlocker] Unlock err: {ex.Message}");
            }
        }
    }
}