# User Manual - HufShop

## 1. Introduction
HufShop helps you manage product records with bilingual labels, image attachments, pricing, and downloadable reports.

## 2. Access
Open in browser:
- Home: `index.html`
- Overview: `overview.html`
- Item Editor: `editor.html`

## 3. Home Page (Landing)
The landing page shows product tiles:
- thumbnail image
- key metadata (item no, title, titel, price, status)
- `Edit` button to open item editor
- `More` button to open description popup

## 4. Overview Page
Use overview for administration:
- Create new item (`➕ New Item`)
- Filter by:
  - Title (dropdown)
  - Titel (dropdown)
  - Status (dropdown)
  - Description (text)
  - Min/Max price
- Sort by clicking column headers
- Page through results with Prev/Next
- Export current filtered list to Excel
- Delete record using row delete icon (with confirmation)

## 5. Item Editor
### Add Item
1. Open `Add Item`.
2. Fill required fields:
   - Title
   - Titel
   - Beschreibung
   - Description
   - Price
   - User Name
3. Optionally upload image.
4. Click Save.

### Edit Item
1. Open item from landing (`Edit`) or overview (`View more`).
2. Modify fields.
3. Save changes.

### Delete Item
1. Open item in editor.
2. Click delete.
3. Confirm deletion prompt.

## 6. Image Handling
- Selecting image in editor shows instant preview before save.
- If item has no image, placeholder is shown.

## 7. Navigation Behavior
Editor returns contextually:
- opened from Home -> return to Home
- opened from Overview -> return to Overview

## 8. Troubleshooting
- If images or updates do not reflect, refresh browser (`Ctrl+F5`).
- If app not loading, confirm backend is running and DB is reachable.
- If export fails, retry with fewer filters and check API status.
