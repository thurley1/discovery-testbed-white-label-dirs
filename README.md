# WhiteLabelPlatform - StormBoard Topology Test Fixture

> **This is NOT a real application.** It is a synthetic test repository designed for StormBoard's Discovery mode topology detection testing.

## Purpose

This repository is designed to be detected as a **WhiteLabelDirectories** topology by StormBoard's `ITopologyDetectionEngine`.

## Expected Detection Signals

- **`Products/` directory** containing 3 similarly-structured subdirectories (`Acme`, `Globex`, `Initech`)
- **Shared `Core/` projects** (`Platform.Core`, `Platform.Data`) referenced by all product projects
- **Repeated class naming patterns** across products: `*ContentRenderer`, `*SearchProvider`, `*ThemeConfig`, `*BrandingService`, `*Module`
- **Identical project structure** in each product directory (single `*.Customization` project)
- **Product-specific namespaces**: `Acme.Customization.*`, `Globex.Customization.*`, `Initech.Customization.*`
- **Core infrastructure** with shared models (ContentItem, User, Tenant) and services (ContentService, TenantService)

## Structure

```
src/
  Core/
    Platform.Core/        -- 10 shared types (models, services, interfaces)
    Platform.Data/        --  5 data types (DbContext, repositories, base entity)
  Products/
    Acme/
      Acme.Customization/     -- 6 Acme-specific types
    Globex/
      Globex.Customization/   -- 6 Globex-specific types
    Initech/
      Initech.Customization/  -- 6 Initech-specific types
```

~35 types total. Each product customizes the shared platform with its own renderers, providers, themes, branding, and one unique service.

## Public Repository

This repo is intended to be public. It contains no secrets, credentials, or proprietary code.

## Companion Test Repos

This repo is part of StormBoard's topology detection test suite:

| Repo | Expected Topology |
|------|------------------|
| [discovery-testbed-monolith](https://github.com/thurley1/discovery-testbed-monolith) | Monolith |
| [discovery-testbed-modular-monolith](https://github.com/thurley1/discovery-testbed-modular-monolith) | ModularMonolith |
| [discovery-testbed-multi-service](https://github.com/thurley1/discovery-testbed-multi-service) | MonorepoMultiService |
| **[discovery-testbed-white-label-dirs](https://github.com/thurley1/discovery-testbed-white-label-dirs)** | **WhiteLabelDirectories** |
| [discovery-testbed-white-label-branches](https://github.com/thurley1/discovery-testbed-white-label-branches) | WhiteLabelBranches |
| [discovery-testbed-micro-orders](https://github.com/thurley1/discovery-testbed-micro-orders) | Microservices (3-repo set) |
| [discovery-testbed-micro-customers](https://github.com/thurley1/discovery-testbed-micro-customers) | Microservices (3-repo set) |
| [discovery-testbed-micro-inventory](https://github.com/thurley1/discovery-testbed-micro-inventory) | Microservices (3-repo set) |
