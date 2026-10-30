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

---

## 2026-10-29 · Phase 3: Angular shell (login, menu, guards, translations)

**What I built**
- Angular Material 22 + ngx-translate 18; dev proxy (`proxy.conf.json`) so Angular and API share one origin.
- `AuthService` with signals: access token only in memory; current user, permissions and menu from `/api/auth/me`; single shared refresh call; silent session restore on page reload (refresh cookie); logout.
- `authInterceptor`: adds the bearer token; on 401 refreshes once and retries; if that fails, signs out. Cookie endpoints and non-API files are left alone.
- Guards: `authGuard` (with safe returnUrl), `guestGuard`, `permissionGuard` (route data `permissions`, any-of) → no-access page.
- `*appHasPermission` structural directive (signals + effect).
- Login page (prototype screen 2): typed reactive form, custom mobile validator, messages for wrong password / lockout time / 429 / network, "shared device" option (sign out after 15 minutes idle).
- Shell: Material sidenav from the `/me` menu (admin items grouped), user card with role and village, sign out, language toggle, skip link; drawer on phones.
- Translations: en / mr / hi (55 keys each), Marathi by default, choice remembered; Material 3 theme mapped to the design tokens, Mukta font, visible focus, 44px targets.
- Placeholder pages for later phases so every menu link and guard can be tried.
- 30 unit tests (Vitest): interceptor, guards, directive, AuthService, mobile validator.

**Concepts I learned**
- Signals (`signal`, `computed`, `effect`, `toSignal`) with OnPush.
- Functional interceptors and guards; `provideAppInitializer`; `withComponentInputBinding`.
- Structural directives with `TemplateRef` + `ViewContainerRef`.
- Typed reactive forms and custom validators.
- Why the access token stays in memory and the refresh token in an httpOnly cookie; refresh queueing.
- Dev-server proxy vs CORS; open-redirect protection.
- `HttpTestingController` and `TestBed.runInInjectionContext` for testing.

**Training days covered**
- Day 1: components, binding, custom structural directive
- Day 3: services, DI, HttpClient
- Day 4: routing, lazy loading, guards
- Day 5: reactive forms, custom validator
- Day 7: OnPush, Material, responsive, accessibility
- Day 9: JWT, interceptors, permission-based menu
- Day 10: Angular unit testing
- Day 11 (part): translation (en / mr / hi)

**Problems I hit and how I fixed them**
- Windows PowerShell 5.1 showed Marathi as garbled text and dropped a hand-written Cookie header → checked with raw UTF-8 bytes and `curl.exe`; the app itself was fine.

**Interview notes**
- Never keep JWTs in localStorage; memory + httpOnly refresh cookie.
- Refresh token rotation means parallel 401s must share ONE refresh call.
- Hiding a button (`*appHasPermission`) is UX, not security; the API checks permissions on every request.

**Open items**
- Review the Marathi and Hindi texts in `frontend/public/i18n/`.
- Register the MediatR Community key (from Phase 2).

**Next step**
- Phase 4: villagers and documents.

---

## 2026-10-29 · Phase 4 (part A): Villagers, households and the profile page

**What I built**
- API (CQRS + FluentValidation + AutoMapper 16 Community): list with search / village filter / paging, register a family (consent required, saved in the same transaction), get / update / soft-delete a family, add and edit members, record consent again, list my villages.
- Village scope (`VillageAccess`): Sahayaks and Supervisors only see families in their villages; Admin sees all. Other villages' families answer 404 (not revealed); writing into another village is 403.
- Privacy: the API sends only the last 4 digits of the mobile number; Aadhaar must be exactly 4 digits (validator + database constraint); audit rows contain ids only.
- Yojana Patra numbers from a SQL Server SEQUENCE (`YM-26-00422`…), new migration `AddYojanaPatraSequence`.
- Angular: villagers list (template-driven search, village filter, Material table, server-side paginator with translated labels), "Register a family" (consent first: fields locked until consent is ticked), profile page (prototype screen 6: header chips, Overview and Family tabs), add/edit member and edit family dialogs.
- Shared: `maskAadhaar`, `maskMobile`, `age` pipes; `aadhaarLast4` and `dateOfBirth` validators; reusable `PersonFields` / `HouseholdFields` components (form group passed in as input).
- Translations: 196 keys in en / mr / hi (enums, forms, profile).
- Tests: backend 30 unit + 38 integration; Angular 51 unit. All green.

