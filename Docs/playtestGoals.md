# Goale do sprawdzenia w grze

## Zasady

- Jeden goal = jedno lub dwa zdania: co zrobić w grze i co ma się stać.
- `UA:` na końcu = potrzebna odpowiedź użytkownika (wpisuje ją po dwukropku). `OUA:` = wystarczy `MelonLoader/Latest.log` (agent sprawdza grepem; użytkownik może dopisać uwagi).
- Numeracja ciągła od G1, numerów nie używamy ponownie. Nowy goal dostaje "Następny numer" i podbija go.
- Goal działa: usuń go, wniosek do `Docs/Design/` albo `Docs/Research/`. Nie działa: poprawka z nowym goalem albo wpis w `Docs/BACKLOG.md`. Brak danych: zostaje.
- Przed testem: zamknij grę, zbuduj w VS (DLL kopiuje się sam), uruchom grę.

Następny numer: **G46**


## E1 Scrap (2026-11-28)

- **G7** Klik na kartę zaznacza ją zieloną ramką, drugi klik odznacza; filtry All / Junk / Good i "Select junk" działają, pasek stanu pokazuje sumę scrapu. UA:
- **G9** Zaznacz dobrą część i SCRAP: przycisk zmienia się na czerwony "CONFIRM", bez drugiego kliku po 5 s wraca do "SCRAP" i nic nie znika; drugi klik w czasie scrapuje. UA:
- **G10** Czy gra gdzieś pokazuje stan scrapu po scrapowaniu (pasek statystyk, menu pauzy)? UA:
- **G11** ESC i X zamykają panel; po zamknięciu kursor i sterowanie wracają do gry. UA:

## E1 poprawki (2026-11-28)

- **G12** Patrzysz na `Scrap_Table_1`: na dole ekranu w pasku frameworka pojawia się "E Use machine", po odwróceniu wzroku znika, przy otwartym panelu też nie ma. UA:
- **G13** Stopka panelu: przyciski "Select all", "Select junk", "Unselect", "SCRAP" mieszczą się i są czytelne; "Select all" zaznacza wszystkie karty z filtra. UA:
- **G14** Scrapowanie daje XP gry: w logu `[TheBucket] Scrap: ... +N XP`, popup "+N XP", pasek XP gry rośnie. Jaki poziom pokazuje gra? UA:

## E2 Repair Table, perki, Tune-up (2026-11-28)

- **G15** Patrzysz na `Repair_Table_1`: w pasku "E Use machine"; E otwiera panel "Repair Table" z zakładkami Repair i Perks; w logu `[TheBucket] Repair panel opened: ... level L, perks S/T`. Na `Body_Repair_Tool` nic. UA:
- **G16** Karty: złom czerwony z "Junk: scrap only" i nie da się go zaznaczyć (komunikat w stopce); dobre części z kosztem w scrapie i szansą ("4 scrap, 50% chance"); koszt większy przy gorszym stanie. UA:
- **G17** QUICK REPAIR: scrap spada o koszt, część 100% albo złom (10%), **bez XP**, log `[TheBucket] Repair (quick): <id> A% -> B% chance C% cost K OK/FAIL`. Bez scrapu: "skipped (not enough scrap)". OUA:
- **G18** Poziom: jaki poziom pokazuje gra, a jaki nagłówek panelu ("Level L")? Punkty perków = L − 1. UA:
- **G19** TUNE-UP: ta sama szansa i koszt co Quick (widać "Chance N%"), wskazówka jeździ, Spacja / klik w pasek / HIT; PERFECT +3 XP, GOOD +1 XP, MISS; podgląd "+N XP" rośnie; strefa przeskakuje, wskazówka przyspiesza; wynik REPAIRED/FAILED na pasku i XP; log `Repair (tune-up)`. Szybko i przyjemnie? Spacja nie skacze postacią? UA:
- **G20** Same Perfect: "FLAWLESS +10 XP"; kilka udanych z rzędu: "Streak xN" i więcej XP; porażka zeruje serię i daje połowę XP z trafień. OUA:
- **G21** Cancel i ESC w trakcie Tune-up wracają do kart, bieżąca część bez opłaty. UA:
- **G22** Zakładka Perks: trzy kolumny po 5 perków (Thrift, Precision, Technique) + 2 zwieńczenia na dole, napisy mieszczą się w ramkach; po dodaniu XP (`Scripts/try_add_xp.cs`, za zgodą) punkty rosną, klik kupuje po kolei, "Locked" dla dalszych, Reset oddaje punkty; po restarcie gry perki zostają (plik `Mods/TheBucket/Profiles/Profile{slot}.txt`). UA:
- **G23** Perki działają: Penny Pincher obniża koszt na kartach, Steady Hands podnosi szansę na kartach, Recycler +50% scrapu ze złomu w Scrap Salvage, Fast Learner +25% XP (log), Wide Focus / Slow Motion widać w minigrze, Second Opinion (log "rerolled"), Safety Net zostawia 25%, Garage Manager (log "free (Garage Manager)"). OUA:
- **G24** Naprawiona część po zapisie i wczytaniu gry nadal ma 100% (sprawdź w ekwipunku gry). UA:

## Poprawki (2026-11-28, druga runda)

- **G25** Ikona scrapu z gry (`scrap_icon`) w nagłówku Scrap Salvage i Repair Table, obok "Scrap: N". UA:
- **G27** Okno nie ucieka (framework 0.4.1, bez obejścia w TheBucket): przesuń panel, zamknij go X, otwórz ponownie (E) i kliknij w niego kilka razy (środek i pasek tytułu): zostaje na miejscu. Też Wash i Paint. UA:

## Trzecia runda (2026-11-28)

