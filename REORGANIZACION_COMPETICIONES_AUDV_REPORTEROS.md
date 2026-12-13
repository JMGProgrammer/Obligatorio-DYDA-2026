# REPORTEROS — Reorganización realista del módulo Esports AUDV

**Documento de implementación para corregir las competiciones ficticias existentes.**  
**Fecha de referencia:** 13/12/2026.  
**Objetivo:** sustituir las ligas genéricas de demostración por una estructura basada en las competiciones documentadas por AUDV/FUFV, conservando los equipos ya cargados y vinculándolos únicamente donde exista evidencia.

---

## 1. Diagnóstico del estado actual

En la captura actual de REPORTEROS aparecen estas competiciones:

- Copa EA Sports FC — 2026
- Liga Uruguaya de CS2 — 2026
- Liga Uruguaya de LoL — 2026 Split 1
- Liga Uruguaya de Valorant — 2026

El problema no es solamente el nombre: son registros de demostración que aparentan ser torneos oficiales y actuales. No deben publicarse como competiciones reales de AUDV si no hay una fuente que los respalde.

### Acción requerida

1. Identificar y retirar/archivar las cuatro competiciones ficticias.
2. No borrar los equipos que ya se cargaron correctamente.
3. Reutilizar esos equipos y relacionarlos con las competiciones reales únicamente cuando la participación esté documentada.
4. No convertir automáticamente todos los equipos existentes en participantes de todas las ligas.
5. Mantener el videojuego como entidad independiente de la competición.

**Importante:** si un registro ficticio ya tiene partidos, tablas o resultados de prueba, conservarlo en seed/demo o eliminar esos datos de prueba según las convenciones del proyecto. No mezclarlos con el histórico real.

---

## 2. Jerarquía correcta del dominio

La jerarquía debe ser:

```text
AUDV
├── FUFV (rama / legado de fútbol virtual)
│   ├── eLiga FUFV
│   │   ├── Temporada T32
│   │   │   ├── Apertura
│   │   │   └── Clausura
│   │   └── Temporada T31
│   │       ├── Apertura
│   │       └── Clausura
│   ├── SuperLiga FUFV
│   │   └── Ediciones / temporadas
│   └── Copa Uruguay FUFV
│       └── Ediciones / grupos / eliminatorias
└── Otras disciplinas AUDV
    └── LPU (League of Legends)
        ├── Season / edición
        │   ├── Split 1
        │   └── Split 2
        └── Playoffs / final
```

Esta estructura distingue tres conceptos:

- **Organización:** AUDV o FUFV.
- **Competición:** eLiga FUFV, SuperLiga FUFV, Copa Uruguay FUFV o LPU.
- **Edición/temporada:** la instancia concreta que se juega en un período determinado, con fase, split o ronda.

No crear una nueva competición para cada Apertura, Clausura o Split. Son ediciones/fases de una competición matriz.

### Nota institucional

AUDV comunicó en agosto de 2023 que evolucionaba desde la identidad FUFV para abarcar otros deportes virtuales, manteniendo el legado de fútbol virtual. En REPORTEROS, AUDV debe ser la organización paraguas y FUFV debe conservarse como identidad federativa/histórica de los torneos de fútbol virtual.

---

## 3. Competiciones que deben existir

### 3.1 eLiga FUFV

**Nombre visible:** eLiga FUFV  
**Juego:** EA SPORTS FC (históricamente FIFA; usar el título/edición correspondiente a cada temporada).  
**Organización:** FUFV / AUDV según el período y la fuente.  
**Tipo:** liga de temporada.  
**Logo:** `eliga-fufv-logo.webp`.

La evidencia de AUDV muestra ediciones separadas de Apertura y Clausura dentro de una misma temporada, por ejemplo:

- `eLIGA FUFV T 32 - APERTURA`
- `eLIGA FUFV T 32 - CLAUSURA`
- `eLIGA FUFV T 31 - APERTURA`
- `eLIGA FUFV T 31 - CLAUSURA`

Por lo tanto, la organización recomendada para REPORTEROS es:

