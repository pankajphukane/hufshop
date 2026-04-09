# Technical Design - HufShop

## 1. Overview
HufShop is a full-stack web application for maintaining shop items with bilingual title/description, image attachment support, and product listing capabilities.  
Technology stack:
- Frontend: HTML, CSS, JavaScript
- Backend: ASP.NET Core Web API (`net10.0`)
- Database: PostgreSQL
- Export: ClosedXML for Excel generation

## 2. Architecture
The system follows a simple 3-layer architecture:
- Presentation layer: static pages under `wwwroot` (`index.html`, `overview.html`, `editor.html`)
- API layer: REST endpoints in `Controllers/ItemsController.cs`
- Data layer: EF Core `AppDbContext` and `HufShopItem` entity mapped to `tbl_hufShop`

Flow:
1. Browser pages call `/api/items` endpoints via `fetch`.
2. API applies filtering/sorting/paging and persists data to PostgreSQL.
3. UI renders results in table and tile views.

## 3. Data Model
Primary table: `tbl_hufShop`
- `ShopItemId` (bigint, PK, identity)
- `Title` (nvarchar, required)
- `Titel` (nvarchar, required)
- `Beschreibung` (nvarchar, required)
- `Description` (nvarchar(255), required)
- `ImageAttachment` (bytea / binary, optional)
- `Price` (decimal(18,4))
- `CreatedBy` (nvarchar(50), required)
- `CreatedOn` (datetime, default in code)
- `IsActive` (bit/bool)
- `LastModifiedBy` (nvarchar(50), nullable)
- `LastModifiedOn` (datetime, nullable)

## 4. API Design Notes
- Stateless REST API with JSON payloads
- Query-based list retrieval with:
  - filters (`title`, `titel`, `description`, `isActive`, `minPrice`, `maxPrice`)
  - sorting (`sortBy`, `sortDir`)
  - pagination (`page`, `pageSize`)
- Binary image upload/download endpoints for item thumbnails
- Excel export endpoint reflects current list filtering and sorting

## 5. Frontend Design Notes
- Landing page (`index.html`) renders item tiles with:
  - image (or placeholder)
  - quick metadata
  - "More" popup for description
- Overview page provides:
  - column-header filters (Title/Titel/Status)
  - description search input
  - min/max price filters
  - paging and export
- Editor page supports:
  - add/edit/delete
  - immediate image preview on file selection
  - context-aware return navigation (home/overview)

## 6. Responsiveness
Responsive behavior is implemented with CSS breakpoints:
- desktop: multi-column grids/tables
- tablet/mobile: stacked forms and tile sections
- table wrapper enables horizontal scrolling for smaller widths

## 7. Security and Operational Notes
- Current implementation uses open API endpoints (no authentication yet).
- Sensitive DB credentials are currently in appsettings for local development.
- Recommended for production:
  - move secrets to environment variables or secret store
  - enable authentication/authorization
  - add request validation and API rate controls

## 8. Non-Functional Considerations
- Performance: list paging prevents large payload downloads
- Maintainability: clean separation of API, model, static UI scripts
- Extensibility: straightforward to add categories, inventory, order modules
