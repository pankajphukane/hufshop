# Application Code - HufShop

## 1. Codebase Structure
- `Program.cs`: application bootstrap, middleware, DB initialization, seed logic
- `Controllers/ItemsController.cs`: item CRUD, list/search/filter/sort/page, export, image endpoints
- `Data/AppDbContext.cs`: EF Core DbContext and table mapping
- `Models/HufShopItem.cs`: entity model
- `Models/DTOs/ItemDtos.cs`: request/response contracts
- `wwwroot/`: static frontend pages and scripts
  - `index.html` + `js/landing.js` (landing tile portal)
  - `overview.html` + `js/index.js` (list management screen)
  - `editor.html` + `js/editor.js` (item add/edit/delete)
  - `css/site.css` (shared styling + responsive rules)

## 2. Key Backend Components
### 2.1 `AppDbContext`
- Maps entity `HufShopItem` to table `tbl_hufShop`
- Sets primary key, required fields, lengths, precision

### 2.2 `ItemsController`
Important methods:
- `GetItems`: paged list + filtering + sorting
- `GetFilterOptions`: distinct values for dropdown filters
- `Create`, `Update`, `Delete`: record lifecycle
- `UploadImage`, `GetImage`: image attachment handling
- `ExportToExcel`: generates `.xlsx` using ClosedXML

### 2.3 Startup (`Program.cs`)
- Configures controllers, Swagger, static files, EF Core Npgsql
- Ensures DB exists at startup
- Seeds 10 records if table is empty

## 3. Key Frontend Components
### 3.1 Landing (`landing.js`)
- Fetches item list and renders tile cards
- Supports thumbnail fallback
- "More" opens modal with description

### 3.2 Overview (`index.js`)
- Binds table filters, sorting, pagination
- Triggers export endpoint
- Row-level delete with confirmation

### 3.3 Editor (`editor.js`)
- Loads selected item for edit
- Immediate image preview on file select
- Saves item details and image
- Context-aware back/redirect behavior

## 4. Build and Run
Commands:
- `dotnet restore`
- `dotnet build`
- `dotnet run`

Default URL (current launch profile):
- `http://localhost:5068`

## 5. Notes for Developers
- For DB schema updates, move from `EnsureCreated` to EF migrations when stabilization is complete.
- Keep UI scripts modular and page-specific to reduce side effects.
- Add server-side validation layer for stricter domain rules as next iteration.