```text
eLiga FUFV
└── Temporada T32
    ├── Apertura
    └── Clausura
```

No inventar el número de temporada que corresponda a 2026. Mantener los números oficiales de temporada publicados por FUFV/AUDV. Si se crea una temporada futura o de demostración, marcarla como propuesta/no oficial.

**Cómo presentar la ficha:**
- Cabecera: logo eLiga FUFV.
- Subtítulo: `Fútbol virtual · EA SPORTS FC`.
- Selector de temporada: T32, T31, etc.
- Dentro de cada temporada: pestañas Apertura y Clausura.
- Cada fase puede tener sus propias fechas, tabla, fixture, participantes y campeón.
- Los equipos participantes se muestran por edición; no se presume que todos compiten en ambas fases.

**Divisiones:** la web de AUDV describe divisiones con el objetivo de llegar a la SuperLiga, la máxima categoría. El modelo debe permitir que la eLiga tenga divisiones/categorías, sin asumir que todos los torneos o temporadas usaron exactamente el mismo número o nombre de divisiones. Cargar esos niveles cuando la fuente de la edición los confirme.

### 3.2 SuperLiga FUFV

**Nombre visible:** SuperLiga FUFV  
**Juego:** EA SPORTS FC / FIFA, según edición.  
**Tipo:** máxima categoría del fútbol virtual FUFV.  
**Logo:** `superliga-fufv-logo.webp`.

AUDV describe la SuperLiga como la máxima categoría del fútbol virtual y señala que las divisiones tienen como objetivo llegar a ella. Por eso no debe aparecer como una liga genérica distinta de la eLiga por simple invención: debe representarse como la competición/categoría superior del ecosistema FUFV.

**Modelo de datos recomendado:**
- Competición matriz: `SuperLiga FUFV`.
- Edición: temporada oficial identificada por el nombre publicado.
- Participantes: clubes/equipos que efectivamente figuran en esa edición.
- Relación con eLiga: relación jerárquica o de categoría dentro del sistema FUFV, no una relación inventada de campeón/ascenso si no se conoce el reglamento de esa temporada.

No afirmar que el campeón de Apertura o Clausura asciende, desciende o clasifica automáticamente a una final si la fuente no lo especifica.

### 3.3 Copa Uruguay FUFV

**Nombre visible:** Copa Uruguay FUFV (AUDV también puede mostrarla como “Copa Uruguay”).  
**Juego:** EA SPORTS FC / FIFA, según edición.  
**Tipo:** copa nacional.  
**Logo:** `copa-uy-fufv-logo.png`.

La descripción pública de AUDV indica que participan todos los equipos sin distinción de divisiones y que la Copa Uruguay FUFV otorga una estrella plateada al escudo del equipo.

**Estructura de cada edición:**

```text
Copa Uruguay FUFV
└── Edición / temporada
    ├── Fase de grupos (si corresponde)
    │   ├── Grupo A
    │   └── Grupo B
    └── Eliminatorias / final (si corresponde)
```

No asumir que todas las ediciones tienen el mismo formato. Algunas ediciones históricas muestran grupos; modelar las fases según el torneo concreto.

**Regla fundamental:** la Copa Uruguay no es una división de la eLiga. Es una competición de copa independiente que puede incluir equipos de distintas divisiones.

### 3.4 LPU — Liga Uruguaya de League of Legends

**Nombre visible:** LPU  
**Nombre completo:** Liga Uruguaya de League of Legends.  
**Juego:** League of Legends.  
**Organización:** AUDV/FUFV según la edición y la fuente histórica.  
**Logo:** no aparece entre los archivos que el usuario ya consiguió. Usar placeholder propio hasta obtener el logo oficial.

La web de AUDV registra temporadas LPU (por ejemplo LPU T-7) y el blog de AUDV documenta Season 1 y Season 2, con fase regular y final presencial. También documenta finales al mejor de cinco (Bo5).

**Estructura propuesta para REPORTEROS:**

