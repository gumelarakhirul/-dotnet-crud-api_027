# Budget and Transaction API

A .NET 9 product API with scaffold controllers for budgets, categories and transactions.

## Start here

[Open `Controllers`](Controllers)

Compare the budget and transaction endpoints with the entities in [Models](Models) and the database changes in [Migrations](Migrations).

## Endpoint status

Use the .NET 9 SDK. From the project directory, run `dotnet build`. Before starting the API, configure a local development database and review [Migrations](Migrations). Keep connection credentials outside version control.

| Route | Behavior |
| --- | --- |
| `GET /api/Produk` | Returns the product collection. |
| `GET /api/Produk/{id}` | Returns a product or 404 when the ID is missing. |
| `POST /api/Produk` | Checks the category and returns 201 on creation. |
| `PUT /api/Produk/{id}` and `DELETE /api/Produk/{id}` | Return 204 on success. |
| `/api/Budget`, `/api/Category`, `/api/Transaction` | Scaffold only. Reads use placeholder strings and writes do not persist records. |

For a read-only check, start the service with `dotnet run` and open `/api/Produk` on the address printed by the application. Confirm that the response is a JSON array, then request an ID known to be absent and confirm a 404. A successful response from a scaffold route does not establish database connectivity.
