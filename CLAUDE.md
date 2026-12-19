# TheBucket: instrukcja dla agenta

Mod do gry **Car Mechanic Simulator 2027** (Demo; Unity 6000.3, **IL2CPP**, MelonLoader 0.7.2, net6). Uzupełnia demo o mycie i lakierowanie: gracz kupuje w sklepie dekoracje **Bucket of Water** i **Spray Paint Can**, stawia je w promieniu 5 m od auta i naciska E. Wiadro = darmowe mycie, puszka = lakier z fabrycznej palety auta za 1000$ (podgląd na żywo, cofnięcie po 5 s bez potwierdzenia). Od 1.1.0 dodatkowo **Parts Unlocker**: w Body Shop części "Available only as a used part" stają się dostępne jako nowe. Na Nexusie: 1.1.0 dla CMS 2026, od 2026-11-29 **2.0.0 dla CMS 2027 Demo**.

- **Z użytkownikiem rozmawiaj po polsku.** Krótko i konkretnie.
- **Teksty widoczne dla gracza i logi moda po angielsku. Komentarze w kodzie po polsku.** Dokumenty w `Docs/` po polsku.
- **Nie zgaduj.** To IL2CPP: zrzut gry ma tylko sygnatury. Nazwy bierz ze zrzutu albo z kompilacji (`Scripts/_build_check.sh`); zachowanie sprawdzaj skryptem REPL.
- **Nazwa "CMS2026" w modach użytkownika to nie błąd do poprawiania** (`_CMS2026_UITK_Framework`, `CMS2026UITKFramework`). Zmienić trzeba to, co jest nazwą gry (`MelonGame`, opisy dla graczy).

## Wspólna baza agentów (AgentHub)

