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
