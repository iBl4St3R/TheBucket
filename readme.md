# TheBucket

> Scrap, repair, wash, repaint and buy your shopping list in one go. *Car Mechanic Simulator 2027 Demo*

![logo](logo.png)

**Version 2.0.0** · [Changelog](CHANGELOG.md) · MIT

---

## What is TheBucket?

The Car Mechanic Simulator 2027 demo has no Garage Manager, so there is no way to scrap junk or repair parts. TheBucket brings those services back with its own panels, right on the machines that already stand in your garage.

| Feature | How |
|---|---|
| **Scrap Salvage** | E on the Scrap Salvage machine: turn inventory parts into scrap and XP |
| **Repair Table** | E on the Repair Table (parts): repair parts for scrap, Quick repair or Tune-up minigame, perk tree |
| **Bulk shopping list** | Press 1 in any game shop: your shopping list goes into the cart |
| **Wash and paint** | E on a Bucket of Water or Spray Paint can near the car |
| **Body Shop unlocker** | "Only as used" parts can be bought new, automatically |

The hint bar at the bottom of the screen shows which key to press when something can be used.

---

## Requirements

- Car Mechanic Simulator 2027 Demo
- [MelonLoader v0.7.2+](https://melonwiki.xyz/#/?id=automated-installation)
- [_CMS2026_UITK_Framework **v0.4.1+**](https://www.nexusmods.com/carmechanicsimulator2026/mods/5)

---

## Scrap Salvage

- Every part from your **inventory** is a card with picture, condition and scrap value.
- Select cards (or **Select all** / **Select junk**), filter All / Junk / Good, press **SCRAP**.
- Junk parts always give scrap, good parts give more and ask for a second click.
- Scrapping gives game XP.

## Repair Table

- Repairs any inventory part that is not junk (mechanical and body parts). Junk (below 20%) can only be scrapped.
- Costs scrap; more damage costs more. Success = 100%, failure = the part becomes junk.
- **QUICK REPAIR**: all selected parts at once with the starting chance (50% plus perks), no XP.
- **TUNE-UP**: stop the needle on the bar for each part.
  - Green center (PERFECT): +5 to 15% repair chance, +3 XP
  - Orange edge (GOOD): +1 to 5% repair chance, +1 XP
  - Elsewhere (MISS): nothing
  - Worse parts need more hits (2 to 4). All PERFECT = guaranteed repair. A streak of successful repairs gives bonus XP.

### Perks

One perk point per game level. 17 perks in three branches plus two capstones:

| Branch | Focus |
|---|---|
| **Thrift** | Cheaper repairs, scrap back on failure, more scrap from junk, Safety Net, Master Mechanic |
| **Precision** | Repair chance, Second Opinion (a failed roll is rolled once more) |
| **Technique** | Tune-up: more XP, wider zones, slower needle, Second Chance, fewer hits |
| **Capstones** | Garage Manager (free repairs sometimes), Junk Whisperer (double scrap from junk) |

Perks are saved per save slot in `Mods/TheBucket/Profiles/` and can be reset for free.

## Bulk shopping list

In any game shop press **1**: every part from your shopping list that the current shop page sells goes into the cart, in the missing amount. Works in the engine shop for the selected engine. Parts already in another shop's cart are not added twice. Tires, rims and plates still need to be added by hand.

## Wash and paint

Buy **Bucket 2** (bucket of water) or **Spray Paint** in the Decorations and Tools shop, place it within 5 metres of the car and press **E** on it.

- **Wash (free)**: removes all dirt and dust.
- **Paint (1000$)**: factory palette colours with live preview; closing without confirming reverts the colour after 5 seconds.

## Body Shop unlocker

Parts marked "Available only as a used part" become available as new whenever you open the Body Shop for a car, also when you switch cars.

---

## Installation

1. Install [MelonLoader v0.7.2](https://melonwiki.xyz/#/?id=automated-installation).
2. Put [_CMS2026_UITK_Framework v0.4.1+](https://www.nexusmods.com/carmechanicsimulator2026/mods/5) into `Mods/`.
3. Put `TheBucket.dll` into `Mods/`.

Updating from 1.x: replace the DLL.

## Known Limitations

- Garage only.
- Scrap and repair use parts in your **inventory**, not in storage. Engines, wheels and other groups must be taken apart first.
- Bulk buying skips tires, rims and license plates.
- Wash and paint need the car within 5 metres; colours come from the factory palette only.

---

## License

MIT. Do whatever you want with it.

*Built on [CMS2026 UITK Framework](https://github.com/iBl4St3R/_CMS2026_UITK_Framework), the community UI library for CMS mods.*
*Made by **Blaster***