```text
LPU
└── Temporada 2026 (solo si se confirma oficialmente)
    ├── Split 1
    │   ├── Fase regular
    │   └── Playoffs / final
    └── Split 2
        ├── Fase regular
        └── Playoffs / final
```

**Aclaración importante:** dos splits por año es una propuesta organizativa razonable para REPORTEROS, no una afirmación de que AUDV haya publicado oficialmente ese calendario para 2026. La evidencia pública consultada muestra temporadas/ediciones LPU y fases finales, pero no confirma un calendario 2026 de dos splits.

Si no existe confirmación oficial de LPU 2026:
- Mostrar `LPU` como competición conocida/histórica.
- Mostrar las temporadas verificadas en el archivo.
- Dejar `Split 1` y `Split 2` como estructura preparada o propuesta, no como eventos reales.
- No crear equipos, fixture, tabla ni campeón ficticio.

**Formato competitivo:** usar fase regular y playoffs como modelo de producto configurable. No fijar cantidad de equipos, jornadas, sistema de puntos o bracket sin reglamento de la edición. Bo5 está documentado para finales históricas concretas, pero no debe imponerse a todas las fases.

---

## 4. Qué logos debe usar cada elemento

### Logos que ya existen

| Archivo | Debe usarse para | No debe usarse para |
|---|---|---|
| `audv_logo.png` | Asociación / cabecera institucional AUDV | Logo de una liga |
| `fufv-logo.png` | Federación / identidad del fútbol virtual | Logo de un club |
| `eliga-fufv-logo.webp` | eLiga FUFV | SuperLiga o Copa |
| `superliga-fufv-logo.webp` | SuperLiga FUFV | eLiga o Copa |
| `copa-uy-fufv-logo.png` | Copa Uruguay FUFV | Liga regular |
| `ea-fc27-logo.png` | Juego EA SPORTS FC 27, si esa es la edición usada | Logo de la competición |
| `ea-fc27-logo-negative.png` | Variante para fondos oscuros | Sustituto del logo de liga |
| `ea-fifa-old-logo.png` | Juegos/temporadas históricas FIFA | Identidad actual universal |
| `PlayStation_logo.webp` | Plataforma, cuando corresponda | Juego o competición |
| `puma-logo.png` / `puma-logo-negative.png` | Patrocinador AUDV, si se muestra el patrocinio | Logo de liga o equipo |
| `antel-gaming-logo.png` | Partner/patrocinador solo si la relación está confirmada para ese evento | Organizador automático |
| `logotipo_pedidosya.jpg` | Partner/patrocinador solo en las ediciones donde esté documentado | Logo de liga |
| `iesf-logo.png`, `gef-logo.png` | Organismos internacionales | Logo de selección o torneo local |
| `comite-olimpico-uy-logo.png` | Organismo institucional relacionado, si aplica | Logo AUDV |
| `gotf-logo.png` | Evento Games of the Future, cuando sea relevante | Logo de una liga AUDV |

### Logo faltante: LPU

No reutilizar el logo de AUDV, FUFV ni de League of Legends como si fuera el logo oficial de LPU.

Orden de preferencia:
1. Conseguir el logo oficial de LPU.
2. Mientras tanto, crear un placeholder tipográfico de REPORTEROS: `LPU` con una marca visual neutra.
3. Cuando se consiga el archivo oficial, reemplazar el `logoUrl` en los datos, sin cambiar el modelo ni la interfaz.

### Logo del juego vs logo de la competición

En cada tarjeta o detalle:
- El logo de la competición es la imagen principal.
- El juego se muestra como etiqueta secundaria o icono pequeño.
- El logo de la organización puede aparecer como metadato o en la cabecera institucional.
- No colocar el logo EA FC como si fuera el logo de eLiga FUFV.

---

## 5. Equipos: cómo reutilizar los que ya se cargaron

Los equipos existentes deben permanecer como entidades independientes.

Cada equipo debe poder tener:
- nombre oficial;
- slug;
- logo propio o placeholder;
- juego/disciplina;
- club matriz, si corresponde y está confirmado;
- estado de actividad;
- participaciones por competición y edición;
- fuentes de cada participación.

