# Harmonogram prac zespołu

## Etapy projektu (przegląd ogólny)

| Data | Etap | Zakres | Status |
|------|------|--------|--------|
| 10.2026 | Organizacja projektu | Pomysł, cel projektu, zespół i podział ról, repozytorium, diagram przypadków użycia | ✅ Zaliczone |
| 10.2026 | Modelowanie | Diagram klas (model domenowy), diagram sekwencji (przepływ z LLM/Wolfram Alpha) | ✅ Zaliczone |
| 10.2026 – 11.2026 | Wybór technologii i konfiguracja repo | Ustalenie stacku (.NET 8 + React + SQLite), szkielet repo, pipeline CI/CD, CodeRabbit | ✅ Zaliczone |
| 11.2026 – 27.01.2027 | Iteracja 1 — implementacja podstawowa | Baza zadań i działów, rejestracja/logowanie (JWT), upload zadania, spięcie Frontend ↔ Backend | 🔄 W toku |
| 17.02.2027 – 17.03.2027 | Iteracja 2 — integracje i społeczność | Kategoryzacja przez LLM, kalkulator (Wolfram Alpha), rozwiązania, komentarze, oceny (1–5), panel moderatora | ⏳ Zaplanowane |
| 24.03.2027 – 14.04.2027 | RELEASE — stabilizacja i finalizacja | Testy integracyjne i akceptacyjne, poprawki UX/RWD, dokumentacja, Code Freeze, wydanie `v1.0.0` | ⏳ Zaplanowane |

## Szczegółowy harmonogram zajęć (Styczeń – Kwiecień 2027)

| # | Data | Etap | Zakres do realizacji (kamień milowy) | Status |
|---|------|------|--------------------------------------|--------|
| 1 | 13.01.2027 | Iteracja 1 | Kontrakty DTO/interfejsy integracji (LLM, Wolfram), `AuthController` z lokalnym JWT i seedem demo, widok logowania/rejestracji, testy kontrolerów w MSTest | ⏳ Zaplanowane |
| 2 | 20.01.2027 | Iteracja 1 | `WolframAlphaService` + `IntegrationsController`, edycja/usuwanie własnych zadań (`PUT`/`DELETE`), CRUD działów moderatora, pierwsze spięcie „Bazy zadań” z API (`fetch`), testy Auth/Moderacji | ⏳ Zaplanowane |
| 3 | 27.01.2027 | Iteracja 1 | **MVP przed feriami:** profil i własne zadania ucznia, obsługa blokady konta, spięcie logowania/wylogowania i formularza „Dodaj zadanie” z API, zamknięcie Iteracji 1 | ⏳ Zaplanowane |
| 4 | 17.02.2027 | Iteracja 2 | `LlmCategorizationService` (REST + fallback) i dopasowanie rozwiązań, `RozwiazaniaController`, zakładka „Kalkulator” podpięta pod API, testy serwisów integracyjnych | ⏳ Zaplanowane |
| 5 | 24.02.2027 | Iteracja 2 | Automatyczna kategoryzacja LLM przy zgłaszaniu zadania, endpointy komentarzy i ocen (1–5, unikalność), widok szczegółów zadania z rozwiązaniami, testy unikalności ocen | ⏳ Zaplanowane |
| 6 | 03.03.2027 | Iteracja 2 | Weryfikacja realnych kluczy API (User Secrets), paginacja w `GET /api/zadania`, ocenianie/komentowanie i wynik kategoryzacji LLM w UI, wyniki scenariuszy testowych | ⏳ Zaplanowane |
| 7 | 10.03.2027 | Iteracja 2 | Rozszerzenie CI o raport testów, rozbudowany seed demo (12–15 zadań z rozwiązaniami), widok „Mój profil / Moje zadania”, przygotowanie scenariuszy akceptacyjnych | ⏳ Zaplanowane |
| 8 | 17.03.2027 | Iteracja 2 | **Feature Complete:** Panel Moderatora w UI (zadania, konta, działy), globalna obsługa błędów API (`ProblemDetails`), pełna weryfikacja wymagań, zamknięcie Iteracji 2 | ⏳ Zaplanowane |
| 9 | 24.03.2027 | RELEASE | Testy integracyjne od zera na czystej bazie SQLite, zgłaszanie i naprawa błędów `[BUG]`, paginacja i responsywność (RWD) na froncie | ⏳ Zaplanowane |
| 10 | 31.03.2027 | RELEASE | Odświeżenie eksportów `.png` diagramów UML, finalne `README.md` ze zrzutami ekranu, wykonanie testów akceptacyjnych oraz `docs/samoocena.md` | ⏳ Zaplanowane |
| 11 | 07.04.2027 | RELEASE | **Code Freeze** (wyłącznie krytyczne poprawki `fix:`), zamknięcie otwartych PR/Issues, próba generalna demo i prezentacji końcowej | ⏳ Zaplanowane |
| 12 | 14.04.2027 | RELEASE | **Finał projektu (przed proponowanymi ocenami):** tag wydania `v1.0.0` (GitHub Release), aktualizacja statusów i prezentacja końcowa aplikacji MateMin | ⏳ Zaplanowane |

> **Uwaga:** Między `27.01.2027` a `17.02.2027` przypada przerwa na ferie zimowe (brak nowych obowiązkowych zadań). Ostatnie 2 zajęcia po `14.04.2027` stanowią dodatkowy bufor po wystawieniu proponowanych ocen.

**Legenda statusów:** ✅ Zaliczone · 🔄 W toku · ⏳ Zaplanowane