**Concepts I learned**
- AutoMapper profiles + `ProjectTo` (SQL selects only DTO columns), `ForCtorParam` for records, `AssertConfigurationIsValid`.
- Data-level authorization (row scope) on top of permissions; 404 vs 403.
- Data minimisation (send only what the screen needs).
- Database sequences vs identity columns; why `NEXT VALUE FOR` cannot sit in a sub-query.
- Paging with `Skip/Take` + total count; `switchMap` to cancel stale requests.
- Typed reactive forms split into reusable child components; enabling/disabling form groups.
- Lazy-loading providers to keep the initial bundle small.

**Training days covered**
- Day 2: pipes (`maskAadhaar`, `maskMobile`, `age`), `@for` / `@if`
- Day 5: reactive forms with custom validators; template-driven search
- Day 8: inputs to child form components
- Day 13: filtering, sorting, paging, status codes
- Day 18–19: CQRS, AutoMapper

**Problems I hit and how I fixed them**
- Running API locked `bin/Debug` → built, migrated and tested with `-c Release`.
- Initial bundle jumped to 686 kB → `MatPaginatorIntl` provider moved from app.config into the lazy list page (back to 350 kB).
- PowerShell `Start-Process` split a path containing a space → quoted it.

**Interview notes**
- Authorization has two layers: what you may do (permissions) and which rows you may touch (scope).
- Return 404, not 403, for rows outside the user's scope, so their existence is not leaked.
- `ProjectTo` avoids loading full entities and over-fetching.

**Next step**
- Phase 4 part B: document upload (file checks, storage outside wwwroot) and verification.

---

## 2026-10-30 · Small step: Playwright e2e tests + separate refresh rate limit

**What I built**
- Playwright end-to-end story for Phase 4A (`frontend/e2e/`), `npm run e2e` / `npm run e2e:watch`.
- Fix found by the e2e tests: `/api/auth/refresh` shared the 10/min/IP login limit; every page load calls it, so users got 429 and were signed out. Refresh now has its own policy (60/min).

**Interview notes**
- Rate limits protect against guessing; an endpoint that needs a 64-byte random token cannot be guessed, so it can have a looser limit.
- Users behind one mobile network (NAT) share an IP address: per-IP limits must leave room for that.

---

## 2026-10-30 · Phase 4 (part B): Document upload and verification

**What I built**
- `IFileStorage` (Application) + `LocalFileStorage` (Infrastructure): files saved outside wwwroot in `App_Data/documents` (git-ignored) as `yyyy/MM/{random}.ext`; the name never comes from the user; keys are checked against a pattern (no `../` path tricks).
- File checks: type decided from the file's first bytes (PDF, JPG, PNG), never from the name or the browser's Content-Type; max 5 MB (validator) and a 6 MB request limit (`[RequestSizeLimit]`).
- Endpoints: document types, a family's documents, upload (multipart), view file (no-store, nosniff, every view audited), delete (not once verified), verification queue (oldest first, village scope), verify, reject (reason required).
- Four-eyes rule: nobody verifies their own upload (403). Reviewing twice → 409 (new `ConflictException`).
- Migration `AddDocumentRejectionReason`: `RejectionReason` column + index on (Status, CreatedAtUtc) for the queue.
- Angular: Documents tab on the profile (upload dialog with "how to get it" tips, in-app viewer, delete), Verification queue page (view, verify, reject with reason), en / mr / hi.
- Tests: backend 45 unit + 47 integration; Angular 59 unit; Playwright documents story (Sunita uploads, Anil reviews, Sunita sees the result). All green.

**Concepts I learned**
- multipart/form-data uploads, `IFormFile`, `FormData` in Angular.
- File signatures ("magic numbers") vs trusting file extensions.
- Blob responses + `URL.createObjectURL` to show a protected file; `DomSanitizer` for a URL we created ourselves.
- Order of side effects: delete the database row first, then the file.
- 403 vs 404 vs 409.

**Training days covered**
- Day 3: HttpClient with `responseType: 'blob'`, `shareReplay` caching
- Day 13: file upload endpoints, status codes
- Day 17: request size limits
- Day 23: secure file handling, audit of sensitive reads

**Problems I hit and how I fixed them**
- A pop-up opened after a network call is blocked by browsers → show documents in an in-app dialog instead of a new tab.
- `display: flex` on a table cell breaks the table → wrap the buttons in a div.

**Interview notes**
- Never trust the client's file name or Content-Type; check the content.
- Store uploads outside the web root and serve them through an endpoint that checks permissions.
- Four-eyes principle: the maker cannot be the checker.

**Next step**
- Phase 5: eligibility checks (questions, rules engine, results).