### Relación correcta

```text
Equipo
└── Participación (teamEntry)
    ├── Competición
    ├── Edición
    ├── Fase / división / grupo
    ├── Estado de participación
    └── Fuente
```

No guardar un simple array `competitions: ["LPU", "Copa Uruguay"]` en el equipo si se necesita historial por temporada. La relación debe apuntar a una edición concreta.

### Ejemplos de registros históricos documentados

La Copa Uruguay T30 muestra, entre otros, a De Rebote, Treinta y Tres eSports, Nacional, Racing eSports y PDA esports EAFC en el Grupo A. Eso prueba participación en esa edición concreta, no actividad actual en 2026.

Para League of Legends, publicaciones históricas de AUDV mencionan a Peñarol, EDM, Abstract, Charrúa y Fénix en eventos/temporadas concretos. Deben vincularse a esas ediciones históricas, no a una LPU 2026 no verificada.

**Regla:** un equipo puede existir en el directorio sin estar participando actualmente en una competición. Mostrar `Histórico`, `Sin actividad reciente verificada` o `Estado por confirmar` según corresponda.

---

## 6. Modelo de datos sugerido

Adaptar nombres y tipos a la arquitectura actual de REPORTEROS. No crear una segunda base paralela si ya existen entidades reutilizables.

### Competition

```ts
type Competition = {
  id: string;
  slug: string;
  name: string;
  shortName?: string;
  organizerId: string;       // AUDV o FUFV
  gameId: string;
  type: "league" | "cup";
  logoUrl?: string;
  description?: string;
  status: "active" | "inactive" | "historical" | "unverified";
  sourceIds: string[];
};
```

### Edition

```ts
type CompetitionEdition = {
  id: string;
  competitionId: string;
  name: string;              // "T32", "2026", "Season 2"
  year?: number;
  seasonLabel?: string;      // "T32"
  phase?: "apertura" | "clausura" | "split_1" | "split_2" | "regular" | "playoffs";
  status: "upcoming" | "ongoing" | "completed" | "historical" | "unverified";
  startDate?: string;
  endDate?: string;
  sourceIds: string[];
};
```

### TeamEntry

```ts
type TeamEntry = {
  id: string;
  teamId: string;
  editionId: string;
  division?: string;
  group?: string;
  placement?: number;
  participationStatus: "confirmed" | "historical" | "unverified";
  sourceIds: string[];
};
```

### Fases internas

Si una edición necesita múltiples fases (grupos, playoffs, final), agregar una entidad `CompetitionStage` vinculada a `editionId`. No representar cada grupo como una liga independiente.

---

## 7. Navegación e interfaz recomendada

### Listado principal `/esports`

En lugar de una lista de ligas ficticias, organizar por disciplina:

**Fútbol virtual — FUFV**
- eLiga FUFV
- SuperLiga FUFV
- Copa Uruguay FUFV

**League of Legends**
- LPU

Cada tarjeta debe incluir:
- logo oficial de la competición;
- nombre;
- juego;
- organización;
- tipo (liga/copa);
- estado real de la edición más reciente verificada.

No mostrar `Temporada: 2026` automáticamente. La temporada debe venir de la edición seleccionada y de una fuente.

### Detalle de eLiga FUFV

```text
[eLiga FUFV logo] eLiga FUFV
EA SPORTS FC · FUFV

Temporada: T32
[ Apertura ] [ Clausura ]

Tabla | Fixture | Equipos | Resultados
```

El selector debe cambiar de edición/fase, no crear dos competiciones diferentes.

### Detalle de SuperLiga FUFV

```text
[SuperLiga logo] SuperLiga FUFV
EA SPORTS FC · Máxima categoría FUFV

Edición / temporada
Tabla | Fixture | Equipos | Campeón
```

Mostrar únicamente las secciones para las que existan datos.

### Detalle de Copa Uruguay FUFV

```text
[Copa Uruguay logo] Copa Uruguay FUFV
EA SPORTS FC · Copa nacional

Edición
Grupos | Eliminatorias | Fixture | Equipos
```

