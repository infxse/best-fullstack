# Phase 7: Production & Beyond

## Building for Production

### API
```bash
cd api && dotnet publish -c Release -o ./publish
```

This creates an optimized, self-contained build in `./publish`.

### Frontend
```bash
cd web && npm run build
```

This generates a Node.js server in `dist/` (because we use the `@astrojs/node` adapter).

Run it: `node dist/server/entry.mjs`

## Environment Variables

Replace hardcoded URLs with environment variables:

```csharp
// Program.cs
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? "Data Source=shop.db";

builder.Services.AddDbContext<ShopContext>(options =>
    options.UseSqlite(connectionString));
```

```json
// appsettings.json
{
  "ConnectionStrings": {
    "Default": "Data Source=shop.db"
  }
}
```

For the frontend, use Astro's `import.meta.env`:
```typescript
const API_BASE = import.meta.env.PUBLIC_API_URL || 'http://localhost:5000/api';
```

## Real Migrations

For production, switch from `EnsureCreated` to migrations:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Migrations generate SQL scripts that safely evolve your schema without data loss.

## What This Project Doesn't Have (Yet)

These are real-world concerns to learn next:

1. **Authentication** — user accounts, JWT tokens, OAuth
2. **Input validation** — FluentValidation or Data Annotations
3. **Error handling middleware** — global exception handler
4. **Logging** — structured logging with Serilog
5. **Testing** — xUnit for API, Playwright for frontend
6. **CI/CD** — GitHub Actions for build/test/deploy
7. **Docker** — containerize both services
8. **Rate limiting** — prevent API abuse
9. **Caching** — Redis or in-memory cache for hot data
10. **Image uploads** — real product images stored in S3/Cloudflare R2

## Deployment Options

| Platform | API | Frontend | Database | Cost |
|----------|-----|----------|----------|------|
| Railway | .NET container | Node container | PostgreSQL addon | ~$5/mo |
| Fly.io | .NET container | Node container | Fly Postgres | ~$5/mo |
| Azure | App Service | Static Web App | Azure SQL | Free tier |
| Render | Web Service | Static Site | PostgreSQL | Free tier |
| VPS (Hetzner) | systemd service | systemd service | PostgreSQL | ~$4/mo |

## Next Steps for Learning

1. Add authentication (ASP.NET Identity + JWT)
2. Write unit tests for controllers
3. Add a CI pipeline with GitHub Actions
4. Deploy to a cloud platform
5. Add real product images
6. Implement checkout with Stripe
7. Add an admin dashboard
