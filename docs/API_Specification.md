# API Specification - HufShop

Base URL: `http://localhost:5068`

## 1. Items API
Base route: `/api/items`

### 1.1 Get Paged Items
**GET** `/api/items`

Query parameters:
- `title` (string, optional)
- `titel` (string, optional)
- `description` (string, optional)
- `isActive` (bool, optional)
- `minPrice` (decimal, optional)
- `maxPrice` (decimal, optional)
- `sortBy` (string: `createdOn|shopitemid|title|titel|price`)
- `sortDir` (string: `asc|desc`)
- `page` (int, default 1)
- `pageSize` (int, default 10, max 100)

Response 200:
```json
{
  "records": [
    {
      "shopItemId": 10,
      "title": "Fuel Filter",
      "titel": "Kraftstofffilter",
      "description": "Fuel filter insert with high flow rate.",
      "price": 27.35,
      "isActive": true,
      "createdOn": "2026-04-09T09:00:00Z"
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalRecords": 10,
  "totalPages": 1
}
```

### 1.2 Get Filter Options
**GET** `/api/items/filter-options`

Response 200:
```json
{
  "titles": ["Fuel Filter", "Timing Belt Kit"],
  "titels": ["Kraftstofffilter", "Zahnriemensatz"]
}
```

### 1.3 Get Item by Id
**GET** `/api/items/{id}`

Responses:
- `200 OK` + full item object
- `404 Not Found`

### 1.4 Create Item
**POST** `/api/items`

Body:
```json
{
  "title": "Brake Pad Set",
  "titel": "Bremsbelagsatz",
  "beschreibung": "German description",
  "description": "English description",
  "price": 49.9,
  "isActive": true,
  "userName": "admin"
}
```

Responses:
- `201 Created` + created item payload

### 1.5 Update Item
**PUT** `/api/items/{id}`

Body: same as create

Responses:
- `200 OK` + updated item
- `404 Not Found`

### 1.6 Delete Item
**DELETE** `/api/items/{id}`

Responses:
- `204 No Content`
- `404 Not Found`

### 1.7 Upload Item Image
**POST** `/api/items/{id}/image`

Content-Type: `multipart/form-data`  
Field: `file` (binary)

Responses:
- `200 OK`
- `400 Bad Request` (empty file)
- `404 Not Found`

### 1.8 Get Item Image
**GET** `/api/items/{id}/image`

Responses:
- `200 OK` + binary stream
- `404 Not Found`

### 1.9 Export to Excel
**GET** `/api/items/export`

Supports same filters/sort as list API.

Response:
- `200 OK`
- Content-Type: `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet`
- File name format: `hufshop-items-YYYYMMDDHHMMSS.xlsx`

## 2. Error Handling
Current implementation returns default ASP.NET error responses and status codes.  
Recommended future enhancement: standard error envelope with code and trace id.
