# Yojana Mitra · योजना मित्र

Helps trained village helpers (Sahayaks) in Maharashtra find the government schemes each
family is eligible for, collect the right documents, and track every application until the
benefit arrives. Marathi first, also Hindi and English.

Yojana Mitra guides, prepares and tracks. It does **not** submit applications to government portals.

[![CI](https://github.com/SangitaZare/yojana-mitra/actions/workflows/ci.yml/badge.svg)](https://github.com/SangitaZare/yojana-mitra/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)
![Angular 22](https://img.shields.io/badge/Angular-22-DD0031)
![SQL Server](https://img.shields.io/badge/SQL%20Server-EF%20Core-CC2927)
![Languages](https://img.shields.io/badge/languages-Marathi%20%7C%20Hindi%20%7C%20English-orange)

> **Status: in progress.** Sign-in, family registration, document upload and verification, and scheme import are built and tested.
> Eligibility checks and application tracking are next (see [Roadmap](#roadmap-and-known-limits)).

![Sign-in page in Marathi, with a language switch for English and Hindi](docs/screenshots/login-marathi.png)

| A family's documents (Sahayak) | Verification queue (Supervisor) |
|---|---|
| ![A family profile with consent recorded and two uploaded documents waiting for a check](docs/screenshots/family-documents.png) | ![Supervisor's queue of uploaded documents with View, Verify and Reject buttons](docs/screenshots/verification-queue.png) |

<sub>Screenshots use seeded demo data; the people are fictional. The Eligibility check, Applications and Reports menu items are placeholders for the planned features.</sub>

## Problem it solves

Many rural families miss government schemes they qualify for, because nobody has the time to match each family's details to each
scheme's rules and to gather the right papers. A village helper (Sahayak) can do this, but on paper it is slow and easy to get wrong.
Yojana Mitra gives the helper one place to register families, keep their documents, and (next) see which schemes fit, in the
language the helper works in.

## Features

**Built**
- **Sign-in and roles:** JWT access tokens (15 minutes) with rotating refresh tokens in an httpOnly cookie; Admin, Supervisor and
  Sahayak roles; account lockout after 5 wrong passwords; rate limits on sign-in and import.
- **Permission-driven menu:** the Angular menu is built from the signed-in user's permissions (`/api/auth/me`).
- **Families:** register a household with its members, edit and delete them, and record each person's consent.
- **Documents:** upload a document for a family member (type is checked from the file's first bytes, not its name), view it, and move
  it through a verification queue (verify or reject).
- **Scheme import:** a protected endpoint that loads schemes in bulk.
- **Three languages:** Marathi, Hindi and English, switchable in the app.

**Planned**
- **Eligibility checks:** questions, a rules engine and results per family (the next phase).
- **Application tracking:** follow each application until the benefit arrives.

## Tech stack

| Layer | Technology |
|---|---|
| **Backend** | ASP.NET Core Web API on .NET 10, Clean Architecture, CQRS with MediatR, FluentValidation, AutoMapper, Serilog |
| **Data** | SQL Server with Entity Framework Core and migrations, `rowversion` concurrency tokens |
| **Auth** | JWT bearer tokens, refresh-token rotation, ASP.NET Core Identity password hasher |
| **Frontend** | Angular 22, TypeScript, translations in `frontend/public/i18n/` |
| **Testing** | xUnit (unit and integration, LocalDB), Vitest (frontend), Playwright (end-to-end) |
| **Local services** | Docker Compose: smtp4dev, optional SQL Server, optional Elasticsearch and Kibana |

## Architecture

```mermaid
flowchart LR
    UI["Angular 22 app<br/>(en / mr / hi)"] -- "HTTPS /api + JWT" --> API
    subgraph Backend[".NET 10"]
        API["YojanaMitra.Api<br/>controllers, auth, rate limits"] -- "MediatR commands and queries" --> APP["YojanaMitra.Application<br/>handlers, validators, DTOs"]
        INF["YojanaMitra.Infrastructure<br/>EF Core, file storage, seeding"] --> APP
        APP --> DOM["YojanaMitra.Domain<br/>entities, enums"]
        INF --> DOM
        API --> INF
    end
    INF --> DB[("SQL Server")]
    INF --> FS[["Document files<br/>(outside wwwroot)"]]
```

## Repository layout

```
yojana-mitra/
├── backend/                   .NET 10 solution (YojanaMitra.slnx, global.json)
│   ├── src/
│   │   ├── YojanaMitra.Domain/          entities, enums (no dependencies)
│   │   ├── YojanaMitra.Application/     CQRS handlers, DTOs, validators, scheme import
│   │   ├── YojanaMitra.Infrastructure/  EF Core and migrations, file storage, dev data seeding
│   │   └── YojanaMitra.Api/             controllers, auth, rate limiting, Program.cs
│   └── tests/
│       ├── YojanaMitra.UnitTests/
│       └── YojanaMitra.IntegrationTests/
├── frontend/                  Angular 22 app (+ e2e/ Playwright tests)
├── deploy/                    docker-compose.yml for local services, .env.example
└── docs/                      progress log, screenshots
```

## Prerequisites

| Tool | Version |
|---|---|
| .NET SDK | 10.0.401 or newer 10.0.x (pinned in `backend/global.json`) |
| Node.js | 24.15+ or 26+ (Angular 22 requirement) |
| SQL Server | Local SQL Express (default for dev) or the Docker `sql` profile |
| Docker Desktop | For smtp4dev, and Elasticsearch + Kibana later |

## Run it

**Backend: first-time setup** (from `backend/`):
```powershell
dotnet tool restore                          # installs dotnet-ef (local tool)
dotnet user-secrets set "ConnectionStrings:YojanaMitra" "Server=.\SQLEXPRESS;Database=YojanaMitra;Trusted_Connection=True;TrustServerCertificate=True" --project src/YojanaMitra.Api
dotnet user-secrets set "DevSeed:Password" "<choose a dev password>" --project src/YojanaMitra.Api
dotnet user-secrets set "Jwt:SigningKey" "<random string, at least 32 characters>" --project src/YojanaMitra.Api
dotnet user-secrets set "ImportClient:Username" "scheme-import" --project src/YojanaMitra.Api
dotnet user-secrets set "ImportClient:Password" "<random password>" --project src/YojanaMitra.Api
dotnet user-secrets set "LuckyPenny:LicenseKey" "<free Community key from luckypennysoftware.com>" --project src/YojanaMitra.Api
dotnet ef database update --project src/YojanaMitra.Infrastructure --startup-project src/YojanaMitra.Api
```
One Lucky Penny Community key covers MediatR and AutoMapper (the older `MediatR:LicenseKey` name
still works). Without a key the API still runs in development; it only logs a license warning.

If your API is running while you build, Windows locks `bin/Debug`. Use the Release output instead:
`dotnet test -c Release` and `dotnet ef ... --configuration Release`.
On its first start in Development, the API adds 4 dev users (mobiles 9000000001–04, the dev
password above) and 4 fictional families.

**Backend: every day** (from `backend/`):
```powershell
dotnet build
dotnet test                                  # integration tests use LocalDB: (localdb)\MSSQLLocalDB
dotnet run --project src/YojanaMitra.Api     # http://localhost:5186, health: /health
dotnet ef migrations add <Name> --project src/YojanaMitra.Infrastructure --startup-project src/YojanaMitra.Api --output-dir Persistence/Migrations
```

**Try the API in Swagger** (Development): open http://localhost:5186/swagger →
`POST /api/auth/login` with `{ "mobile": "9000000003", "password": "<dev password>" }` →
copy `accessToken` → **Authorize** → paste → try `GET /api/auth/me`.

| Rule | Value (appsettings.json) |
|---|---|
| Access token lifetime | 15 minutes (`Jwt:AccessTokenMinutes`) |
| Refresh token | 7 days, httpOnly cookie `ym_refresh`, rotated on every use |
| Lockout | 5 wrong passwords → locked 15 minutes (`Auth`) |
| Rate limit | 10 requests / minute / IP on login and import; 60 on refresh (`RateLimiting`) |

**Look at the data:**
```powershell
sqlcmd -S ".\SQLEXPRESS" -E -C -d YojanaMitra -Q "SELECT Code, IsActive FROM Schemes"
```
(`-C` trusts the local server's self-signed certificate.) Or use the VS Code "SQL Server (mssql)"
extension and connect to `.\SQLEXPRESS` with Windows authentication.

**Frontend** (from `frontend/`; start the API first):
```powershell
npm install
npm start                                    # http://localhost:4200
npm test -- --watch=false
$env:E2E_PASSWORD = "<dev password>"          # end-to-end tests in a real Chrome
npm run e2e                                  # headless; starts the API / Angular if not running
npm run e2e:watch                            # visible and slowed down, to watch each step
npx playwright show-report                   # HTML report (screenshots and traces of failures)
```
In development the Angular dev server forwards `/api` and `/health` to the API on port 5186
(`proxy.conf.json`), so the browser sees one origin and the refresh-token cookie works.
Sign in with a dev user (mobile 9000000001 Admin, …02 Supervisor, …03 / …04 Sahayak) and the
dev password. Translations live in `frontend/public/i18n/` (`en.json`, `mr.json`, `hi.json`).

**Local services** (from the repo root, Docker Desktop must be running):
```powershell
docker compose -f deploy/docker-compose.yml up -d                           # smtp4dev (UI: http://localhost:5025)
docker compose -f deploy/docker-compose.yml --profile sql up -d             # + SQL Server on port 14333
docker compose -f deploy/docker-compose.yml --profile observability up -d   # + Elasticsearch :9200, Kibana :5601
```
For the `sql` profile, copy `deploy/.env.example` to `deploy/.env` and set a password first.

## Secrets

Secrets never go in `appsettings.json` or git. Dev uses `dotnet user-secrets`; production uses
environment variables / Azure App Service settings.

## API overview

Everything is under `/api`. Swagger UI (Development only) lists each endpoint with its request and response.

| Group | Endpoints |
|---|---|
| **Auth** | `POST /api/auth/login`, `POST /api/auth/refresh`, `POST /api/auth/logout`, `GET /api/auth/me` (user and menu) |
| **Households** | `GET`, `POST /api/households`; `GET`, `PUT`, `DELETE /api/households/{id}`; `POST /api/households/{id}/members`; `GET /api/households/{id}/documents` |
| **People** | `PUT /api/people/{id}`, `POST /api/people/{id}/consent`, `POST /api/people/{id}/documents` (upload) |
| **Documents** | `GET /api/document-types`; `GET /api/documents/{id}/file`; `DELETE /api/documents/{id}`; `GET /api/documents/queue`; `POST /api/documents/{id}/verify`, `POST /api/documents/{id}/reject` |
| **Villages and permissions** | `GET /api/villages`, `GET /api/permissions` |
| **Scheme import** | `POST /api/import/schemes` (HTTP Basic, a dedicated import client only) |

## Tests

| What | How | Size |
|---|---|---|
| **Backend unit tests** | `dotnet test` from `backend/` | 45 tests |
| **Backend integration tests** | `dotnet test` from `backend/` (uses SQL Server LocalDB) | 47 tests |
| **Frontend unit tests** | `npm test -- --watch=false` from `frontend/` | 59 tests |
| **End-to-end** | `npm run e2e` from `frontend/` (needs `E2E_PASSWORD`, see above) | Playwright, real Chrome |

CI (GitHub Actions) runs the backend unit and integration tests on Windows, where SQL Server LocalDB is available, and the frontend tests and production build on Ubuntu. The Playwright end-to-end tests are not run in CI.

## Design decisions

- **Uploads are checked by content, not by name.** `FileSignatures` reads a file's first bytes (for example `%PDF-` or the JPEG
  header) so a renamed `.exe` cannot pass as a PDF, and files are stored outside `wwwroot`, so they can only be fetched through the API.
- **The refresh token lives in an httpOnly cookie and rotates on every use**, so script code in the browser cannot read it and each
  refresh token is single-use. The Angular dev server proxies `/api`, so the cookie works on a single origin.
- **Every command goes through MediatR with a validation behavior**, so handlers only ever see valid input.
- **Consent is recorded per person**, and the scheme import is its own locked-down client (HTTP Basic, separate policy and
  rate limit) rather than a normal user account.

## Roadmap and known limits

- **Eligibility checks** (questions, rules engine, results) are the next phase. Today the database has the entities for them, but
  no endpoints or screens.
- **Application tracking** is not built yet.
- **Not deployed.** There is no live demo; it runs locally with SQL Express or the Docker `sql` profile.
- It guides and tracks. It does not submit applications to government portals, and it is not an official government service.

## License

MIT, see [LICENSE](LICENSE). Third-party dependencies keep their own licenses (for example MediatR and AutoMapper, see above).
