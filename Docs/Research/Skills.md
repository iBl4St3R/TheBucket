# Umiejętności gracza (skills) w CMS 2027 Demo

Sprawdzone 2026-11-30 skryptem `Scripts/probe_skills.cs`.

- Dane: `Il2CppCMS.Core.GameInventory.Instance.PlayerSkillsProvider.SkillsData` (`List<PlayerSkillData>`, ładowane asynchronicznie, `DataLoaded`).
- System: `Il2CppCMS.Player.Skills.PlayerSkillSystem` (MonoBehaviour): `AvailablePoints`, `GetCurrentSkillLevel(id)`, `CanUnlock(id)` → `CanUnlockResult` (`Yes, AlreadyUnlocked, CheckFailed, MissingPoints, AdditionalRequirement, Demo`), `UnlockSkill(id)`, `GetSkillValue(id)`.
- Blokada demo: `PlayerSkillData.availableInDemo` (pole z setterem). `false` → `CanUnlock = Demo`. TheBucket ustawia `true` w pamięci (`SkillsUnlocker.cs`).

| ID | Nazwa w UI | Poziomy | Demo |
|---|---|---|---|
| `car_initial_examine` | First Glance | 5 | nie → odblokowane przez TheBucket |
| `fast_examine` | Visual Inspection | 5 | nie → odblokowane przez TheBucket |
| `fast_mount` | | 5 | tak |
| `fast_partremove` | | 5 | tak |
| `inventory_capacity` | | 5 | tak |
| `case_for_order_chance`, `case_in_junkyard_barn` | | 1 | nie |
| `estimate_car_price`, `junkyard_discount`, `oem_refresh_rate`, `order_bonus_chance`, `order_cr_bonus`, `order_xp_bonus`, `pile_search_speed` | | 3 | nie |

? Czy efekt odblokowanych umiejętności działa w demie (G43).
