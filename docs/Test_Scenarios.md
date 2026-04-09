# Test Scenarios - HufShop

## 1. Environment
- OS: Windows
- Runtime: .NET 10 SDK
- DB: PostgreSQL (localhost:5432)
- App URL: `http://localhost:5068`

## 2. Functional Scenarios

### TS-01: Launch application
Steps:
1. Run `dotnet run`.
2. Open `index.html`.
Expected:
- Landing page loads with nav and tiles.

### TS-02: Overview navigation
Steps:
1. Click `Overview`.
2. Verify table data.
Expected:
- Paged records displayed.

### TS-03: Header dropdown filtering
Steps:
1. Select `Title` dropdown value.
2. Select `Titel` dropdown value.
Expected:
- Records match selected values.

### TS-04: Description search filter
Steps:
1. Enter keyword in description filter.
2. Press Enter or Apply.
Expected:
- Only matching rows shown.

### TS-05: Min/Max price filter
Steps:
1. Set min and max.
2. Apply filter.
Expected:
- Prices within range only.

### TS-06: Sorting
Steps:
1. Click `Price` header.
2. Click again.
Expected:
- Ascending then descending order.

### TS-07: Pagination
Steps:
1. Use next/prev buttons.
2. Change page size.
Expected:
- Page and counts update correctly.

### TS-08: Export to Excel
Steps:
1. Apply filters.
2. Click export.
Expected:
- `.xlsx` downloads with filtered rows.

### TS-09: Add item
Steps:
1. Open editor from home and from overview.
2. Enter mandatory fields.
3. Save.
Expected:
- Record created.
- Redirect follows source page context.

### TS-10: Edit item
Steps:
1. Open existing item.
2. Change title or price.
3. Save.
Expected:
- Data persisted and visible on refresh.

### TS-11: Image preview before save
Steps:
1. Select image in editor.
Expected:
- Preview updates immediately before save.

### TS-12: Delete item from overview
Steps:
1. Click row delete icon.
2. Confirm prompt.
Expected:
- Record removed permanently.

### TS-13: Description popup on landing
Steps:
1. Click tile `More`.
Expected:
- Popup opens with item description.

### TS-14: Responsive behavior
Steps:
1. Resize browser to tablet/mobile widths.
Expected:
- Layout adapts without content overlap.

## 3. Non-Functional Checks
- Page load responsiveness under seeded dataset
- API response time for list endpoint
- Browser cache behavior for static assets (manual refresh)

## 4. Test Data
- Seed dataset includes 10 sample records with mixed prices and active flags.
