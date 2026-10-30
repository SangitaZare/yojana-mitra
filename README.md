# Yojana Mitra · योजना मित्र

Helps trained village helpers (Sahayaks) in Maharashtra find the government schemes each
family is eligible for, collect the right documents, and track every application until the
benefit arrives. Marathi first, also Hindi and English.

Yojana Mitra guides, prepares and tracks. It does **not** submit applications to government portals.

## Repository layout

```
yojana-mitra/
├── backend/                   .NET 10 solution (YojanaMitra.slnx, global.json)
│   ├── src/
│   │   ├── YojanaMitra.Domain/          entities, enums (no dependencies)
│   │   ├── YojanaMitra.Application/     CQRS, DTOs, validators, eligibility engine
│   │   ├── YojanaMitra.Infrastructure/  EF Core, Dapper, files, email, PDF/Excel/QR
│   │   └── YojanaMitra.Api/             controllers, Minimal APIs, SignalR, Program.cs
│   └── tests/
│       ├── YojanaMitra.UnitTests/
│       └── YojanaMitra.IntegrationTests/
├── frontend/                  Angular 22 app (+ e2e/ Playwright tests later)
├── deploy/                    docker-compose.yml, Dockerfile, IIS and Azure notes
├── docs/                      project brief, phase prompts, progress log, design
└── .github/workflows/         CI/CD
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
npm run e2e:watch                            # full-screen Chrome, slowed down, to watch each step
npm run e2e:ui                               # Playwright UI: run one test, see every step before/after
npm run e2e:step                             # one click at a time (Playwright Inspector)
npx playwright show-report                   # HTML report (screenshots and traces of failures)
```
Every test and what it proves: [docs/TEST_CASES.md](docs/TEST_CASES.md).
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
