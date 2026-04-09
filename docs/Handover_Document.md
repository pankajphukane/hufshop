# Handover Document - HufShop

## 1. Project Summary
HufShop is a product management portal with:
- landing page tile view
- overview list with advanced filtering/sorting/paging/export
- add/edit/delete editor with image support
- PostgreSQL-backed Web API

## 2. Delivered Components
- Backend: ASP.NET Core Web API (`net10.0`)
- Frontend: static HTML/CSS/JS pages in `wwwroot`
- Database integration: EF Core + Npgsql
- Documentation: technical + operational docs in `/docs`

## 3. Deployment/Run Prerequisites
- .NET SDK 10.x
- PostgreSQL running on localhost
- Database access:
  - DB: `hufshopdb`
  - User: `postgres`
  - Password: configured in appsettings

## 4. Run Instructions
1. Open terminal at project root.
2. Execute:
   - `dotnet restore`
   - `dotnet run`
3. Access app:
   - Landing: `http://localhost:5068/index.html`
   - Overview: `http://localhost:5068/overview.html`
   - Editor: `http://localhost:5068/editor.html`

## 5. Operational Notes
- On first startup, app ensures DB exists and seeds 10 items if empty.
- Image binaries are stored in DB table (`ImageAttachment`).
- Excel export available from overview screen.

## 6. Known Limitations
- No authentication/authorization in current version.
- Secrets currently in configuration for local convenience.
- `EnsureCreated` used instead of migration workflow.

## 7. Recommended Next Steps
1. Add authentication and role-based access control.
2. Move connection secrets to secure store/environment variables.
3. Introduce EF Core migrations and CI/CD pipeline.
4. Add automated tests (API + UI smoke).

## 8. Support Contacts
- Functional owner: _(to be filled by project team)_
- Technical owner: _(to be filled by project team)_
- Repository: `pankajphukane/hufshop`
