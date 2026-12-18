# Exercises: Phase 7 — Production

## Exercise 7.1: Dockerize the API

Create a `Dockerfile` for the .NET API:

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 5000
ENTRYPOINT ["dotnet", "api.dll"]
```

1. Build: `docker build -t shop-api ./api`
2. Run: `docker run -p 5000:5000 shop-api`
3. Test: `curl http://localhost:5000/api/health`

## Exercise 7.2: Add a docker-compose.yml

Create a compose file that runs both services:

1. API service (from Dockerfile)
2. Frontend service (Node.js)
3. Add a PostgreSQL database service
4. Connect them with environment variables
5. Single command to start everything: `docker compose up`

## Exercise 7.3: GitHub Actions CI

Create `.github/workflows/ci.yml`:

1. On push to main
2. Build the API (`dotnet build`)
3. Build the frontend (`npm run build`)
4. Run API tests (once you have them)
5. Add a build status badge to README.md

## Exercise 7.4: Add Unit Tests

Create tests for the API:

1. Add a test project: `dotnet new xunit -n api.tests`
2. Test `ProductsController.GetProducts()` with an in-memory database
3. Test filtering (category, search, price range)
4. Test pagination (page, pageSize)
5. Test `CartController` operations (add, update, remove)

## Exercise 7.5: Switch to PostgreSQL

1. Install `Npgsql.EntityFrameworkCore.PostgreSQL` package
2. Update `Program.cs` to use `UseNpgsql()`
3. Update connection string in `appsettings.json`
4. Run migrations to create the schema
5. Verify all endpoints still work

## Exercise 7.6: Deploy to the Cloud

Pick a platform and deploy:

**Option A — Railway (easiest)**
1. Push to GitHub
2. Connect Railway to your repo
3. Add a PostgreSQL database
4. Deploy

**Option B — Fly.io**
1. Install flyctl
2. `fly launch` for each service
3. Add a Fly Postgres database
4. Deploy with `fly deploy`

**Option C — Azure**
1. Create an App Service for the API
2. Create a Static Web App for the frontend
3. Add Azure SQL database
4. Deploy with GitHub Actions

## Go Further

- Add HTTPS with Let's Encrypt
- Set up a custom domain
- Add monitoring and alerting (health check endpoint)
- Implement blue-green deployments
- Add database backups
- Set up log aggregation
