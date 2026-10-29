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

**Backend** (from `backend/`):
```powershell
dotnet build
dotnet test
dotnet run --project src/YojanaMitra.Api     # http://localhost:5186, health: /health
```

**Frontend** (from `frontend/`):
```powershell
npm install
npm start                                    # http://localhost:4200
npm test -- --watch=false
```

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
