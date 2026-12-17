# Changelog

## 2.1.1 (2026-12-17)

Fixed: Scrap Salvage could scrap good parts when you only wanted to scrap junk (reported on Nexus, thanks johniq2011). Scrapping only junk did work, but the buttons were confusing: after "Select all", the "Select junk" button kept every part selected, and a quick double click on SCRAP also clicked CONFIRM. Both are fixed now.

* Scrap Salvage: "Select junk" now selects only junk parts. Before, it added junk to the current selection, so after "Select all" it still scrapped every part.
* Scrap Salvage: CONFIRM ignores clicks for 1 second after it appears, so a quick double click on SCRAP no longer scraps good parts.
* Scrap Salvage: without CONFIRM only junk parts are scrapped; a part that is no longer junk is kept.

## 2.1.0 (2026-12-02)

* Repair Table: new Options page (Perks tab) with a repair limit: 100% (default), Easy 90 to 100%, Medium 80 to 90%, Hard 70 to 80%.
* Repair Table: lower repair limit means cheaper repairs; parts already at the limit cannot be selected.
* Repair Table: body parts (doors, hood, fenders, bumpers) now really reach 100% after repair (dents were left before).
* Skills First Glance and Visual Inspection are unlocked in the demo.
* Optional Simple Console command addscrap [amount] adds or removes scrap.
* Body Shop unlocker no longer freezes the game for several seconds when opening the Body Shop with many modded cars installed (one quick pass over the parts catalog instead of repeated shop queries).
* Body Shop unlocker now also unlocks body tuning parts, so all "Available only as a used part" parts in the Body Shop can be bought new.
* Body Shop unlocker unlocks the parts of all cars at once on the first Body Shop visit, later visits are instant.

## 2.0.0 (2026-11-29)

Big update for **Car Mechanic Simulator 2027 Demo**. TheBucket now brings back the core Garage Manager services the demo is missing: scrapping, repairing parts and buying your shopping list in one go.

**Requires _CMS2026_UITK_Framework 0.4.1 or newer.**

New Features
* **Scrap Salvage machine.** Look at the Scrap Salvage machine in your garage and press E. Pick parts from your inventory and turn them into scrap. Junk parts always give scrap, good parts give more. Scrapping gives game XP. Good parts ask for a second click to confirm.
* **Repair Table.** Look at the Repair Table (parts) and press E. Repair any part from your inventory that is not junk, mechanical and body parts alike. Repairs cost scrap; more damage costs more. A repaired part goes to 100%, a failed repair turns the part into junk.
* **Tune-up minigame.** Stop the needle on the bar: the green center (PERFECT) adds 5 to 15% repair chance, the orange edge (GOOD) adds 1 to 5%. All PERFECT hits guarantee the repair. Tune-up gives XP and builds a repair streak for bonus XP. The result stays on screen until you click NEXT PART or GO BACK.
* **Quick repair.** Repairs all selected parts at once with your starting chance, without the minigame and without XP.
* **Perk tree.** One perk point per game level, 17 perks in three branches: Thrift (scrap cost and salvage), Precision (repair chance) and Technique (Tune-up), plus two capstones. Perks are saved per save slot and can be reset for free.
* **Buy your shopping list in one go.** In any game shop press 1 to add every part from your shopping list that this shop page sells, in the missing amount. Works in the engine shop too (parts of the selected engine). Parts already in another shop's cart are not added twice.
* **Key hints.** The framework hint bar shows "E Wash car", "E Paint car", "E Use machine" and "1 Add shopping list to cart" when they can be used.

Changes
* Ported to Car Mechanic Simulator 2027 Demo (new car lookup and money API).
* Body Shop parts unlocker now refreshes the shop page right away (parts no longer show "unavailable" until you reopen the shop) and also works when you switch to another car without closing the shop.
* Wash and paint panels and popups use plain text instead of emoji, which showed as empty boxes.

Bug Fixes
* Painting could be applied for free if taking the money failed. Now nothing is painted unless the 1000$ is paid.

## 1.1.0

* Added automatic Body Shop parts unlocker: parts marked "Available only as a used part" are unlocked for purchase as new whenever you open the Body Shop for a car.

## 1.0.0

* Initial release: wash the car with a Bucket of Water, repaint it with a Spray Paint Can from the factory palette with live preview.
