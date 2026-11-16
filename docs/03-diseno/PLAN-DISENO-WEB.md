# Plan iterativo de diseño web (D1–D4)

> **REPORTEROS — Centro de información deportiva uruguaya**  
> Objetivo: completar el modelado y diseño visual de la aplicación Blazor Web (`Reporteros.Web`) en 4 iteraciones cortas (2 días, 2 bloques por día), cerrando cada bloque con compilación verde y commit.

## Día 1 — Identidad, Layout y Portada

### D1 — Sistema visual y Layout base
- Aplicar identidad de marca (paleta, tipografía y logo/banner) en `app.css`, `MainLayout.razor` y `NavMenu.razor`.
- Definir estilos reutilizables para tarjetas, badges de estado (`Programado`, `Aprobado`, `Corregido`) y badges de disciplina (Fútbol, Básquetbol, Esports).
- **Cierre:** navegación responsive y coherente en todas las rutas.

### D2 — Portada (`Home.razor`)
- Conectar `Home.razor` a la API para mostrar próximos partidos, últimos resultados, noticias recientes y accesos rápidos por disciplina.
- **Cierre:** Home funcional con datos reales y enlaces directos a fichas y tablas.

## Día 2 — Vistas Públicas y Panel Admin

### D3 — Vistas públicas
- Mejorar `Partidos.razor`, `PartidoDetalle.razor`, `Clasificacion.razor`, `Noticias.razor`, `NoticiaDetalle.razor` y `Competiciones.razor`.
- Reemplazar tablas planas por tarjetas/grillas limpias donde sume, badges de estado y filtros cómodos por deporte/temporada.
- **Cierre:** recorrido completo de visitante fluido en desktop y mobile.

### D4 — Panel Admin y pulido final
- Mejorar formularios de `Admin/*` (feedback visual claro, validaciones, estados de carga).
- Revisión de consistencia visual general y smoke check de compilación (`W5` básico).
- **Cierre:** demo web lista y commiteada.
