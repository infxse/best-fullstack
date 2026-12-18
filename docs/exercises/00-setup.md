# Exercises: Phase 0 — Setup & Architecture

## Exercise 0.1: Get It Running

1. Clone the repo
2. Install dependencies:
   ```bash
   cd api && dotnet restore
   cd ../web && npm install
   ```
3. Start the API:
   ```bash
   cd api && ASPNETCORE_URLS="http://localhost:5000" dotnet run
   ```
4. In another terminal, start Astro:
   ```bash
   cd web && npm run dev
   ```
5. Open http://localhost:4321 and explore

**Check:** Can you see products on the homepage?

## Exercise 0.2: Trace a Request

Open browser DevTools (F12) → Network tab.

1. Navigate to the homepage
2. Find the request to `/api/products/featured`
3. Click it and examine:
   - What HTTP method was used?
   - What was the response status code?
   - What does the JSON response look like?
4. Navigate to `/products?category=electronics`
5. Find the API request — what query parameters were sent?

**Write down:** The full URL of each API request you see.

## Exercise 0.3: Map the Code

For each URL below, find the **two files** that handle it (one backend, one frontend):

| URL | Backend file | Frontend file |
|-----|-------------|---------------|
| `GET /api/health` | ? | (none) |
| `GET /api/products` | ? | ? |
| `GET /api/products/featured` | ? | ? |
| `GET /api/products/nebula-pro-laptop` | ? | ? |
| `GET /api/categories` | ? | ? |
| `localhost:4321/` | (none — Astro) | ? |
| `localhost:4321/products` | (none — Astro) | ? |
| `localhost:4321/products/nebula-pro-laptop` | (none — Astro) | ? |

## Exercise 0.4: Break It on Purpose

Try each of these and observe what happens:

1. Stop the API server, then reload the homepage. What happens?
2. Change the API port in `launchSettings.json` to 5001 and restart. What breaks?
3. Remove `app.UseCors()` from `Program.cs` and try adding to cart. What error do you see in the browser console?
4. Rename `ProductsController.cs` to `ItemsController.cs` (and the class). What URL do products live at now?

**Undo everything when done!**

## Exercise 0.5: Read the Config Files

Open each config file and write one sentence about what it configures:

- `api/api.csproj`
- `api/appsettings.json`
- `api/Properties/launchSettings.json`
- `web/package.json`
- `web/astro.config.mjs`
- `web/tsconfig.json`

## Go Further

- Draw a diagram of how data flows from the database to the browser
- List every technology/tool used in this project (Node, .NET, SQLite, etc.)
- Compare this structure to a project you've seen before — what's similar? What's different?
