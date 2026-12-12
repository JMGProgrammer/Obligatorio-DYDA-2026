# REPORTEROS — Documentación v1.0

> **REPORTEROS — Centro de información deportiva uruguaya**  
> Equipo: Juan Meny · Mateo Rilla · Facundo Villalba  
> Materias: DYDA + DDM — 2026  
> Versión: 1.0  
> Estado: Primera versión consolidada de documentación

---

## 1. ¿Qué es este repositorio?

REPORTEROS es un centro de información deportiva uruguaya que cubre fútbol, básquetbol y esports. Está compuesto por:

- **API ASP.NET Core Web API** (.NET 10) — frontera de confianza, autenticación JWT, reglas de negocio, persistencia MySQL vía EF Core.
- **Web Blazor Web App** (Interactive Server) — consume exclusivamente la API por HTTP/JSON.
- **Cliente móvil Expo + React Native** — consume exclusivamente la API por HTTP/JSON.

---

## 2. Estructura de esta carpeta

Esta carpeta (`REPORTEROS_Documentacion`) contiene toda la documentación del proyecto, organizada en:

```
REPORTEROS_Documentacion/
├── AGENTS.md
├── CHANGELOG.md
├── VERSION
├── README.md
├── DEFECTOS_Y_MEJORAS_REPORTEROS.md
├── DOCUMENTACION_REPORTEROS_MONOREPO_DYDA_DDM_2026.md
├── ENTREGA_REPORTEROS_DDM_DYDA_2026.md
├── PLAN-REPORTEROS-PROXIMOS-PASOS.md
├── PUNTUACION_DETALLADA_REPORTEROS.md
└── docs/
    ├── 01-producto/          # Visión, alcance, historias de usuario
    ├── 02-requisitos/        # RF, RNF, reglas de negocio
    ├── 03-diseno/            # Diseño, assets, plan de web
    ├── 04-tecnica/           # Arquitectura, API, seguridad, CORS, despliegue, diagramas de secuencia
    ├── 05-calidad/           # Plan de pruebas, evidencias, trazabilidad, calidad
    ├── 06-gestion/           # Roadmap, riesgos, decisiones, plan de implementación, checklist
    └── 07-identidad/         # Manual de marca, identidad visual
```

---

## 3. Arquitectura obligatoria

```
Blazor Web App ──HTTP/JSON──▶ ASP.NET Core Web API ──▶ Servicios ──▶ Repositorios (EF Core) ──▶ MySQL
Expo / móvil  ──HTTP/JSON──▶
```

**Regla esencial:** Blazor y el móvil **nunca consultan MySQL directamente**. Toda escritura, autorización, validación y regla de negocio reside detrás de la API.

---

## 4. Stack confirmado

| Capa | Tecnología |
|------|------------|
| API | ASP.NET Core Web API (.NET 10), Controllers |
| Web | Blazor Web App (Interactive Server) |
| Móvil | Expo + React Native |
| Base de datos | MySQL vía EF Core, Pomelo, MySqlConnector |
| Autenticación | JWT Bearer (HS256), roles: admin, editor, revisor, visitante |
| Tests | xUnit, SQLite in-memory (30 pruebas backend, 11 pruebas móviles) |
| CI | GitHub Actions (backend: build, format, test) |
| Versionado | Git, VERSION = v1.0.0, CHANGELOG.md |

---

## 5. Documentación clave por área

| Archivo | Qué contiene |
|---------|--------------|
| `VERSION` | Versión actual: `v1.0.0` |
| `CHANGELOG.md` | Registro de cambios por hito (Keep a Changelog) |
| `README.md` | Resumen del proyecto, stack, arquitectura, estado actual |
| `AGENTS.md` | Instrucciones para agentes de IA que trabajan en este repo |
| `docs/04-tecnica/SECURITY.md` | Controles de seguridad, CORS, plan de rotación de credenciales |
| `docs/04-tecnica/DIAGRAMAS-SECUENCIA.md` | Diagramas de login, editorial de noticia, publicación de resultado con auditoría |
| `docs/04-tecnica/API-CONTRACTS.md` | DTOs, contratos HTTP, política de compatibilidad |
| `docs/04-tecnica/DEPLOYMENT.md` | Cómo desplegar la API y el móvil (documentación, contexto académico) |
| `docs/05-calidad/API-EVIDENCE.md` | Evidencias del GATE API (TC-API-01 a 07) |
| `docs/05-calidad/TEST-PLAN.md` | Plan de pruebas |
| `docs/05-calidad/QUALITY.md` | Requisitos de calidad |
| `docs/05-calidad/TRACEABILITY.md` | Trazabilidad requisitos ↔ casos de prueba |
| `docs/06-gestion/PLAN-IMPLEMENTACION-PENDIENTE.md` | Plan T-01 a T-25, cronograma, checklist maestro de entrega |
| `docs/06-gestion/DECISIONS.md` | Decisiones técnicas tomadas |
| `docs/06-gestion/RISKS.md` | Registro de riesgos |
| `docs/06-gestion/ROADMAP.md` | Roadmap por hitos H0–H5 |
| `docs/06-gestion/TEAM-WORKFLOW.md` | Flujo de trabajo del equipo |
| `docs/07-identidad/MASTER-BRANDING-Y-PRODUCTO.md` | Identidad visual y propuesta de producto |
| `mobile/README.md` | Pasos para que un evaluador externo instale y corra la app móvil |

---

## 6. Cómo verificar el proyecto

```bash
# Desde la raíz del repositorio Obligatorio-DYDA-2026:
dotnet build Reporteros.sln --configuration Release
dotnet test Reporteros.sln --configuration Release
dotnet format Reporteros.sln --verify-no-changes

# Móvil:
cd mobile
npm install
npx tsc --noEmit
npx expo lint
npm test
```

---

## 7. Pendientes para la defensa

- Pruebas manuales en vivo Blazor (TC-API-01, TC-API-02).
- Checklist manual de CRUD de las 14 entidades contra MySQL local.
- Capturas de pantalla de la app y la web (T-24).
- Verificación en dispositivo físico de Expo Go y cambio de IP LAN.

---

## 8. Reglas de trabajo

- Commits en español (conventional commits).
- Nunca `git push` sin pedido explícito.
- No commitear `bin/`, `obj/`, `appsettings.Development.json` ni connection strings.
- Actualizar `VERSION` y `CHANGELOG.md` cuando se cierre una fase importante.

---

*Este archivo es la primera versión consolidada de la documentación de REPORTEROS. Se actualizará a medida que avance el proyecto.*
