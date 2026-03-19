# UserManagementAPI — Documentation

## How Copilot Assisted

| Area | Copilot Contribution |
|---|---|
| Project scaffold | Generated `Program.cs` boilerplate with Swagger, controller routing, and middleware pipeline |
| Model design | Suggested `User` model fields (`Id`, `Name`, `Email`, `Role`, `CreatedAt`) appropriate for HR/IT use |
| CRUD endpoints | Generated all four HTTP verb handlers with correct status codes (`200`, `201`, `204`, `400`, `404`) |
| Validation | Added null/empty checks for `Name` and `Email` in the POST endpoint |
| Seed data | Suggested pre-seeding the in-memory list with sample users for easier testing |
| `CreatedAtAction` | Recommended using `CreatedAtAction` in POST to return a proper `Location` header |

---

## Running the API

```bash
cd UserManagementAPI
dotnet run
```

Swagger UI will be available at: `http://localhost:5000/swagger`

---

## Postman Test Guide

### Base URL
```
http://localhost:5000/api/users
```

### GET all users
- Method: `GET`
- URL: `/api/users`
- Expected: `200 OK` with array of users

### GET user by ID
- Method: `GET`
- URL: `/api/users/1`
- Expected: `200 OK` with user object
- Test missing ID (`/api/users/99`): expect `404 Not Found`

### POST — create user
- Method: `POST`
- URL: `/api/users`
- Headers: `Content-Type: application/json`
- Body:
```json
{
  "name": "Carol White",
  "email": "carol@techhive.com",
  "role": "Manager"
}
```
- Expected: `201 Created` with new user and `Location` header
- Test missing fields (empty name): expect `400 Bad Request`

### PUT — update user
- Method: `PUT`
- URL: `/api/users/1`
- Headers: `Content-Type: application/json`
- Body:
```json
{
  "name": "Alice Johnson",
  "email": "alice.updated@techhive.com",
  "role": "SuperAdmin"
}
```
- Expected: `200 OK` with updated user

### DELETE — remove user
- Method: `DELETE`
- URL: `/api/users/2`
- Expected: `204 No Content`
- Re-run GET on same ID: expect `404 Not Found`
