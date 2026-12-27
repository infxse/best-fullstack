# Learning Path — Fullstack .NET + Astro

This project is designed as a hands-on learning journey. Each phase builds on the previous one and introduces new concepts. Work through them in order.

## Prerequisites

- Basic HTML, CSS, JavaScript
- Comfort with the terminal
- Git basics (clone, commit, push)
- A code editor (VS Code recommended)

## How to Use This Guide

1. **Read** the phase overview and concepts
2. **Study** the existing code — every file is commented for learning
3. **Do** the exercises at the end of each phase
4. **Extend** — each phase has a "Go Further" section for ambitious learners

---

## Phase 0: Setup & Architecture (Start Here)

**Goal:** Understand the project structure, how the pieces connect, and get everything running.

**Concepts:**
- Monorepo structure (API + Frontend in one repo)
- Client-server architecture
- HTTP APIs and JSON
- Dev tooling (dotnet CLI, npm, justfile)

**Read:** [docs/guides/00-architecture.md](guides/00-architecture.md)

**Exercises:** [docs/exercises/00-setup.md](exercises/00-setup.md)

---

## Phase 1: .NET Web API Fundamentals

**Goal:** Understand how the .NET API works — routing, controllers, models, DTOs.

**Concepts:**
- ASP.NET Core pipeline (Program.cs)
- Controllers & routing (`[ApiController]`, `[Route]`, `[HttpGet]`)
- Models vs DTOs — why separate them
- Dependency injection (DI)
- CORS — why it exists and how to configure it

**Read:** [docs/guides/01-dotnet-api.md](guides/01-dotnet-api.md)

**Exercises:** [docs/exercises/01-api.md](exercises/01-api.md)

---

## Phase 2: Entity Framework Core & Data

**Goal:** Understand how EF Core maps C# classes to database tables.

**Concepts:**
- ORM (Object-Relational Mapping) pattern
- DbContext — the gateway to your database
- Code-first vs Database-first
- Migrations (not used here — we use `EnsureCreated`)
- Seed data
- LINQ queries (Where, Select, OrderBy, Include)
- SQLite as a development database

**Read:** [docs/guides/02-ef-core.md](guides/02-ef-core.md)

**Exercises:** [docs/exercises/02-data.md](exercises/02-data.md)

---

## Phase 3: Astro Frontend Fundamentals

**Goal:** Understand how Astro renders pages and components.

**Concepts:**
- Astro components (`.astro` files) — the frontmatter fence `---`
- Props and component composition
- Layouts — wrapping pages in shared structure
- Static vs Server rendering (`prerender`)
- CSS scoping — styles are component-local by default
- Global styles and CSS custom properties (variables)

**Read:** [docs/guides/03-astro-frontend.md](guides/03-astro-frontend.md)

**Exercises:** [docs/exercises/03-frontend.md](exercises/03-frontend.md)

---

## Phase 4: Connecting Frontend to Backend

**Goal:** Understand how the Astro frontend fetches data from the .NET API.

**Concepts:**
- `fetch()` — the universal HTTP client
- Server-side vs client-side fetching
- Vite proxy for development
- TypeScript interfaces for API responses
- Error handling and loading states
- API client abstraction (`lib/api.ts`)

**Read:** [docs/guides/04-api-integration.md](guides/04-api-integration.md)

**Exercises:** [docs/exercises/04-integration.md](exercises/04-integration.md)

---

## Phase 5: Interactive Features (Cart, Search)

**Goal:** Add client-side interactivity to a server-rendered app.

**Concepts:**
- Client-side JavaScript in Astro (`<script>` tags)
- State management with `localStorage`
- Cart as a REST resource (POST, PUT, DELETE)
- Optimistic UI updates
- Toast notifications
- Keyboard shortcuts (Cmd+K search)

**Read:** [docs/guides/05-interactivity.md](guides/05-interactivity.md)

**Exercises:** [docs/exercises/05-interactivity.md](exercises/05-interactivity.md)

---

## Phase 6: CSS & Design System

**Goal:** Understand the design decisions and CSS techniques used.

**Concepts:**
- CSS custom properties as a design system
- Dark theme design — color theory
- Responsive design — mobile-first approach
- CSS animations (`@keyframes`, transitions)
- Light and dark theme with `light-dark()`
- Intersection Observer for scroll animations

**Read:** [docs/guides/06-css-design.md](guides/06-css-design.md)

**Exercises:** [docs/exercises/06-css.md](exercises/06-css.md)

---

## Phase 7: Production & Beyond

**Goal:** Learn what it takes to ship this to production.

**Concepts:**
- Building for production (`dotnet publish`, `astro build`)
- Environment variables and configuration
- Database migrations (switching from `EnsureCreated` to real migrations)
- Authentication (future)
- Deployment options (Railway, Fly.io, Azure)
- Testing (unit tests, integration tests)

**Read:** [docs/guides/07-production.md](guides/07-production.md)

**Exercises:** [docs/exercises/07-production.md](exercises/07-production.md)

---

## Best Practices Cheat Sheet

| Topic | Do | Don't |
|-------|-----|-------|
| **API Design** | Use RESTful conventions (`GET /products`, `POST /cart`) | Mix REST and RPC (`/getProducts`, `/doAddToCart`) |
| **DTOs** | Separate models (DB) from DTOs (API response) | Expose database entities directly |
| **Error Handling** | Return proper HTTP status codes (404, 400, 500) | Return 200 for everything with error in body |
| **CSS** | Use custom properties for theming | Hardcode colors everywhere |
| **Components** | Small, focused, reusable | God components that do everything |
| **TypeScript** | Type your API responses | Use `any` for everything |
| **Git** | Small, focused commits with clear messages | One giant commit with "stuff" |
| **Security** | Validate input, sanitize output, use CORS | Trust the client |

---

## Recommended Resources

### .NET
- [Microsoft Learn — ASP.NET Core](https://learn.microsoft.com/aspnet/core)
- [Entity Framework Core docs](https://learn.microsoft.com/ef/core)
- [.NET API best practices](https://learn.microsoft.com/aspnet/core/web-api)

### Astro
- [Astro docs](https://docs.astro.build)
- [Astro tutorial](https://docs.astro.build/en/tutorial/0-introduction/)

### General
- [MDN Web Docs](https://developer.mozilla.org) — the best HTML/CSS/JS reference
- [HTTP status codes](https://httpstatuses.com)
- [REST API design](https://restfulapi.net)
