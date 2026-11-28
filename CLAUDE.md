# TheBucket: instrukcja dla agenta

Mod do gry **Car Mechanic Simulator 2027** (Demo; Unity 6000.3, **IL2CPP**, MelonLoader 0.7.2, net6). Uzupełnia demo o mycie i lakierowanie: gracz kupuje w sklepie dekoracje **Bucket of Water** i **Spray Paint Can**, stawia je w promieniu 5 m od auta i naciska E. Wiadro = darmowe mycie, puszka = lakier z fabrycznej palety auta za 1000$ (podgląd na żywo, cofnięcie po 5 s bez potwierdzenia). Od 1.1.0 dodatkowo **Parts Unlocker**: w Body Shop części "Available only as a used part" stają się dostępne jako nowe. Wydany na Nexusie jako 1.1.0 dla CMS 2026 (strona ukryta od 2026-10-21), **w trakcie portu na 2027**.

- **Z użytkownikiem rozmawiaj po polsku.** Krótko i konkretnie.
- **Teksty widoczne dla gracza i logi moda po angielsku. Komentarze w kodzie po polsku.** Dokumenty w `Docs/` po polsku.
- **Nie zgaduj.** To IL2CPP: zrzut gry ma tylko sygnatury. Nazwy bierz ze zrzutu albo z kompilacji (`Scripts/_build_check.sh`); zachowanie sprawdzaj skryptem REPL.
- **Nazwa "CMS2026" w modach użytkownika to nie błąd do poprawiania** (`_CMS2026_UITK_Framework`, `CMS2026UITKFramework`). Zmienić trzeba to, co jest nazwą gry (`MelonGame`, opisy dla graczy).

## Gdzie co jest

| Ścieżka | Co tam jest |
|---|---|
| `TheBucketPlugin.cs` (22 KB) | `MelonMod`, wykrywanie E na wiadrze/puszce, `FindNearestCar`, `WashPanel`, `PaintPanel`, popupy. |
| `PartsUnlocker.cs` (5 KB) | Patch dostępności części (`PartProperty.Availability`: `OnlyUsed` → `Always`) przy otwarciu Body Shop. |
| `Scripts/` | Skrypty REPL (wyłączone z kompilacji) i narzędzia `_build_check.sh`, `_check.sh`. |
| `Docs/Research/Port2027.md` | **Co się zmieniło w API gry 2027** (wynik kompilacji, zamienniki, pytania). Zacznij od tego. |
| `Docs/Design/architecture.md` | Przepływ i zasady działania. |
| `Docs/BACKLOG.md`, `playtestGoals.md`, `Release.md`, `ZADANIE.md`, `History/` | Jak w GlideRail. |

**Nie czytaj i nie zmieniaj:** `bin/`, `obj/`, `.vs/`, `.git/`, `*.sln`, `logo.png`. `TheBucket.csproj` tylko, gdy zadanie tego wymaga.

### Wiedza wspólna (tylko odczyt, w repo GlideRail)

- `C:\Users\usmat\source\repos\GlideRail\Docs\Research\Ecosystem.md`: gra, loader, mody użytkownika, Framework UI, Konsola.
- `C:\Users\usmat\source\repos\GlideRail\Docs\Research\Repl.md`: skrypty REPL.
- `C:\Users\usmat\source\repos\GlideRail\Docs\Design\decisions.md`, sekcja o `CursorManager`.

### Poza repo (tylko odczyt)

| Ścieżka | Co to jest |
|---|---|
| `C:\Users\usmat\source\repos\cms2027assembly\` | Zrzut `Assembly-CSharp` gry 2027 (tylko sygnatury). `Il2CppCMS/Core/Car/CarLoader.cs` ma 900 KB: tylko grep. Ważne katalogi: `Il2CppCMS/Core/Car`, `Il2CppCMS/CarWash`, `Il2CppCMS/PaintShop`, `Il2CppCMS/UI/Logic/Shop`. |
| `C:\Users\usmat\source\repos\_CMS2026_UITK_Framework\`, `…\CMS2026-Simple-Console\` | Framework UI i konsola użytkownika. **Nie edytuj.** |
| `C:\Program Files (x86)\Steam\steamapps\common\Car Mechanic Simulator 2026 Demo\` | Gra. `Mods/`, `MelonLoader/Latest.log`. Nie zmieniaj niczego w folderze gry. |

## Jak szukać (oszczędnie)

1. Po zimnym starcie: ten plik, **pierwsza linia `Docs/ZADANIE.md`**, to, co zadanie wskazuje.
2. Port: `Docs/Research/Port2027.md`, potem `bash Scripts/_build_check.sh`.
3. Gra: zrzut grepem; gdy sygnatura nie wystarcza, skrypt REPL w `Scripts/` (sprawdzony `bash Scripts/_check.sh`), użytkownik odpala `runfile <pełna ścieżka>`, wynik w `Latest.log`.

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
- Bez myślników w tekstach dla gracza. **Bez emoji w popupach i panelach** (obecne 🪣 🎨 ❌ prawdopodobnie rysują się jako □, `BACKLOG.md`).

## Przebieg pracy

Jak w GlideRail: zadanie w `Docs/ZADANIE.md` (`/zadanie`) → zmiana + goal w `playtestGoals.md` → `bash Scripts/_build_check.sh` → użytkownik buduje w VS (gra zamknięta, `CopyToMods`) → test → `Latest.log` grepem po `[TheBucket]` i numerach goali → wnioski do `Docs/Design/`, wiedza do `Docs/Research/`. Duże zadania w etapach. Nie commituj bez prośby. Bez artefaktów. Brak pliku = zapytaj.

## Stan projektu

Wersja w kodzie **1.1.0** (2026). Port na 2027 nierozpoczęty. Kompilacja względem interopu 2027 (2026-11-20): **2 błędy** (`CarLoaderOnCar` usunięte, `AddMoneyRpc` usunięte). **Otwarte pytanie zasadnicze:** zrzut 2027 ma kod myjni (`Il2CppCMS/CarWash`) i lakierni (`Il2CppCMS/PaintShop`); jeśli demo 2027 je udostępnia, sens moda się zmienia (`Port2027.md` pkt 4).
