# AGENTS.md — REPORTEROS (Obligatorio-DYDA-2026)

Estado, decisiones y pendientes: `C:\Users\juanm\Documents\OBSIDIAN\main\02-Projects\REPORTEROS\REPORTEROS - README.md`.
No copies estado en este archivo: actualizá esa nota.

## Arquitectura obligatoria

```
Blazor Web App ──HTTP/JSON──▶ ASP.NET Core Web API ──▶ Servicios ──▶ Repositorios (EF Core) ──▶ MySQL
Expo / móvil  ──HTTP/JSON──▶
```

**Regla esencial:** Blazor y el móvil no consultan MySQL directamente. Toda escritura, autorización, validación y regla de negocio reside detrás de la API. La API es el contrato estable entre materias; Blazor no replica reglas del servidor.

## Stack

ASP.NET Core Web API (C#) · MySQL · Blazor Web App (.NET) · Expo + React Native vía HTTP/JSON.

## Verificación

```bash
dotnet build
dotnet test
```

## Reglas

- Commits en español (conventional commits).
- Nunca `git push` sin pedido explícito.
- No commitees `bin/`, `obj/`, `appsettings.Development.json` ni connection strings.
- Actualizá `VERSION` y `CHANGELOG.md` cuando el cambio lo amerite.