- **G28** Scrap Salvage: złom daje scrap **zawsze**, około 2x więcej niż wcześniej (karta "N scrap" bez "chance"), dobre części też około 2x; log `[TheBucket] Scrap: ... (junk J, doubled D), +X scrap`. Czy ilość scrapu jest teraz OK? UA:
- **G29** Tune-up: po wyniku (REPAIRED / FAILED) ekran zostaje; na dole "NEXT PART" (gdy są kolejne części) i "GO BACK"; Spacja / Enter po chwili przechodzi dalej; pod paskiem "This session: ...". Przy braku scrapu komunikat i tylko GO BACK. UA:
- **G30** Tune-up po zmianie (ss1): zielony środek, pomarańczowe boki; PERFECT "+15% chance +3 XP", GOOD "+5% chance +1 XP"; "Repair chance N%" rośnie z trafieniami od "Start chance"; same PERFECT = "FLAWLESS repair guaranteed" i zawsze REPAIRED; wynik "REPAIRED/FAILED at N% chance"; ramka "HOW TUNE-UP WORKS" jest czytelna i wszystko tłumaczy. Karty: "N scrap, from M%". UA:
- **G31** Tune-up: PERFECT daje losowo +5..15% ("PERFECT +N% chance"), GOOD +1..5%; ramka zasad pokazuje zakresy. UA:

## E3 Masowe kupowanie (2026-11-28)

- **G32** W otwartym sklepie gry (strona części) w pasku frameworka jest "1 Add shopping list to cart"; po zamknięciu sklepu znika; obok może być "E Use machine" (dwie podpowiedzi naraz). UA:
- **G33** Klawisz 1 w sklepie z pozycjami z listy: do koszyka trafiają te pozycje listy, które sprzedaje ta strona (w sklepie silników: części wybranego silnika), we właściwej ilości i cenie katalogowej; lista gry pokazuje je jako "w koszyku"; popup "Added N part(s) ... (X CR)"; log `[TheBucket] Shop list -> cart (<shop>): ...`. Drugie wciśnięcie: "Nothing to add". Czy klawisz 1 nie robi też czegoś w sklepie gry? UA:
- **G34** Zamówienie koszyka po dodaniu klawiszem 1 przechodzi normalnie (pieniądze, dostawa) i pozycje schodzą z listy zakupów. OUA:


- **G37** Pasek frameworka: patrzysz na wiadro (`Bucket_1_With_Water`) = "E Wash car", na puszkę (`Spray_Paint`) = "E Paint car", na maszyny = "E Use machine"; po odwróceniu wzroku i przy otwartym panelu znika. UA:

## Poprawka karoserii (2026-11-30)

- **G38** Repair Table: część karoserii (drzwi, maska, błotnik, zderzak, klapa) po udanej naprawie (Quick albo Tune-up) ma 100% na karcie i w ekwipunku gry; log `[TheBucket] Repair (...): ... 39% -> 100%`. Wcześniej było `39% -> 39%`, bo zostawało wgniecenie (`Dent`). UA:
- **G39** Z Simple Console: w `help` jest `addscrap`; `addscrap` dodaje 100 scrapu, `addscrap 25` dodaje 25, `addscrap -1000` schodzi najwyżej do 0, `addscrap abc` pokazuje "Usage". Konsola wypisuje "Scrap: A -> B", log `[TheBucket] Cheat addscrap`. Bez konsoli mod działa normalnie (brak błędów w `Latest.log`). UA:

## Limit naprawy i umiejętności demo (2026-11-30)

- **G40** Repair Table, zakładka Perks: na dole mały przycisk "Options" obok "Reset perks"; otwiera listę 4 poziomów (100% default, Easy 90 to 100%, Medium 80 to 90%, Hard 70 to 80%), wybrany podświetlony, "< Perks" wraca. Wybór zostaje po zamknięciu panelu i po restarcie gry (`UserData/MelonPreferences.cfg`, `[TheBucket] RepairLimit`). UA:
- **G41** Przy Medium: udana naprawa daje stan 80 do 90% (karta i ekwipunek gry, także karoseria), log `... repaired, limit Medium rolled N%`; części z 80% i więcej (dolna granica) mają "At repair limit (80%+)" i nie da się ich zaznaczyć; tak samo Easy od 90%, Hard od 70%; koszt niższy niż przy 100%; ramka "HOW TUNE-UP WORKS" pokazuje "Repaired = 80 to 90%". Powrót na 100% przywraca stare zachowanie. UA:
- **G42** Log po wejściu do garażu: `[TheBucket] Skills: 2 skill(s) unlocked for the demo`. W oknie umiejętności gry First Glance i Visual Inspection nie są zablokowane i da się je kupić za punkty. UA:
- **G43** First Glance (1 poziom = 5%): po podejściu do auta część jego części jest od razu sprawdzona. Visual Inspection: sprawdzanie części szybsze. Czy efekty działają w demie? Po zapisie i wczytaniu poziomy zostają. UA:

## Bug "Junk only removes everything" (2026-12-17, 2.1.1, `Docs/bugs/fixed/`)

- **G47** Scrap Salvage: Select all, potem Select junk: zaznaczony zostaje **tylko złom** (licznik "N selected" = liczba czerwonych kart). SCRAP bez CONFIRM, w ekwipunku zostają wszystkie dobre części; log `[TheBucket] Scrap: ... (junk N, good 0, ...) ... kept 0`. UA: ✔ 2026-12-17 działa
- **G48** Zaznacz dobrą część i kliknij SCRAP **dwa razy szybko**: przycisk zostaje na CONFIRM, nic nie znika. Po ponad 1 s klik CONFIRM scrapuje (log `good 1`). Po 5 s bez klika wraca SCRAP. UA: ✔ 2026-12-17 działa