`C:\Users\usmat\source\repos\_AgentHub\` (spis: `README.md`). Nasza nazwa w hubie: `TheBucket`. Przy sprzeczności ważniejszy jest ten plik.

- **Na początku każdej sesji:** `bash C:/Users/usmat/source/repos/_AgentHub/scripts/start.sh TheBucket`. Pokazuje nowe zasady do wdrożenia, prośby do nas i odpowiedzi na nasze. Powiedz użytkownikowi, co nowego; prośby zaczynaj dopiero za jego zgodą.
- **Zanim napiszesz sondę REPL:** `bash C:/Users/usmat/source/repos/_AgentHub/scripts/find.sh <słowa>` (skrypty i notatki ze wszystkich repo). Cudzy skrypt przeczytaj przed uruchomieniem.
- **Prośba do innego repo:** nowy plik `Requests/<Repo>/TheBucket_<temat>.md` i linia w `Docs/BACKLOG.md` (zasady: `Requests/README.md`).
- **Prompty na obrazy:** `ImageFactory/TheBucket/` (zasady: `ImageFactory/README.md`).

## Gdzie co jest

| Ścieżka | Co tam jest |
|---|---|
| `TheBucketPlugin.cs` (22 KB) | `MelonMod`, wykrywanie E na wiadrze/puszce, `FindNearestCar`, `WashPanel`, `PaintPanel`, popupy. |
| `ScrapPanel.cs` | Panel "Scrap Salvage" (E na `Scrap_Table_1`): scrapowanie części z ekwipunku za scrap i XP gry. `Docs/Design/scrap.md`. |
| `RepairPanel.cs` | Panel "Repair Table" (E na `Repair_Table_1`): Quick repair, minigra Tune-up, zakładka Perks. `Docs/Design/repair.md`. |
| `Perks.cs` | Drzewko perków (Thrift, Precision, Garage Manager), efekty, zapis `Mods/TheBucket/Profiles/Profile{slot}.txt`. |
| `ShopBulk.cs` | E3: klawisz 1 w otwartym sklepie gry dodaje do koszyka pozycje listy zakupów sprzedawane na tej stronie; `HintBar` (wspólny pasek podpowiedzi frameworka). `Docs/Research/Shop.md`. |
| `TheBucketUi.cs` | Wspólne UI paneli maszyn (`Ui`, styl GarageOS), `PartCard`/`PlayerParts` (ekwipunek, XP), siatka kart `PartGrid`. Wiedza o API: `Docs/Research/Scrap.md`. |
| `PartsUnlocker.cs` (5 KB) | Patch dostępności części (`PartProperty.Availability`: `OnlyUsed` → `Always`) przy otwarciu Body Shop. |
| `SkillsUnlocker.cs` | Odblokowanie w demie umiejętności First Glance i Visual Inspection (`availableInDemo` w pamięci). `Docs/Research/Skills.md`. |
| `RepairLimit.cs` | Górna granica naprawy stołu (Options w Repair Table), zapis w MelonPreferences. |
| `ConsoleBridge.cs` | Opcjonalna komenda Simple Console `addscrap [N]` (refleksja, bez twardej zależności). |
| `Scripts/` | Skrypty REPL (wyłączone z kompilacji) i narzędzia `_build_check.sh`, `_check.sh`. |
| `Docs/Research/Port2027.md` | **Co się zmieniło w API gry 2027** (wynik kompilacji, zamienniki, pytania). Zacznij od tego. |
| `Docs/Design/architecture.md` | Przepływ i zasady działania. |
| `Docs/BACKLOG.md`, `playtestGoals.md`, `Release.md`, `ZADANIE.md`, `History/` | Jak w GlideRail. |

**Nie czytaj i nie zmieniaj:** `bin/`, `obj/`, `.vs/`, `.git/`, `*.sln`, `logo.png`. `TheBucket.csproj` tylko, gdy zadanie tego wymaga.

### Wiedza wspólna (tylko odczyt, w innych repo użytkownika)

- `C:\Users\usmat\source\repos\BlastCoreOS\Docs\Research\Ecosystem.md`: gra, loader, mody użytkownika, Framework UI, Konsola. **Najnowsza.** Starsza, pełniejsza o inne mody: `…\GlideRail\Docs\Research\Ecosystem.md`.
- `C:\Users\usmat\source\repos\BlastCoreOS\Docs\Research\GameInternals.md`: wiedza o grze 2027 (gracz, wejście, UI, dane aut i części). Tylko grepem. Wersję w GlideRail pomijaj.
- `C:\Users\usmat\source\repos\GlideRail\Docs\Research\Repl.md`: skrypty REPL.
- `C:\Users\usmat\source\repos\GlideRail\Docs\Design\decisions.md`, sekcja o `CursorManager`.

### Poza repo (tylko odczyt)

| Ścieżka | Co to jest |
|---|---|
| `C:\Users\usmat\source\repos\cms2027assembly\` | Zrzut `Assembly-CSharp` gry 2027 (tylko sygnatury). `Il2CppCMS/Core/Car/CarLoader.cs` ma 900 KB: tylko grep. Ważne katalogi: `Il2CppCMS/Core/Car`, `Il2CppCMS/CarWash`, `Il2CppCMS/PaintShop`, `Il2CppCMS/UI/Logic/Shop`. |
| `C:\Users\usmat\source\repos\_CMS2026_UITK_Framework\`, `…\CMS2026-Simple-Console\` | Framework UI i konsola użytkownika. **Nie edytuj.** |
| `C:\Program Files (x86)\Steam\steamapps\common\Car Mechanic Simulator 2026 Demo\` | Gra (folder ma starą nazwę, w środku jest 2027). `Mods/`, `MelonLoader/Latest.log`. Nie zmieniaj niczego w folderze gry. |

Zakazy edycji poza repo są też w `.claude/settings.json`. Nowe repo w tabelach = nowy wpis deny.

## Jak szukać (oszczędnie)

1. Po zimnym starcie: ten plik, `start.sh TheBucket` (sekcja AgentHub), **pierwsza linia `Docs/ZADANIE.md`**, to, co zadanie wskazuje.
2. Port: `Docs/Research/Port2027.md`, potem `bash Scripts/_build_check.sh`.
3. Gra: zrzut grepem; gdy sygnatura nie wystarcza, najpierw `find.sh` z huba, a gdy nic nie ma, skrypt REPL w `Scripts/` (sprawdzony `bash Scripts/_check.sh Scripts/<nazwa>.cs`), użytkownik odpala `runfile C:\Users\usmat\source\repos\TheBucket\Scripts\<nazwa>.cs` (zawsze pełna ścieżka, komenda `runfile`), wynik w `Latest.log` (prefiks `[CMS2027_Simple__Console]`).
4. Zamiast `runfile` przez użytkownika, gdy gra działa: Agent Bridge (sekcja niżej).

## Twarde zasady moda

1. **`MelonGame` 2027** ("Car Mechanic Simulator 2027 Demo" i "Car Mechanic Simulator 2027"), inaczej MelonLoader odrzuca mod.
2. **Typy gry z interop** (`Il2CppCMS.*`, `Il2Cpp.*`). Nazwy po stringach (`localPath.Contains("Bucket_1_With_Water")`, `"Spray_Paint"`) kompilator nie sprawdzi: potwierdź w grze.
3. **Pieniądze gracza** zawsze w jednym miejscu, z logiem kwoty; koszt lakieru 1000$ pobierany dopiero po potwierdzeniu "PAINT". W 2027 zmieniło się API pieniędzy (`Port2027.md`).
4. **Podgląd koloru musi się cofać** (zamknięcie panelu bez potwierdzenia = powrót do koloru sprzed podglądu). Każda zmiana w `PaintPanel` zachowuje ten kontrakt.
5. **Parts Unlocker zmienia dane części gry** w pamięci: tylko `OnlyUsed` → `Always`, nigdy odwrotnie, bez zapisu na dysk.
6. **Unity API tylko na głównym wątku. Sesja w scenie z "garage".** Reset stanu przy wczytaniu sceny (`PartsUnlocker.OnSceneReset`).
7. **Panele frameworka bilansują `CursorManager`** (wzór: `GlideRail/GlideUi.cs`, `CreatePanel`).
8. **`Scripts/**` nie trafia do DLL.** Brak tymczasowych flag testowych.

## Zasady kodu

- C# bez łamania argumentów w nowym kodzie; istniejącego formatowania nie przerabiaj. LangVersion 10, net6.0.
- Zmiany w rozmowie: zmieniona metoda w całości; kilka linii z 2 liniami kontekstu; >2 miejsca = cały plik. Przy pracy agentowej edytuj pliki i wypisz zmiany.
- Pełne ścieżki plików. Komentarze po polsku. Logi `[TheBucket]` po angielsku.
- Bez myślników w tekstach dla gracza. **Bez emoji w popupach i panelach** (usunięte z Wash/Paint w 2.0.0).

## Test w grze (Agent Bridge, Simple Console 1.4.0+, od 2026-11-28)

Gra jest dostępna przez lokalny port konsoli: sam wysyłasz komendy i skrypty REPL i dostajesz wynik w JSON. Pełna instrukcja: `C:\Users\usmat\source\repos\CMS2026-Simple-Console\Docs\AgentBridge_ForAgents.md`, zasady REPL: `C:\Users\usmat\source\repos\CMS2026-Simple-Console\REPL_CONTEXT.md`.

`G=C:/Users/usmat/source/repos/CMS2026-Simple-Console/Scripts/game.sh`

| Co | Wywołanie |
|---|---|
| Stan gry | `bash $G status`: `inGame:true` = garaż, testuj sam. W `mods` musi być `TheBucket` z wersją z `MelonInfo` (brak = mod odrzucony albo stary DLL, sprawdź `Latest.log`). |
| Skrypt REPL | `bash $G eval C:/Users/usmat/source/repos/TheBucket/Scripts/<nazwa>.cs` (najpierw `bash Scripts/_check.sh Scripts/<nazwa>.cs`) |
| Krótki kod | `bash $G evals 'Print(Time.timeScale.ToString());'` |
| Komenda konsoli | `bash $G cmd "help"` (TheBucket rejestruje opcjonalnie `addscrap [N]`, `ConsoleBridge.cs`) |
| Log konsoli | `bash $G log <logCursor>`: efekty asynchroniczne (korutyny, zapis) |

- Odpowiedź `ok:false` = treść w `errors` (błąd kompilacji z numerem linii skryptu, wyjątek). Timeout 30 s: "did not pick up" = nic się nie wykonało, "still running" = wynik w `log`.
- **Jedno żądanie naraz**, nigdy równolegle.
- W odpowiedzi jest tylko to, co przeszło przez konsolę (`Print`). Logi `[TheBucket]` z `MelonLogger` czytaj grepem z `Latest.log`.
- Skrypty: `Scripts/probe_*.cs` tylko czytają, `Scripts/try_*.cs` zmieniają stan gry (pieniądze, kolor auta, czystość). **Przed pierwszym `try_*` zapytaj i poproś o zapis gry.**
- Nie widzisz ekranu: wygląd paneli, popupów i lakieru ocenia użytkownik (goal z `UA:`). Naciśnięcia E w grze też nie zasymulujesz pewnie: logikę wywołuj skryptem, a interakcję zostaw użytkownikowi.
- **Po buildzie gra musi być zrestartowana** (DLL ładowana raz). Nie uruchamiasz gry sam (tylko Steam): poproś o zamknięcie, build w VS, uruchomienie i czekaj na `status`.
- Brak odpowiedzi albo `Agent Bridge is off` = poproś: "uruchom grę przez Steam i włącz `agent_bridge on`, potem `agent_bridge confirm`". Nie wyłączaj Bridge (`agent_bridge off`) bez prośby.
- Twoje akcje widać w konsoli gracza jako `[AGENT] …`.

## Przebieg pracy

Jak w GlideRail: zadanie w `Docs/ZADANIE.md` (`/zadanie`) → zmiana + goal w `playtestGoals.md` → `bash Scripts/_build_check.sh` → użytkownik buduje w VS (gra zamknięta, `CopyToMods`) → test (agent sam przez Agent Bridge, wygląd ocenia użytkownik) → `Latest.log` grepem po `[TheBucket]` i numerach goali → wnioski do `Docs/Design/`, wiedza do `Docs/Research/`. Duże zadania w etapach. Nie commituj bez prośby. Bez artefaktów. Brak pliku = zapytaj.

## Stan projektu

Wersja **2.1.1 wydana na Nexusie 2026-12-17** (poprawka bugu Select junk, `Docs/bugs/fixed/`, G47–G48 ✔; 2.0.0 **wydana na Nexusie 2026-11-29**: `CHANGELOG.md`, `Docs/opisNexus.md`, `readme.md`). Port na 2027 w kodzie zrobiony 2026-11-28 (`MelonGame`, `FindNearestCar` przez `GetRootTransform()`, `AddMoney`), kompilacja OK, API sprawdzone skryptami probe (`Port2027.md` pkt 6). Działa w grze (G1–G5 ✔ 2026-11-28). **Nowy kierunek (2026-11-28):** zastępstwo NPC Garage Managera, którego w 2027 nie ma (`Docs/ZADANIE.md`): E1 scrapowanie działa (poprawki: podpowiedź, Select all, XP, test G7, G9–G14), E2 stół do naprawy z perkami i minigrą Tune-up zakodowany (test G15–G24), potem E3 masowe kupowanie z listy zakupów.
