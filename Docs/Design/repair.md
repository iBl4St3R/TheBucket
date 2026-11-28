# Repair Table, perki i minigra (E2)

> 2026-11-28. Projekt zaakceptowany przez użytkownika z poprawkami (porażka = złom, koszt rośnie z uszkodzeniem, perk Safety Net). Kod: `RepairPanel.cs`, `Perks.cs`, wspólne UI `TheBucketUi.cs`. Wiedza: `Docs/Research/Scrap.md`.

## 1. Stół

- E na `Repair_Table_1` (stoi w garażu: `Tools/Repair_Table_1(Clone)`, `RepairTable.ForBodyParts = False`). `Body_Repair_Tool_1/2` pomijamy. Podpowiedź "E Use machine" jak przy scrapie.
- Panel "Repair Table" z dwiema zakładkami: **Repair** (karty jak w scrapie) i **Perks** (drzewko).
- Tylko ekwipunek gracza, tylko zwykłe części `Item`, **mechanika i karoseria** (jedyny stół). **Złomu nie naprawiamy** (gra: `IsJunk` = stan poniżej `GlobalData.JunkCondition` 0.2), idzie tylko na scrap. Części 100% nie da się zaznaczyć.
- Naprawa natychmiastowa: sukces = `Condition` 255 (100%).

## 2. Koszt i szansa

- Koszt w scrapie rośnie z uszkodzeniem: `ceil(GetCostToRepairItem × brakujący stan% / 50 × perk)`, minimum 1 (koszt gry 2: 20% → 4, 44% → 3, 80% → 1). Pobierany przy rzucie.
- **Szansa (decyzja użytkownika 2026-11-28 po zrzucie `Docs/screeny/ss1.png`, zastępuje "identyczna szansa"):** start = 50% + perki Precision. **Quick repair** rzuca szansą startową, bez XP. **Tune-up**: każde trafienie w zielony środek (PERFECT) losowo +5..15% szansy i +3 XP, w pomarańczowy bok (GOOD) losowo +1..5% i +1 XP (losowanie: użytkownik 2026-11-28), pudło nic; same PERFECT = 100%. Koszt ten sam.
- **Porażka: scrap przepada, część staje się złomem** (stan 10%). Perk Safety Net: do 10 razy na dzień gry część zostaje na 25%.
- XP gry (`PlayerData.AddPlayerExp`) tylko z Tune-up: sukces 5 + 3 za Perfect + 1 za Good + 10 za Flawless, razy seria (+10% za stopień, do x5, z Rhythm x10), razy Fast Learner (K1); porażka: połowa XP z trafień, seria od zera. Scrap: 2 XP za sztukę + 2 za każdy scrap.

## 3. Perki

- **1 punkt perka na poziom gry:** punkty = `PlayerData.RealPlayerLevel` − 1 (na starcie poziom 1, 0 punktów) minus wydane. ? czy gra pokazuje `RealPlayerLevel` (G18).
- Zapis per zapis gry: `Mods/TheBucket/Profiles/Profile{slot}.txt` (slot i nazwa z `ProfileManager`; inna nazwa profilu na tym slocie = nowe drzewko). Zapis od razu po wyborze perka.
- Ikona scrapu w nagłówkach paneli: sprite gry `scrap_icon` (ta sama, co w menu gry).
- Perki w gałęzi kupowane po kolei. Przycisk "Reset perks" oddaje wszystkie punkty (za darmo).

**Gałąź Thrift (koszt w scrapie)**

| # | Perk | Efekt |
|---|---|---|
| T1 | Penny Pincher | Koszt naprawy -15% |
| T2 | Salvager | Porażka zwraca 50% scrapu |
| T3 | Recycler | Złom daje +50% scrapu (złom daje scrap zawsze od 2026-11-28) |
| T4 | Safety Net | Do 10 razy na dzień gry porażka zostawia część na 25% zamiast złomu (licznik w pliku perków) |
| T5 | Master Mechanic | Koszt naprawy -35% razem z T1; dobre części dają +50% scrapu |

**Gałąź Precision (szansa naprawy, ta sama w Quick i Tune-up)**