### Detalle de LPU

```text
[LPU placeholder/logo] Liga Uruguaya de League of Legends
League of Legends · AUDV

Temporada
[Split 1] [Split 2]

Fase regular | Playoffs | Equipos | Resultados
```

Si no existe edición vigente confirmada, el detalle debe abrir en el archivo histórico y mostrar una nota editorial clara. Los splits pueden estar preparados en el modelo, pero no deben aparecer como torneos activos falsos.

---

## 8. Seed inicial: qué crear y qué no

### Crear como competiciones matrices

| ID sugerido | Nombre | Juego | Logo |
|---|---|---|---|
| `eliga-fufv` | eLiga FUFV | EA SPORTS FC | `eliga-fufv-logo.webp` |
| `superliga-fufv` | SuperLiga FUFV | EA SPORTS FC | `superliga-fufv-logo.webp` |
| `copa-uruguay-fufv` | Copa Uruguay FUFV | EA SPORTS FC | `copa-uy-fufv-logo.png` |
| `lpu` | Liga Uruguaya de League of Legends | League of Legends | Placeholder LPU |

### Crear como ediciones solo cuando haya evidencia

- eLiga FUFV T32 — Apertura.
- eLiga FUFV T32 — Clausura.
- eLiga FUFV T31 — Apertura.
- eLiga FUFV T31 — Clausura.
- Copa Uruguay FUFV T32 — grupos/fases que estén documentadas.
- Copa Uruguay FUFV T30 — Grupo A y demás grupos confirmados.
- LPU Season 1.
- LPU Season 2.
- LPU T-7, si se incorpora la edición visible en AUDV.

No crear una edición `2026` solo porque el sistema actual tenga esa etiqueta. No hay que convertir un año de prueba en dato oficial.

### No crear todavía

- Liga Uruguaya de CS2 (como liga nacional AUDV 2026), sin fuente que confirme esa competición.
- Liga Uruguaya de Valorant (como liga nacional AUDV 2026), sin fuente que confirme esa competición.
- Copa EA Sports FC, si se refiere a la Copa Uruguay real: debe llamarse Copa Uruguay FUFV y usar su logo.
- LPU Split 1 / Split 2 de 2026 como ediciones reales hasta tener confirmación oficial.
- Campeones, fixtures, standings o fechas inventadas.

---

## 9. Fuentes consultadas y qué respaldan

1. **AUDV — página principal:** https://audv.uy/  
   Muestra eLiga FUFV T32 Apertura y Clausura, LPU T-7, Copa Uruguay y describe la Copa Uruguay como abierta a equipos de distintas divisiones. También describe la SuperLiga como máxima categoría del fútbol virtual.

2. **AUDV — listado de torneos:** https://audv.uy/tournaments  
   El listado consultado expone 63 registros y muestra, entre otros, LPU T-7, Copa Uruguay FUFV T32, eLiga FUFV T32 Clausura y Apertura, además de ediciones T31. Es un archivo de torneos, no prueba de que todos sigan activos hoy.

3. **AUDV — Copa Uruguay T30 Grupo A:** https://audv.uy/tournaments/68  
   Evidencia la participación de De Rebote, Treinta y Tres eSports, Nacional, Racing eSports y PDA esports EAFC en ese grupo/edición.

4. **AUDV — resultado eLiga FUFV T32 Clausura:** https://www.audv.uy/tournaments/77/games/8380  
   Ejemplo de partido entre Cerrito eSports y Sportivo Bella Italia dentro de eLiga FUFV T32 Clausura.

5. **AUDV Blog — anuncio institucional AUDV:** https://blog.audv.uy/2023/08/asociacion-uruguaya-de-deportes-virtuales-audv/  
   Explica la evolución desde FUFV hacia AUDV y la continuidad del legado de fútbol virtual.

6. **AUDV Blog — Season 1 LPU:** https://blog.audv.uy/2022/10/penarol-campeon-en-la-season-1-lpu-league-of-legends/  
   Documenta la final Peñarol vs EDM, la fase regular y final al mejor de cinco.

