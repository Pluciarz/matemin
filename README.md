# MateMin

[![CI Pipeline](https://github.com/Pluciarz/matemin/actions/workflows/ci.yml/badge.svg)](https://github.com/Pluciarz/matemin/actions/workflows/ci.yml)

## Cel projektu
Celem projektu jest zaprojektowanie i implementacja aplikacji wspierającej
uczniów w przygotowaniach do matury z matematyki — bazy zadań maturalnych
wraz z rozwiązaniami, wzorowanej na matemaks.pl.

Projekt obejmuje:
- Bazę zadań maturalnych podzieloną na działy tematyczne
- Możliwość wyszukiwania i przeglądania zadań wg kryteriów
- Automatyczną kategoryzację zgłaszanych zadań przy pomocy modelu LLM
- Kalkulator matematyczny oparty o Wolfram Alpha API
- Konta użytkowników — komentowanie i ocenianie rozwiązań
- Moderację treści dodawanych przez użytkowników

## Technologie
- **Backend:** ASP.NET Core Web API (.NET 8, C#) + Entity Framework Core
- **Frontend:** React + TypeScript (Vite)
- **Baza danych:** SQLite
- **Integracje zewnętrzne:** Model LLM (kategoryzacja zadań), Wolfram Alpha API (kalkulator)

## Zespół i podział ról
- **Magda Kaczorowska:** Backend — API i baza danych (ASP.NET Core Web API, model EF Core)
- **Jan Rampalski:** Frontend (React + TypeScript)
- **Adam Dąbrowski:** Backend — integracje zewnętrzne (Model LLM, Wolfram Alpha API) + repozytorium i CI/CD
- **Adam Lewandowski:** Backend — logika domenowa (moderacja, statusy zadań, zarządzanie kontami)
- **Maciej Radlak:** Testy i dokumentacja

## Dokumentacja projektu
Szczegółowe informacje znajdują się w folderze `docs/`:
- 📅 [Harmonogram prac](docs/harmonogram.md)
- 📋 [Wymagania funkcjonalne i niefunkcjonalne](docs/wymagania.md)
- ✅ [Scenariusze testowe](docs/scenariusze-testowe.md)
- 🗂️ [Diagramy (use case, klasy, sekwencji)](docs/diagrams/)

## Struktura repozytorium
```
matemin/
├── .github/
│   ├── ISSUE_TEMPLATE/
│   │   ├── bug.md
│   │   ├── config.yml
│   │   └── nowa-funkcjonalnosc.md
│   ├── workflows/
│   │   └── ci.yml
│   └── pull_request_template.md
├── docs/
│   ├── diagrams/
│   │   ├── use-case-diagram.drawio
│   │   ├── use-case-diagram.png
│   │   ├── class-diagram.drawio
│   │   ├── class-diagram.png
│   │   ├── sequence-diagram.drawio
│   │   └── sequence-diagram.png
│   ├── harmonogram.md
│   ├── scenariusze-testowe.md
│   └── wymagania.md
├── backend/          # ASP.NET Core Web API (.NET 8 + EF Core + SQLite)
├── frontend/         # React + TypeScript (Vite)
├── Tests/            # Testy jednostkowe (.NET 8)
├── MateMin.slnx
├── .coderabbit.yaml
├── .gitignore
└── README.md
```

## Uruchomienie projektu

**Wymagania:**
- .NET 8 SDK (backend i testy)
- Node.js 18+ oraz npm (frontend)

### 1. Backend (ASP.NET Core Web API)
```bash
cd backend
dotnet restore
dotnet ef database update
dotnet run
```
Po uruchomieniu API oraz dokumentacja Swagger UI będą dostępne pod adresem: `http://localhost:5000/swagger`.
Baza danych SQLite (`matemin.db`) zostanie utworzona automatycznie w katalogu `backend/`.

Trasy `/api/Moderacja` wymagają tokenu dostępu JWT z rolą `Moderator`.
Ustaw `Jwt__Authority` na adres HTTPS zaufanego wystawcy publikującego metadane OpenID Connect
i `Jwt__Audience` na identyfikator tego API w polu `aud` tokenu. Wystawca musi umieszczać
rolę w polu `role` lub `roles`. API weryfikuje tokeny, a ich wystawianie należy do dostawcy
tożsamości. Udostępniaj trasy moderacji przez HTTPS i przesyłaj token w nagłówku
`Authorization: Bearer …`. Bez konfiguracji wystawcy i odbiorcy trasy moderacji nie przyjmą tokenów.

### 2. Testy jednostkowe
```bash
cd ..
dotnet test Tests/MateMin.Tests/MateMin.Tests.csproj
```

### 3. Frontend (React + Vite)
```bash
cd frontend
npm install
npm run dev
```
Aplikacja frontendowa będzie dostępna pod adresem: `http://localhost:5173`.

## Pipeline
Repozytorium wykorzystuje **GitHub Actions** (`.github/workflows/ci.yml`) do automatycznej weryfikacji kodu przy każdym pushu na gałąź `main` oraz w każdym Pull Requeście:
1. **Backend & Testy (.NET 8):** Pobranie zależności (`dotnet restore`), kompilacja projektu API (`dotnet build --configuration Release`) oraz uruchomienie testów jednostkowych (`dotnet test`).
2. **Frontend (React + TypeScript):** Czysta instalacja pakietów (`npm ci`), kontrola typów kompilatora TypeScript (`tsc -b`) oraz budowanie paczki produkcyjnej Vite (`npm run build`).

## Komunikacja
- **Messenger:** Bieżąca komunikacja zespołu
- **GitHub Issues:** Zarządzanie zadaniami
- **GitHub Projects:** Tablica Kanban do śledzenia postępów w sprintach
- **Pull Requests:** Wprowadzanie zmian z obowiązkowym code review (wspieranym przez CodeRabbit)
