# API Contract

Base URL: `http://localhost:5000`

## Users

### GET /api/users

Returns seeded users.

**Response 200:**
```json
[
  { "id": 1, "name": "Alice Admin", "email": "alice@example.com", "role": "Admin" }
]
```

## Tickets

### GET /api/tickets

Query parameters:
- `keyword` (optional) — search title/description
- `status` (optional) — `Open`, `InProgress`, `Resolved`, `Closed`, `Cancelled`

**Response 200:** Array of ticket objects.

### GET /api/tickets/{id}

**Response 200:** Ticket object  
**Response 404:** `{ "message": "Ticket {id} not found." }`

### POST /api/tickets

**Request:**
```json
{
  "title": "Cannot login",
  "description": "Password reset fails",
  "priority": "High",
  "createdById": 3,
  "assignedToId": 2
}
```

**Response 201:** Created ticket  
**Response 400:** Validation or user-not-found error

### PUT /api/tickets/{id}

**Request:** Partial update (`title`, `description`, `priority`, `assignedToId`)

**Response 200:** Updated ticket  
**Response 404:** Not found

### PATCH /api/tickets/{id}/status

**Request:**
```json
{ "status": "InProgress" }
```

**Response 200:** Updated ticket  
**Response 400:** Invalid transition  
**Response 404:** Not found

## Comments

### GET /api/comments/ticket/{ticketId}

**Response 200:** Array of comments (empty if ticket missing)

### POST /api/comments/ticket/{ticketId}

**Request:**
```json
{
  "message": "We are investigating.",
  "createdById": 2
}
```

**Response 201:** Created comment  
**Response 404:** Ticket not found

## Ticket Object

```json
{
  "id": 1,
  "title": "Cannot login",
  "description": "Password reset fails",
  "priority": "High",
  "status": "Open",
  "assignedToId": 2,
  "assignedToName": "Bob Agent",
  "createdById": 3,
  "createdByName": "Carol Customer",
  "createdAt": "2026-07-23T05:00:00Z",
  "updatedAt": "2026-07-23T05:00:00Z"
}
```

## Error Response

```json
{ "message": "Invalid status transition from 'Open' to 'Closed'." }
```
