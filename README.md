# Student Budget App

An app that helps students with their budget. You enter your income, fixed costs and expenses, and the app shows how much you can still spend today, this week and this month.

## What the app can do

- Register and log in
- Dashboard with "left today", daily limit, weekly limit and money left this month
- Add, edit and delete expenses
- See expenses per month and filter on category
- Add income and fixed costs (one time or every month)

## Projects in the solution

- **StudentBudgetApp.Mobile** - the .NET MAUI app (MVVM)
- **StudentBudgetApp.Api** - the ASP.NET Core Web API
- **StudentBudgetApp.Core** - the budget rules, used by the app, the API and the tests
- **StudentBudgetApp.Tests** - unit tests and integration tests (xUnit)

## Run it locally with Docker

You need Docker Desktop. For the app you also need Visual Studio 2022 with .NET MAUI.

1. Copy `.env.example` to `.env` and fill in:
   - `SQL_PASSWORD` - a strong password (uppercase, lowercase, digit and symbol)
   - `JWT_KEY` - a random text of at least 32 characters
2. Start the API and the database:
   ```
   docker compose up --build -d
   ```
3. Test if the API works:
   ```
   curl.exe -i http://localhost:8080/api/expenses
   ```
   You should get `401 Unauthorized`. That is good, it means the API runs but you are not logged in.
4. In `StudentBudgetApp.Mobile/Services/ApiSettings.cs` change the address to `http://localhost:8080/` and run the app on Windows Machine.
5. Stop it with `docker compose down`.

The tables are created automatically when the API starts.

## Run the API in Visual Studio (without Docker)

Set the secrets once:

```
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=StudentBudgetDb;Trusted_Connection=True;" --project StudentBudgetApp.Api
dotnet user-secrets set "Jwt:Key" "<random text of at least 32 characters>" --project StudentBudgetApp.Api
```

Then start the API project with the https profile.

## Azure version

The API is online at:

https://studentbudget-api.ambitiouscliff-7ba7ab7e.spaincentral.azurecontainerapps.io

This is only the API, not a website. The app already uses this address, so just run the app and register.

In Azure we use:
- Container Apps to run the API
- Container Registry to store the Docker image
- Azure SQL for the database
- Key Vault for the secrets

## Tests

Run them in Test Explorer or with:

```
dotnet test StudentBudgetApp.Tests
```

## CI/CD

The pipeline is in `.github/workflows/ci-cd.yml`.

- On every push: build and run the tests
- On a push or merge to `main`: build the Docker image, push it to Azure and update the API

## Branches

- `main` always works and is deployed automatically
- New things are made on a feature branch and merged with a pull request

## Secrets

No secrets are in Git. Locally they are in User Secrets or `.env`, in Azure they are in Key Vault.

## More documentation

- [ADRs](docs/adr/README.md)
- [C4 diagrams](docs/c4-diagrams.md)
- [Troubleshooting](docs/troubleshooting.md)
