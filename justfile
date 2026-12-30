set shell := ["bash", "-cu"]

# Built into just since 1.37, but CI installs an older version
BOLD := '\033[1m'
GREEN := '\033[32m'
YELLOW := '\033[33m'
NORMAL := '\033[0m'

default: help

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

lint-api:
    dotnet format api --verify-no-changes
    dotnet format tests/api.Tests --verify-no-changes
    dotnet build tests/api.Tests -warnaserror

check-api: lint-api
    dotnet test tests/api.Tests --no-build

lint-web:
    cd web && npm run format:check
    cd web && npm run check
    cd web && npm run lint

check-web: lint-web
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

# Allow `just h` as a shortcut (since `?` is not allowed in recipe/alias names)
alias h := help

# Show available commands
help:
    @printf "{{BOLD}}Available commands:{{NORMAL}}\n"
    @printf "  {{GREEN}}%-12s{{NORMAL}} {{YELLOW}}%s{{NORMAL}}\n" "dev" "Start API and web servers"
    @printf "  {{GREEN}}%-12s{{NORMAL}} {{YELLOW}}%s{{NORMAL}}\n" "dev-api" "Start API server on port 5000"
    @printf "  {{GREEN}}%-12s{{NORMAL}} {{YELLOW}}%s{{NORMAL}}\n" "dev-web" "Start Astro dev server"
    @printf "  {{GREEN}}%-12s{{NORMAL}} {{YELLOW}}%s{{NORMAL}}\n" "test" "Run all tests"
    @printf "  {{GREEN}}%-12s{{NORMAL}} {{YELLOW}}%s{{NORMAL}}\n" "check" "Run all quality checks and tests"
    @printf "  {{GREEN}}%-12s{{NORMAL}} {{YELLOW}}%s{{NORMAL}}\n" "lint-api" "Run API format and analyzer checks"
    @printf "  {{GREEN}}%-12s{{NORMAL}} {{YELLOW}}%s{{NORMAL}}\n" "check-api" "Run API quality checks and tests"
    @printf "  {{GREEN}}%-12s{{NORMAL}} {{YELLOW}}%s{{NORMAL}}\n" "check-web" "Run web quality checks and tests"
    @printf "  {{GREEN}}%-12s{{NORMAL}} {{YELLOW}}%s{{NORMAL}}\n" "lint-web" "Run web formatting, type and lint checks"
    @printf "  {{GREEN}}%-12s{{NORMAL}} {{YELLOW}}%s{{NORMAL}}\n" "check-e2e" "Run end-to-end browser tests"
    @printf "  {{GREEN}}%-12s{{NORMAL}} {{YELLOW}}%s{{NORMAL}}\n" "format" "Fix formatting issues"
    @printf "  {{GREEN}}%-12s{{NORMAL}} {{YELLOW}}%s{{NORMAL}}\n" "build-api" "Build API project"
    @printf "  {{GREEN}}%-12s{{NORMAL}} {{YELLOW}}%s{{NORMAL}}\n" "build-web" "Build web project"
    @printf "  {{GREEN}}%-12s{{NORMAL}} {{YELLOW}}%s{{NORMAL}}\n" "install" "Install all dependencies"
    @printf "  {{GREEN}}%-12s{{NORMAL}} {{YELLOW}}%s{{NORMAL}}\n" "clean" "Clean build artifacts"
