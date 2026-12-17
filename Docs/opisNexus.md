[center][img]https://img.shields.io/badge/Version-2.1.1-blue?style=for-the-badge[/img]  [img]https://img.shields.io/badge/License-MIT-green?style=for-the-badge[/img] [url=https://github.com/iBl4St3R/TheBucket][img]https://img.shields.io/badge/GitHub-Source%20Code-181717?style=for-the-badge&logo=github[/img][/url] [/center]

[center][size=6][b]TheBucket[/b][/size]
[color=#2266cc][i]Scrap, repair, wash, repaint and buy your shopping list in one go[/i][/color]
[color=#2266cc][i]Car Mechanic Simulator 2027 Demo[/i][/color][/center]
[center][color=#2266cc][i][img width=780]https://staticdelivery.nexusmods.com/mods/9031/images/12/12-1777065043-448998004.gif[/img][/i][/color]
[b][color=#00ff00][size=4]2.1.0: Scrap Salvage, Repair Table with a Tune-up minigame and perks, bulk shopping list[/size][/color][/b][/center]
[line]

[size=4][b]What is TheBucket?[/b][/size]

The Car Mechanic Simulator 2027 demo has no Garage Manager, so there is no way to scrap junk or repair parts. TheBucket brings those services back with its own simple panels, right on the machines that already stand in your garage:

[list]
[*][b]Scrap Salvage[/b]: turn parts from your inventory into scrap.[/*]
[*][b]Repair Table[/b]: spend scrap to repair parts, with a quick Tune-up minigame and a perk tree.[/*]
[*][b]Bulk shopping list[/b]: press 1 in a shop to put your whole shopping list into the cart.[/*]
[*][b]Wash and paint[/b]: a Bucket of Water washes the car, a Spray Paint can repaints it.[/*]
[*][b]Body Shop unlocker[/b]: parts sold "only as used" can be bought new.[/*]
[/list]
When you can use something, the hint bar at the bottom of the screen tells you which key to press.

[line]

[size=4][b]Roadmap[/b][/size]
One shared roadmap for all my CMS2027 mods. The picture shows the current stage, click it to open the full interactive roadmap.
[center][url=https://ibl4st3r.github.io/CMS2027ModdingRoadmap/Roadmap.html][img]https://raw.githubusercontent.com/iBl4St3R/CMS2027ModdingRoadmap/refs/heads/main/GLOBAL.png[/img][/url]
[url=https://ibl4st3r.github.io/CMS2027ModdingRoadmap/Roadmap.html][b]Open the roadmap[/b][/url][/center]

[line]

[size=4][b]Requirements[/b][/size]

[list]
[*]Car Mechanic Simulator 2027 Demo[/*]
[*]MelonLoader v0.7.2+ ([url=https://www.nexusmods.com/carmechanicsimulator2026/articles/23]Installation Guide[/url])[/*]
[*][url=https://www.nexusmods.com/carmechanicsimulator2026/mods/5]_CMS2026_UITK_Framework[/url] [b]v0.4.1 or newer[/b][/*]
[/list]
[line]

[size=4][b]Scrap Salvage[/b][/size]

The Scrap Salvage machine already stands in your garage (you can also buy one in the Tools shop). Look at it and press [b]E[/b].

[img width=593]https://staticdelivery.nexusmods.com/mods/9031/images/12/12-1795902104-1205492013.png[/img]

[list]
[*]You see every part from your [b]inventory[/b] as a card with its picture, condition and how much scrap it gives.[/*]
[*]Click cards to select them, or use [b]Select all[/b] / [b]Select junk[/b]. Filters: All, Junk, Good.[/*]
[*][b]Junk[/b] parts (red cards) always give scrap. [b]Good[/b] parts give more, and ask for a second click to confirm.[/*]
[*]Scrapping gives game [b]XP[/b].[/*]
[/list]
[img width=646]https://staticdelivery.nexusmods.com/mods/9031/images/12/12-1795901420-1596344705.png[/img]

[line]

[size=4][b]Repair Table[/b][/size]

Look at the [b]Repair Table (parts)[/b] in your garage and press [b]E[/b].

[img width=464]https://staticdelivery.nexusmods.com/mods/9031/images/12/12-1795901563-369423444.png[/img]

[list]
[*]Repair any part from your inventory that is not junk: mechanical and body parts alike. Junk (below 20%) can only be scrapped.[/*]
[*]A repair costs [b]scrap[/b]. The more damaged the part, the more it costs.[/*]
[*]A repaired part goes to [b]100%[/b]. A failed repair turns the part into junk.[/*]
[*]The card shows the cost and your starting chance (50% plus perks).[/*]
[/list]
[b]Two ways to repair:[/b]
[list]
[*][b]QUICK REPAIR[/b]: all selected parts at once with your starting chance. No XP.[/*]
[*][b]TUNE-UP[/b]: a short minigame for each part. It raises your chance and gives XP.[/*]
[/list]
[size=3][b]Tune-up minigame[/b][/size]

A white needle runs along a bar. Press [b]Space[/b] (or click the bar) to stop it:

[list]
[*][color=#3dbe4e][b]Green center = PERFECT[/b][/color]: +5 to 15% repair chance, +3 XP[/*]
[*][color=#e0a030][b]Orange edge = GOOD[/b][/color]: +1 to 5% repair chance, +1 XP[/*]
[*][color=#d9483b][b]Anywhere else = MISS[/b][/color]: nothing[/*]
[/list]
Worse parts need more hits (2 to 4). After each hit the zone jumps somewhere else and the needle gets faster. All PERFECT hits guarantee the repair. Successful repairs in a row build a streak that gives bonus XP. The result stays on screen until you click [b]NEXT PART[/b] or [b]GO BACK[/b].

[img width=469]https://staticdelivery.nexusmods.com/mods/9031/images/12/12-1795901619-1224914414.png[/img]

[size=3][b]Perks[/b][/size]

You get [b]one perk point for every game level[/b]. Learn perks on the Perks tab, in order within each branch:

[list]
[*][b]Thrift[/b] (scrap cost): cheaper repairs, half the scrap back on a failed repair, more scrap from junk, Safety Net (10 times a day a failed repair leaves the part at 25% instead of junk), Master Mechanic.[/*]
[*][b]Precision[/b] (repair chance): up to +30% chance, +10% more for parts at 50% or better, Second Opinion (a failed roll is rolled once more).[/*]
[*][b]Technique[/b] (Tune-up): +25% XP, wider zones, slower needle, the first miss does not count, one hit less and a longer streak.[/*]
[*][b]Capstones[/b]: Garage Manager (20% chance a repair costs no scrap) and Junk Whisperer (junk can give double scrap).[/*]
[/list]
Perks are saved separately for each save slot. You can reset them for free at any time.

[line]

[size=4][b]Buy your shopping list in one go[/b][/size]

Open any shop in the game and press [b]1[/b]. Every part from your shopping list that this shop page sells goes into the cart, in the missing amount.

[img width=525]https://staticdelivery.nexusmods.com/mods/9031/images/12/12-1795901709-984367757.png[/img]

[list]
[*]Works in the engine shop too: you get the parts of the selected engine.[/*]
[*]Parts already in another shop's cart are not added twice.[/*]
[*]Tires, rims and license plates still need to be added by hand.[/*]
[/list]
[line]

[size=4][b]Wash and paint[/b][/size]

Buy a [b]Bucket 2[/b] (bucket of water) or a [b]Spray Paint[/b] can in the Decorations and Tools shop, put it within [b]5 metres[/b] of the car and press [b]E[/b] on it.

[img width=651]https://staticdelivery.nexusmods.com/mods/9031/images/12/12-1777065785-1855166512.jpg[/img]

[list]
[*][b]Wash (free)[/b]: removes all dirt and dust instantly.[/*]
[*][b]Paint (1000$)[/b]: pick a colour from the car's factory palette and see it live on the car. Close without confirming and the colour goes back after 5 seconds.[/*]
[/list]
[line]

[size=4][b]Body Shop parts unlocker[/b][/size]

Parts marked "Available only as a used part" are unlocked for purchase as new whenever you open the Body Shop for a car. Nothing to click, it just works, also when you switch cars.

[line]

[size=4][b]Installation[/b][/size]

[b]Step 1: Install MelonLoader[/b]
Download and install [url=https://melonwiki.xyz/#/?id=automated-installation]MelonLoader v0.7.2[/url]. ([url=https://www.nexusmods.com/carmechanicsimulator2027/articles/23]Installation Guide[/url])

[b]Step 2: Install UITK Framework[/b] [color=#e8a020][b](Required, v0.4.1+)[/b][/color]
Download [url=https://www.nexusmods.com/carmechanicsimulator2027/mods/5]_CMS2026_UITK_Framework[/url] and place the DLL into your [font=Courier New]Mods/[/font] folder.

[b]Step 3: Install TheBucket[/b]
Place [font=Courier New]TheBucket.dll[/font] into your [font=Courier New]Mods/[/font] folder.

[code]
Game Folder
Mods
_CMS2026_UITK_Framework.dll
TheBucket.dll
TheBucket/Profiles/   (created by the mod, your perks)[/code]
Updating from 1.x: just replace the DLL.

[line]

[size=4][b]Known Limitations[/b][/size]

[list]
[*]Works only in the garage.[/*]
[*]Scrapping and repairing use parts in your [b]inventory[/b], not in storage.[/*]
[*]Engines, wheels and other part groups cannot be scrapped or repaired, take them apart first.[/*]
[*]Bulk buying skips tires, rims and license plates.[/*]
[*]Wash and paint need the car within 5 metres of the item. Paint colours come from the car's factory palette only.[/*]
[/list]
[line]

[size=4][b]License[/b][/size]
This mod is released under the [b]MIT License[/b]. Do whatever you want with it.

[center]Built on [url=https://github.com/iBl4St3R/_CMS2026_UITK_Framework]CMS2027 UITK Framework[/url], the community UI library for CMS mods.[/center]

[center]Made by [b]Blaster[/b][/center]
