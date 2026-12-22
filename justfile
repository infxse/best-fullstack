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
