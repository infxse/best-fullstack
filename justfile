set shell := ["bash", "-cu"]

# Start everything
dev: dev-api dev-web

# Start API server on port 5000
dev-api:
    cd api && ASPNETCORE_URLS="http://localhost:5000" dotnet run &

# Start Astro dev server
dev-web:
    cd web && npm run dev

# Run all tests
test:
    dotnet test tests/api.Tests
    cd web && npm test

# Run every quality check and test
check: check-api check-web check-e2e

check-api:
    dotnet format api --verify-no-changes
    dotnet format tests/api.Tests --verify-no-changes
    dotnet build tests/api.Tests -warnaserror
    dotnet test tests/api.Tests --no-build

check-web:
    cd web && npm run format:check
    cd web && npm run check
    cd web && npm test
    cd web && npm run build

# Browser tests; first run: cd web && npx playwright install chromium
check-e2e:
    cd web && npm run test:e2e

# Fix formatting
format:
    dotnet format api
    dotnet format tests/api.Tests
    cd web && npm run format

# Build API
build-api:
    cd api && dotnet build

# Build frontend
build-web:
    cd web && npm run build

# Install all dependencies
install:
    cd api && dotnet restore
    cd web && npm install

# Clean build artifacts
clean:
    cd api && dotnet clean
    cd web && rm -rf dist .astro node_modules
    rm -f api/shop.db