| # | Perk | Efekt |
|---|---|---|
| P1 | Steady Hands | +10% szansy |
| P2 | Good Tools | +10% szansy |
| P3 | Gentle Touch | +10% szansy dla części od 50% stanu |
| P4 | Second Opinion | Nieudany rzut powtarzany raz |
| P5 | Expert | +10% szansy |

**Gałąź Technique (minigra Tune-up: łatwiejsze trafienia, więc pośrednio wyższa szansa i XP)**

| # | Perk | Efekt |
|---|---|---|
| K1 | Fast Learner | +25% XP ze scrapu i Tune-up (na początku gałęzi, żeby działał, gdy gracz jeszcze awansuje; użytkownik 2026-11-28) |
| K2 | Wide Focus | Strefy szersze o 35% |
| K3 | Slow Motion | Wskazówka wolniejsza o 30% |
| K4 | Second Chance | Pierwsze pudło w części się nie liczy (uderzenie wraca) |
| K5 | Rhythm | Jedno uderzenie mniej na część, seria do x10 zamiast x5 |

**Zwieńczenia:** Garage Manager (P3 + K3): 20% szans, że naprawa nie kosztuje scrapu (rzut przed płatnością). Junk Whisperer (T3 + P3): każdy złom daje podwójny scrap w 25%.

Razem 17 perków. Szansa maksymalna: 50 + 30 (+10 dla części od 50%), z Second Opinion ok. 96–99%.

Razem 11 perków = 11 poziomów do pełnego drzewka.

## 4. Minigra "Tune-up" (ok. 3–5 s na część)

- Pasek poziomy, wskazówka jeździ tam i z powrotem. Na pasku zielona strefa **Good** ze złotym środkiem **Perfect**. Spacja albo klik = uderzenie.
- Liczba uderzeń zależy od stanu: poniżej 30% 4, poniżej 60% 3, wyżej 2.
- Kolory: **zielony środek = PERFECT, pomarańczowe boki = GOOD**, reszta paska = pudło. Szansa "Repair chance N%" rośnie na żywo, obok "+N XP if repaired". Pod paskiem stała ramka "HOW TUNE-UP WORKS" z zasadami (gracz musi wiedzieć, co daje trafienie).
- Po każdym uderzeniu strefa przeskakuje w losowe miejsce, a wskazówka przyspiesza o 10%: nie da się "wyuczyć" jednego miejsca.
- Droższe części (cena katalogowa) mają węższe strefy: trudność rośnie z wartością.
- Same Perfect = **FLAWLESS**: +10 XP (bez wpływu na szansę i koszt).
- **Seria:** kolejne udane naprawy z rzędu dają +10% XP za każdy stopień (do x5); porażka zeruje serię.
- Na koniec rzut, wynik na całym pasku (zielony "REPAIRED" / czerwony "FAILED"). **Wynik zostaje na ekranie** (użytkownik 2026-11-28): na dole "NEXT PART" (gdy są kolejne części) i "GO BACK"; Spacja / Enter po 0,5 s działa jak NEXT PART / GO BACK. Brak scrapu przerywa serię z komunikatem i GO BACK. Pod paskiem podsumowanie sesji.
- Zaznaczenie kilku kart: minigra idzie po kolei, bez zamykania okna. Quick repair robi wszystkie naraz.
- Nuda z czasem: Quick repair naprawia tak samo, tylko bez XP; gałąź Technique ułatwia i skraca minigrę, seria nagradza grę ręczną.

## 5. Stan (2026-11-28)

E2a i E2b zakodowane razem (kompilacja OK), test G15–G24. Spacja w minigrze: ? czy gra nie skacze postacią przy otwartym panelu. Liczby (koszty, szanse, XP, prędkość) do strojenia po teście.

## 6. Etapy implementacji (pierwotny plan)

1. E2a: panel Repair (karty, koszt, Quick repair, XP), podpowiedź, zapis perków, zakładka Perks.
2. E2b: minigra i seria.
3. Test, strojenie liczb (koszty, szanse, XP) po rozgrywce.
