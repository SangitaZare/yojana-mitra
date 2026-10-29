# Progress log

One entry per working session. Newest at the bottom. This is also my daily training documentation.

---

## 2026-10-29 · Phase 0: Setup

**What I built**
- Checked tools: .NET 10.0.401, Node (updated 24.13 → 26.13 for Angular 22), Angular CLI 22, Git, Docker, SQL Express + LocalDB.
- Repo split into `backend/` (.NET) and `frontend/` (Angular), with `docs/`, `deploy/`, `.github/` at the root.
- .NET solution `YojanaMitra.slnx` with Domain, Application, Infrastructure, Api and two test projects, wired by Clean Architecture references.
- API: `/health` endpoint (built-in health checks), Serilog console + request logging, CORS allowing only `http://localhost:4200` (from config).
- Angular 22 app: environment files with the API URL, `HealthService`, lazy-loaded status page (OnPush, signals), design tokens and Mukta font.
- `deploy/docker-compose.yml`: smtp4dev by default; SQL Server (`sql` profile) and Elasticsearch + Kibana 9.5.5 (`observability` profile, 512 MB heap).
- Tests: 2 architecture tests, 1 `/health` integration test (WebApplicationFactory), 2 Angular tests (one uses HttpTestingController). All green.

**Concepts I learned**
- Clean Architecture: dependencies point inward; Domain depends on nothing.
- Health checks, CORS, Serilog bootstrap logger, environment-specific appsettings.
- Angular standalone components, lazy `loadComponent`, `toSignal`, environment file replacements.
- Docker compose profiles to start only the services I need.

**Training days covered**
- Day 3: Services, DI, HttpClient (`HealthService`)
- Day 4: Routing, lazy loading (`loadComponent`)
- Day 10: Angular unit testing (HttpTestingController)
- Day 13: Web API basics (health endpoint, status codes)
- Day 17: Middleware, CORS
- Day 19: Serilog
- Day 25 (start): Docker compose
- Day 30 (start): xUnit integration tests with WebApplicationFactory

**Problems I hit and how I fixed them**
- Angular 22 refused Node 24.13.1 (needs 24.15+ or 26+). Updated Node to 26.13.0.

**Interview notes**
- Middleware order matters: `UseCors` before `UseAuthorization` and the endpoints.
- CORS is enforced by the browser; the server only says which origins are allowed.
- `WebApplicationFactory<Program>` runs the real pipeline in memory (TestServer), no network port.
- Lazy loading splits a feature into its own JS chunk, loaded only when the route is visited.

**Next step**
- Phase 1: data model (Domain entities, EF Core configurations, first migration, seed data).

---

## 2026-10-29 · Phase 1: Data model, EF Core migrations, seed data

**What I built**
- Domain: 27 entities in 4 areas (identity, locations, families, schemes/rules, checks/documents/applications), 17 enums, permission codes. Domain still depends on nothing.
- Infrastructure: `YojanaMitraDbContext`, one `IEntityTypeConfiguration` per entity, enums stored as text, indexes from the brief, unique keys (Patra no., application no., mobile, codes).
- Database rules: Aadhaar check constraint (exactly 4 digits), one head per household (filtered unique index), `rowversion` on applications, cascade delete only for 12 true child tables (27 others Restrict).
- `AuditableEntityInterceptor`: sets CreatedAtUtc/UpdatedAtUtc and turns deletes of households/people into soft deletes; query filters hide deleted rows (and members of deleted households).
- Added `HouseholdFact` + `FactScope` so family-level answers (income tax, pension) are asked once.
- Reference seed in the `InitialCreate` migration: 3 roles + permission matrix, pilot villages, 5 document types, 8 schemes (only PM-KISAN active/verified), 8 PM-KISAN questions, 2 include + 6 exclude rules.
- Dev-only seeder: 4 users (password from user-secrets, hashed with `PasswordHasher<T>`) and 4 fictional families incl. Laxmibai Shinde with her PM-KISAN answers and consent records.
- Connection string + dev password in user-secrets.
- Tests: 10 integration tests against LocalDB (no pending model changes, seed checks, Aadhaar constraint, one head, soft delete) + 2 architecture tests. All green.

**Concepts I learned**
- Entities vs configurations (Fluent API), one-to-many vs many-to-many with link tables, composite keys.
- Migrations and `HasData` seeding (must be deterministic: fixed Ids and dates).
- Delete behaviours: Cascade vs Restrict, SQL Server "multiple cascade paths".
- SaveChanges interceptors, global query filters, `IgnoreQueryFilters()`, `CascadeTiming.OnSaveChanges`.
- `rowversion` for optimistic concurrency (used in Phase 6).
- Transitive package vulnerabilities and pinning a patched version.

**Training days covered**
- Day 14: EF Core, migrations, relationships
- Day 25 (part): indexes, check constraints
- Day 23 (part): secrets in user-secrets, not appsettings
- Day 30 (part): integration tests against a real database

**Problems I hit and how I fixed them**
- Class name `Application` clashes with the `YojanaMitra.Application` namespace → renamed to `SchemeApplication` (table still `Applications`).
- Removing EF's cascade convention had no effect (all 34 FKs were cascade) → set Restrict for every FK not explicitly configured; caught by reviewing the migration before applying it.
- Soft-deleting a household with loaded members threw → `CascadeTiming.OnSaveChanges` + Person query filter also checks the household. Caught by a test.
- `System.Security.Cryptography.Pkcs` 9.0.11 (via SqlClient) had a known vulnerability → pinned 10.0.14.
- New `sqlcmd` refused SQL Express's self-signed certificate → use `-C`.

**Interview notes**
- Always read a generated migration before running it on a database.
- Global query filters implement soft delete and multi-tenancy; `IgnoreQueryFilters()` bypasses them.
- Interceptors keep cross-cutting rules (timestamps, soft delete) out of every handler.
- Store enums as strings for readability and safety when enum order changes.

**Open items**
- Confirm the PM-KISAN SourceUrl and Group D wording against the official guidelines (seeded as verified on 29 Oct 2026).
- Review the Marathi and Hindi texts of questions, reasons and document types.

**Next step**
- Phase 2: authentication and permissions API (JWT, refresh tokens, lockout, policies).

---

## 2026-10-29 · Small step: Swagger UI for API docs

**What I built**
- Added `Swashbuckle.AspNetCore.SwaggerUI` (MIT), development only. It shows the OpenAPI document that .NET 10 already generates (`/openapi/v1.json`) at `/swagger`; `/` redirects there in Development.

**Concepts I learned**
- OpenAPI (the JSON description of an API) vs Swagger UI (a page that renders it).
- API docs are a development tool; they are not exposed in production.

**Next step**
- Phase 2: auth endpoints will be the first ones listed in Swagger.