7. **AUDV Blog — final presencial LPU Season 2:** https://blog.audv.uy/2023/02/final-presencial-lpu-en-lifecinemas/  
   Documenta la final presencial de Season 2 entre Abstract y Peñarol, en Bo5.

### Separación entre hechos y propuesta

**Respaldado por AUDV:** los nombres eLiga FUFV, SuperLiga FUFV, Copa Uruguay, LPU; la existencia de Apertura/Clausura en eLiga T31/T32; SuperLiga como máxima categoría; Copa Uruguay abierta a equipos de diferentes divisiones; temporadas LPU históricas y finales Bo5.

**Propuesta de diseño de REPORTEROS:** mantener una competición matriz con ediciones/fases, ofrecer dos splits anuales para LPU cuando se defina una temporada, y usar la navegación/pestañas descritas. Esto ordena la información, pero no debe confundirse con un calendario oficial anunciado por AUDV.

---

## 10. Prompt para el agente que hará el rework

Reorganiza el módulo Esports existente de REPORTEROS siguiendo estrictamente `REORGANIZACION_COMPETICIONES_AUDV_REPORTEROS.md`.

### Antes de modificar
1. Inspecciona los registros actuales de competiciones ficticias y sus relaciones.
2. Identifica los equipos existentes y conserva sus IDs, logos y datos válidos.
3. Determina cómo se modelan hoy juegos, ligas, temporadas, equipos, fixtures y resultados.
4. Presenta un breve plan de migración para evitar pérdida de datos.

### Cambios requeridos
- Reemplazar los registros ficticios `Copa EA Sports FC`, `Liga Uruguaya de CS2`, `Liga Uruguaya de LoL` y `Liga Uruguaya de Valorant` por las competiciones matrices reales descritas en este documento.
- Crear eLiga FUFV, SuperLiga FUFV, Copa Uruguay FUFV y LPU.
- Mantener Apertura y Clausura como ediciones/fases de eLiga, no como ligas independientes.
- Preparar LPU para Split 1 y Split 2, pero no publicar splits de 2026 como oficiales sin fuente.
- Conservar todos los equipos cargados y asociarlos solo a participaciones documentadas.
- No crear resultados, fechas, temporadas, equipos ni estados actuales ficticios.
- Mantener CS2 y Valorant como juegos disponibles en el catálogo si el proyecto los necesita, pero no inventar ligas AUDV.
- Aplicar los logos locales exactos:
  - eLiga: `eliga-fufv-logo.webp`
  - SuperLiga: `superliga-fufv-logo.webp`
  - Copa Uruguay: `copa-uy-fufv-logo.png`
  - AUDV: `audv_logo.png`
  - FUFV: `fufv-logo.png`
  - LPU: placeholder neutral hasta obtener el logo oficial.
- El logo del videojuego EA SPORTS FC debe ser secundario y no sustituir los logos de las competiciones.
- Distinguir histórico, actual confirmado, futuro confirmado y sin verificar.
- Mantener el estilo visual actual de REPORTEROS y el responsive.

### Migración y control de calidad
- No borrar equipos ni IDs sin justificación.
- Archivar o retirar los registros ficticios de la interfaz pública.
- Si hay partidos de prueba, no mezclarlos con datos reales.
- Actualizar relaciones de equipos con `competitionEdition`/participación.
- Verificar rutas de logos, páginas de detalle, filtros y navegación.
- Ejecutar build/tests.

### Informe final obligatorio
1. Competiciones ficticias retiradas/archivadas.
2. Competiciones matrices reales creadas.
3. Ediciones creadas y fuentes de cada una.
4. Equipos preservados y participaciones asociadas.
5. Datos que quedaron sin verificar.
6. Archivos modificados y migraciones ejecutadas.
7. Resultado de build/tests y capturas.

**Criterio de éxito:** el módulo deja de mostrar ligas ficticias con apariencia oficial y pasa a representar el ecosistema FUFV/AUDV con competiciones, temporadas y fases correctamente separadas.
