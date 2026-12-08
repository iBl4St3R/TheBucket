# Architektura TheBucket

> Odtworzone z kodu i opisu Nexusa 2026-11-20 (wersja 1.1.0). Aktualizuj przy zmianach.

## Przepływ

1. `OnSceneWasInitialized` w scenie z "garage": budowa `WashPanel` i `PaintPanel`, reset `PartsUnlocker`.
2. `OnUpdate`: Escape zamyka panele; E → obiekt pod celownikiem z `GameScript` → pełna ścieżka hierarchii:
   - zawiera `Bucket_1_With_Water` → najbliższe auto w 5 m → `WashPanel.OpenFor(car)`;
   - zawiera `Spray_Paint` → najbliższe auto w 5 m → `PaintPanel.OpenFor(car)`;
   - brak auta → popup "No car nearby".
3. `PartsUnlocker.Tick`: przy otwarciu Body Shop (albo zmianie auta lub filtra) jeden przebieg po `GameInventory.PartPropertyList`: części z `ShopName` `BodyShop` i `BodyTuningShop` przechodzą z `OnlyUsed` na `Always`; strona przerysowuje się tylko, gdy coś się zmieniło.

## Zasady działania (z opisu na Nexusie)

- Działa tylko w garażu (nie na parkingu ani drodze).
- Auto w promieniu 5 m od przedmiotu.
- Mycie darmowe: usuwa brud, kurz.
- Lakier tylko z fabrycznej palety auta (bez własnego RGB). Klik w próbkę = podgląd na żywo. Zamknięcie bez potwierdzenia = powrót koloru po 5 s. "PAINT (-1000$)" pobiera opłatę od razu, bez zwrotu.
- Parts Unlocker działa automatycznie: pierwsze wejście w Body Shop po wczytaniu garażu odblokowuje części wszystkich aut naraz (jeden log `Unlocked N part(s)`), kolejne nic nie zmieniają. **Nie wołać `ItemProvider.GetItems` w pętli:** każde wywołanie przegląda cały katalog (~450 ms przy 27 tys. wpisów z ImportAnyCar); 16 takich wywołań zawieszało grę na ~7 s (naprawione i potwierdzone w grze 2026-12-08).

## Zależności

- `_CMS2026_UITK_Framework` (twarda): panele.
- Gra: `GameScript` (raycast), `CarLoader`, `CarLoaderOnCar` (usunięte w 2027), `CarLoaderExtension`, `CarDebug`, `SharedGameDataManager`, `UIManager`, `PartsPage`, `PartProperty`, `PartAvailability`.
- Bez Simple Console.

## Błąd przeciągania okien frameworka 0.4.0 (2026-11-28, G26)

Diagnoza `Scripts/probe_drag.cs` (log `[drag]`): `UIPanel.HandleDrag` uznaje kliknięcie na przycisk X za chwycenie paska tytułu (`inTitle` obejmuje przyciski), X ukrywa panel w tej samej klatce, a `OnUpdate` wychodzi przy `!_visible`, więc `GetMouseButtonUp` nie zeruje `_dragging`. Po ponownym otwarciu pierwszy klik przesuwa okno o stary offset (prawa krawędź pod kursor, `y` przycięte do `Screen.height - height`). Dotyczy każdego okna frameworka z przyciskiem w tytule, także w innych modach.

Naprawione w frameworku 0.4.1 (2026-11-28, zgłoszenie w repo frameworka: `_CMS2026_UITK_Framework/Docs/FrameworkDragBug.md`): ukrycie panelu zeruje `_dragging`, przyciski tytułu nie zaczynają przeciągania. Obejście `Ui.ResetDrag` usunięte z TheBucket; **TheBucket wymaga frameworka 0.4.1+**.
