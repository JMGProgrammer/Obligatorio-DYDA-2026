# INFORMATION-ARCHITECTURE — Mapa del sitio y flujos

> **REPORTEROS — Centro de información deportiva uruguaya**  
> Equipo: Juan Meny · Mateo Rilla · Facundo Villalba  
> **Stack confirmado por el equipo:** ASP.NET Core Web API (C#) · MySQL · Blazor Web App (.NET) · Expo + React Native (Expo Go) vía HTTP/JSON.
> Estado: especificación de trabajo; validar exigencias específicas con la docencia.

## 1. Árbol de navegación público
```text
/
├── partidos/
│   └── {id}/
├── clasificacion/
├── competiciones/
│   └── {id}/
├── equipos/
│   └── {id}/
└── noticias/
    └── {slug}/

Rutas implementadas con ID numérico. Las rutas por slug y las secciones `futbol/`, `basquetbol/`, `esports/` siguen en el diseño (los filtros por disciplina se resuelven dentro de `/` y `/partidos`).
```

## 2. Árbol privado
```text
/admin/login
/admin
├── encuentros
├── resultados/revision
├── competiciones
├── temporadas
├── equipos
├── juegos
├── noticias
├── fuentes
├── auditoria (según permiso)
└── usuarios (solo admin)
```

## 3. Fichas
- **Inicio:** hero, últimos resultados, próximos encuentros, noticias y accesos de disciplina.
- **Disciplina:** contexto, selector de competición/temporada, calendario, tablas o cuadro, noticias.
- **Competición:** identificación, organizador si verificable, formato, temporadas, participantes, fixture.
- **Encuentro:** competición, equipos, hora, estado, resultado, fases/mapas aplicables, fuente y actualización.
- **Equipo:** escudo autorizado o placeholder, descripción, encuentros y competencias relacionadas.
- **Noticia:** título, bajada, cuerpo, autor, timestamps, fuentes y recursos autorizados.

## 4. Flujos críticos
**Consulta:** Inicio → Fútbol → competición → encuentro → fuente/actualización. **Edición:** Login → crear competición/temporada → crear equipos → encuentro → resultado provisional → revisar/aprobar → consultar públicamente. **Corrección:** detalle admin → solicitar cambio → motivo → validación → persistencia atómica → actualización de tabla → auditoría.

## 5. Manejo de URLs y fallos
IDs internos inmutables; slugs amigables únicos por contexto; preservar filtros en query string; 404 para inexistente, 403 para prohibido; contenido no publicado no indexable; redireccionar slugs modificados si existe contenido público previo.

## 6. Permisos de navegación
Ocultar navegación administrativa a visitantes como UX, pero validar cada petición desde servidor. No exponer metadata privada en el HTML/JSON público.


## Integración académica y reglas de arquitectura obligatorias (v2)
- La **API ASP.NET Core (C#)** es dueña del negocio, los permisos, las reglas de publicación y los reportes; gestiona MySQL desde una capa de infraestructura.
- La interfaz **Blazor Web App** no abre conexiones MySQL ni calcula resultados oficiales por cuenta propia; consume DTO JSON por HTTP, incluso en administración.
- El cliente móvil Expo + React Native reutiliza esos endpoints. El cliente no necesita conocer tablas ni clases Entity Framework.
- El MVP puede demostrarse con datos ficticios rotulados y carga editorial manual; noticias/resultados oficiales o en vivo solo con fuente verificable.
- Los errores HTTP de la API, versiones y contratos se especifican en `../04-tecnica/API.md` y `../04-tecnica/API-CONTRACTS.md`.


## Mapa entre URL Blazor y recurso API
`/partidos` → `GET /api/v1/partidos/por-temporada/{id}`; `/partidos/{id}` → `GET /api/v1/partidos/{id}`; `/clasificacion` → `GET /api/v1/temporadas/{id}/clasificacion`; `/competiciones/{id}` → `GET /api/v1/competiciones/{id}`; `/equipos/{id}` → `GET /api/v1/equipos/{id}/perfil`; `/noticias` → `GET /api/v1/articulos`. Los formularios administrativos usan los endpoints protegidos de `/api/v1`. El navegador nunca genera queries SQL.
