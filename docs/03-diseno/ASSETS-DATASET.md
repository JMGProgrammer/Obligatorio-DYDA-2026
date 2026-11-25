# Lista de assets para el juego de datos

> Objetivo: reunir recursos visuales suficientes para presentar un conjunto de datos amplio, variado y coherente en REPORTEROS.

## Criterios generales

- [ ] Utilizar recursos propios, ficticios o con licencia compatible.
- [ ] Registrar autor, fuente, licencia y URL original cuando corresponda.
- [ ] Evitar escudos, marcas y fotografías oficiales sin autorización.
- [ ] Optimizar las imágenes antes de incorporarlas al proyecto.
- [ ] Usar nombres de archivo en minúsculas, sin espacios ni tildes.
- [ ] Incluir texto alternativo en las imágenes que aparezcan en la interfaz.
- [ ] Mantener una identidad diferenciada para fútbol, básquetbol y esports.

## 1. Equipos

### Cantidades recomendadas

- [ ] 12–16 equipos de fútbol.
- [ ] 10–12 equipos de básquetbol.
- [ ] 8–10 equipos de esports.
- [ ] Alcanzar un total aproximado de 30–38 equipos.

### Assets por equipo

- [ ] Logo principal cuadrado.
- [ ] Versión optimizada para miniaturas.
- [ ] Nombre y `slug` normalizados.
- [ ] Región o ciudad.
- [ ] Disciplina asociada.
- [ ] Fuente, autor y licencia del logo.

### Especificaciones

- Formato recomendado: WebP o PNG con transparencia.
- Resolución principal: `512 × 512 px`.
- Peso objetivo: menos de `200 KB`.
- Ejemplo de nombre: `team-alpha.webp`.

### Placeholders

- [ ] Placeholder general de equipo.
- [ ] Placeholder para equipos de fútbol.
- [ ] Placeholder para equipos de básquetbol.
- [ ] Placeholder para equipos de esports.

## 2. Imágenes editoriales para noticias

### Cantidades recomendadas

- [ ] 15–20 imágenes de fútbol.
- [ ] 10–15 imágenes de básquetbol.
- [ ] 10–15 imágenes de esports.
- [ ] 5 imágenes institucionales o deportivas genéricas.
- [ ] Alcanzar un total aproximado de 40–55 imágenes.

### Temáticas

- [ ] Partidos y encuentros.
- [ ] Estadios, gimnasios y arenas.
- [ ] Canchas, pelotas y tableros.
- [ ] Público y ambiente deportivo.
- [ ] Entrenamientos.
- [ ] Equipamiento deportivo.
- [ ] Computadoras, teclados y periféricos.
- [ ] Arenas y puestos de esports.
- [ ] Comunicados y anuncios institucionales.

### Variantes por imagen

- [ ] Hero: `1600 × 900 px`.
- [ ] Tarjeta: `800 × 450 px`.
- [ ] Miniatura: `400 × 225 px`.

### Metadatos

- [ ] Texto alternativo.
- [ ] Autor o fuente.
- [ ] Licencia o permiso de uso.
- [ ] URL original, si corresponde.
- [ ] Fecha de obtención.
- [ ] Disciplina asociada.

> El modelo `Articulo` todavía no almacena imágenes. Para utilizar estos recursos se deberían incorporar, como mínimo, los campos `UrlImagen`, `TextoAlternativoImagen` y `CreditoImagen`.

## 3. Competiciones y disciplinas

- [ ] 3 iconos de disciplinas: fútbol, básquetbol y esports.
- [ ] 2–3 identidades de competiciones por disciplina.
- [ ] Alcanzar un total de 6–9 identidades de competiciones.
- [ ] 3 fondos abstractos por disciplina.
- [ ] Recursos visuales para los estados `programado`, `provisional`, `finalizado` y `suspendido`.
- [ ] Placeholder general de competición.

Las identidades ficticias no deben imitar escudos federativos, ligas existentes ni marcas registradas.

## 4. Identidad visual de REPORTEROS

- [ ] Logo horizontal.
- [ ] Logo compacto.
- [ ] Isotipo del tero.
- [ ] Wordmark REPORTEROS.
- [ ] Versión para fondo claro.
- [ ] Versión para fondo oscuro.
- [ ] Versión monocromática.
- [ ] Favicon de 16, 32 y 48 px.
- [ ] Icono de aplicación de 192 y 512 px.
- [ ] Avatar social cuadrado.
- [ ] Imagen Open Graph de `1200 × 630 px`.
- [ ] Placeholder general de noticia.
- [ ] Fondos o patrones editoriales.
- [ ] Plantilla para placas de resultados.
- [ ] Plantilla para publicaciones de noticias.
- [ ] Splash e icono para la futura aplicación móvil.

## 5. Resumen de cantidades

| Categoría | Cantidad objetivo |
|---|---:|
| Logos de equipos | 30–38 |
| Imágenes editoriales originales | 40–55 |
| Identidades de competiciones | 6–9 |
| Iconos de disciplinas | 3 |
| Fondos temáticos | 9 |
| Placeholders | 5 |
| Variantes de marca | 8–12 |

El paquete completo debería contener aproximadamente **110–120 archivos**, considerando variantes y diferentes resoluciones.

## 6. Orden de implementación

1. [x] Definir equipos ficticios o confirmar qué equipos reales pueden utilizarse.
2. [x] Crear los logos y completar sus metadatos (`assets/teams/` + `assets/metadata/licenses.csv`).
3. [x] Ampliar el seed a aproximadamente 30 equipos (30 equipos sembrados).
4. [ ] Incorporar `UrlImagen`, `TextoAlternativoImagen` y `CreditoImagen` en el contrato de artículos; `AssetResolver` ya resuelve portadas por slug/título, pero esos campos siguen pendientes.
5. [x] Obtener o producir las imágenes editoriales base (`assets/news/`, portadas SVG por artículo).
6. [x] Crear las identidades de competiciones (`assets/competitions/` + `assets/disciplines/`).
7. [x] Completar el kit visual de REPORTEROS (`assets/brand/`, `assets/placeholders/`, `assets/backgrounds/`, sincronizados en `src/Reporteros.Web/wwwroot/assets/`).
8. [x] Generar partidos, clasificaciones y noticias vinculados al nuevo dataset (54 partidos, 15 noticias y clasificaciones calculadas por servicio).
9. [x] Verificar rutas rotas, textos alternativos, créditos y licencias (`assets/metadata/licenses.csv`).

## 7. Estructura sugerida

```text
assets/
├── brand/
│   ├── logos/
│   ├── icons/
│   └── social/
├── teams/
│   ├── football/
│   ├── basketball/
│   └── esports/
├── competitions/
├── disciplines/
├── news/
│   ├── football/
│   ├── basketball/
│   ├── esports/
│   └── generic/
├── backgrounds/
├── placeholders/
└── metadata/
```

## 8. Registro recomendado de licencias

Mantener un archivo CSV o JSON en `assets/metadata/` con los siguientes datos:

```text
archivo,descripcion,autor,fuente,licencia,fecha_obtencion,disciplina
```

No incorporar un asset si su origen o permiso de uso no puede determinarse.
