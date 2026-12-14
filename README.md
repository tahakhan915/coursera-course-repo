# User Management API

A beginner-friendly ASP.NET Core Web API project demonstrating CRUD operations, request validation, duplicate-email checks, and custom logging middleware.

## Technology
- C# and ASP.NET Core Web API (.NET 8)
- Controller-based REST API
- Data Annotations validation
- Custom request-logging middleware
- Swagger UI for interactive testing

## Requirements
- .NET 8 SDK or later
- Visual Studio, Visual Studio Code, or another C# editor

## Run the project

1. Extract the ZIP file.
2. Open a terminal in the `UserManagementAPI` folder.
3. Restore dependencies:

   ```bash
   dotnet restore
   ```

4. Run the API:

   ```bash
   dotnet run
   ```

5. Open Swagger UI:

   `http://localhost:5080/swagger`

If the application prints a different local URL, use that URL and add `/swagger`.

## API endpoints

| Method | URL | Description |
|---|---|---|
| GET | `/api/users` | Get all users |
| GET | `/api/users/{id}` | Get one user |
| POST | `/api/users` | Create a user |
| PUT | `/api/users/{id}` | Update a user |
| DELETE | `/api/users/{id}` | Delete a user |

## Example request body

Use this JSON body for both POST and PUT (the URL for PUT must include an existing ID):

```json
{
  "name": "Sara Ahmed",
  "email": "sara@example.com",
  "age": 22
}
```

## Validation and error handling
- Name is required and must contain 2–60 characters.
- Email is required and must be a valid email address.
- Age must be between 13 and 120.
- ASP.NET Core's `[ApiController]` automatically returns HTTP 400 for invalid model data.
- Creating or updating a user with an email already used by another user returns HTTP 409.
- Requests for a missing user return HTTP 404.

## Middleware
`RequestLoggingMiddleware` logs the HTTP method, request path, response status code, and elapsed time for each request. It is registered in `Program.cs` before the controller endpoints.

## Important project note
This starter project uses an in-memory list so it can be run without configuring a database. **All changes are temporary and reset when the application restarts.** It is intended for demonstrating the assignment requirements, not for production use. A production system should use a database, authentication/authorization, secure configuration, and automated tests.

## GitHub Copilot debugging evidence
The assignment rubric asks you to use Copilot to debug your project. Use Copilot Chat in your editor to review the code, ask it to identify and explain a bug or edge case, apply a suggested fix only after reviewing it, and test the affected endpoint again. For example, ask:

> Review this ASP.NET Core UsersController for bugs and edge cases. Check duplicate email handling, missing IDs, validation, and correct HTTP status codes. Explain any issue and suggest a minimal fix.

Then record in your submission notes what issue Copilot identified, what change you made, and how you tested it. Do not claim Copilot was used unless you actually perform this step.

## Suggested manual test sequence
1. GET `/api/users` — should return the two sample users.
2. POST `/api/users` with the example JSON — should return 201 Created.
3. GET `/api/users/3` — should return the newly created user (if no earlier POST changed the ID).
4. PUT `/api/users/3` — should return 204 No Content.
5. DELETE `/api/users/3` — should return 204 No Content.
6. GET `/api/users/9999` — should return 404 Not Found.
7. POST an invalid email or age — should return 400 Bad Request.
8. POST an email already in use — should return 409 Conflict.

## Assignment submission
1. Create a **public** GitHub repository named `UserManagementAPI-Copilot`.
2. Upload the contents of this project folder (not the ZIP file alone).
3. Commit the files.
4. Add your GitHub repository URL to the Coursera peer-graded assignment.
