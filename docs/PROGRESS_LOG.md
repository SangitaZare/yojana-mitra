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

---

## 2026-10-29 · Phase 2: Authentication and permissions API

**What I built**
- CQRS with MediatR 14 (Community license): `LoginCommand`, `RefreshTokenCommand`, `LogoutCommand`, `GetCurrentUserQuery`, `GetPermissionsQuery`, `ImportSchemesCommand`, each with its own handler.
- FluentValidation + a MediatR pipeline behavior that validates every request before its handler (400 ProblemDetails).
- JWT access tokens (15 min, HS256, permissions as claims) and refresh tokens (64 random bytes, only SHA-256 hash stored, 7 days, httpOnly + Secure + SameSite=Strict cookie, rotated on every use, reuse detection revokes all sessions, revoked on logout).
- Lockout: 5 wrong passwords → 15 minutes. Same answer and timing for unknown mobile numbers (dummy hash).
- Permission-based authorization: `[HasPermission(...)]` + a dynamic policy provider; fallback policy makes every endpoint require sign-in unless `[AllowAnonymous]`.
- `GET /api/auth/me`: user, roles, villages, permissions and the menu (built purely from permissions).
- Basic auth (fixed-time compare) only for `POST /api/import/schemes`; imports never activate a scheme or touch a verified one.
- Global exception handler → ProblemDetails (400/401/404/409/500); built-in rate limiter (429 + Retry-After).
- Audit log for sign-in, failure, lockout, logout and token reuse (user id only, no personal data).
- Swagger: endpoints listed, Authorize button (Bearer + Basic).
- Tests: 27 integration (login, wrong password, unknown mobile, lockout, 401/403, tampered token, refresh once + reuse, logout, Basic auth, import rules, 429) and 16 unit (menu per role, validators). All green.

**Concepts I learned**
- Authentication (who are you, 401) vs authorization (what may you do, 403).
- Access token vs refresh token; rotation and reuse detection; why refresh tokens go in httpOnly cookies.
- CQRS with MediatR, pipeline behaviors, FluentValidation.
- Policy-based authorization, custom policy providers, fallback policies.
- Middleware order: exception handler → logging → CORS → authentication → authorization → rate limiter → endpoints.
- Options pattern with validation (`ValidateOnStart`) and why to configure JWT lazily.
- Rate limiting (fixed window per IP), ProblemDetails (RFC 9457).

**Training days covered**
- Day 9 (API side): JWT, role/permission-based access
- Day 16: Basic auth, JWT, refresh tokens, roles
- Day 17: middleware order, CORS with credentials, exception middleware
- Day 18: CQRS with MediatR
- Day 22 (part): rate limiting
- Day 26–28 (start): auth project, permissions, role-based menu

**Problems I hit and how I fixed them**
- PowerShell 5.1 has no `RandomNumberGenerator.GetBytes(n)` → used `RandomNumberGenerator.Create().GetBytes(buffer)`.
- Test could not read enums sent as text → test JSON options with `JsonStringEnumConverter`.
- EF warned about loading two collections in one query → split `/me` into small queries.

**Interview notes**
- Never say "user not found" on login: same message and same timing for every failure.
- Store refresh tokens hashed; rotate them; detect reuse.
- Permissions in the JWT = no DB call per request, but changes apply only at next refresh.
- `[ApiController]` + nullable reference types → automatic 400 for missing required fields.

**Open items**
- Register the free MediatR Community key and set `MediatR:LicenseKey` in user-secrets.

**Next step**
- Phase 3: Angular shell (login page, interceptor with refresh, guards, `*appHasPermission`, menu from `/api/auth/me`, en/mr/hi).
