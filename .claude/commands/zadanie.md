Przeczytaj Docs/ZADANIE.md i wykonaj opisane tam zadania zgodnie z CLAUDE.md.

- Pierwsza linia pliku w nawiasach kwadratowych `[ … ]` to wiadomość ode mnie (moimi słowami, co robimy). Czytaj ją pierwszą i nigdy jej nie zmieniaj ani nie usuwaj; resztę pliku tworzysz i aktualizujesz Ty.
- Najpierw krótko wypisz plan: co zrobisz i które pliki ruszysz. Jeśli coś jest niejasne albo wymaga mojej decyzji, zapytaj, zanim zaczniesz zmieniać kod.
- Jeśli zadanie odwołuje się do testu, przeczytaj MelonLoader/Latest.log (ścieżka w CLAUDE.md) grepem po słowach z opisu, po `[TheBucket]`, `[probe]`, `[CMS2027_Simple__Console]` i numerach goali oraz odpowiedzi UA: / OUA: w Docs/playtestGoals.md.
- Gdy zachowania gry nie da się ustalić z sygnatur, najpierw poszukaj odpowiedzi w hubie (`find.sh`, sekcja AgentHub w CLAUDE.md). Gdy jej nie ma, napisz skrypt REPL w Scripts/ (C:\Users\usmat\source\repos\GlideRail\Docs\Research\Repl.md), sprawdź go `bash Scripts/_check.sh Scripts/<nazwa>.cs` i uruchom go sam przez Agent Bridge (`game.sh eval`, sekcja "Test w grze" w CLAUDE.md), gdy `game.sh status` daje `inGame:true`. Gdy gra nie odpowiada, daj mi pełną komendę `runfile C:\Users\usmat\source\repos\TheBucket\Scripts\<nazwa>.cs`. Przed skryptem zmieniającym stan gry zapytaj.
- Przed oddaniem zmian w kodzie uruchom `bash Scripts/_build_check.sh`.
- Do każdej zmiany zachowania dopisz goal w Docs/playtestGoals.md (zasady na górze pliku). Zmiana w pobieraniu pieniędzy albo w `PaintPanel` = goal na kontrakt (1000$ dopiero po "PAINT", podgląd cofa się po zamknięciu).
- Jeśli zadanie wymaga zmiany w innym repo (Framework, Konsola, GlideRail), nie edytuj go: wyślij prośbę przez hub (`Requests/<Repo>/TheBucket_<temat>.md`, sekcja AgentHub w CLAUDE.md), dopisz linię w Docs/BACKLOG.md (do kogo i plik) i wspomnij o niej w raporcie.
- Na koniec dopisz w Docs/ZADANIE.md sekcję "## Wynik": zmienione pliki (1 linia na plik), nowe komendy konsoli, nowe skrypty REPL i numery nowych goali.
- Zaktualizuj Docs/BACKLOG.md: odhacz zrobione, dopisz nowe znaleziska.
- Po etapie czekaj na "dalej".
