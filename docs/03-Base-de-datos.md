# 3. Base de datos y persistencia

## 3.1 Propósito

MySQL es la **única base de datos operativa** para API, web y futuro móvil. Las aplicaciones cliente no gestionan su propia copia autoritativa. La persistencia se encapsula en Infrastructure.

## 3.2 Entidades principales

| Tabla | Campos clave | Notas |
| :---- | :---- | :---- |
| `deportes` | id, slug, nombre, tipo | tipo: tradicional/esports |
| `juegos` | id, slug, nombre | Solo esports |
| `competiciones` | id, deporte_id, juego_id?, nombre, ambito, formato | |
| `temporadas` | id, competicion_id, etiqueta, inicio, fin, estado, reglas_json | Vigencia y reglamento por temporada |
| `equipos` | id, nombre, slug, region?, url_logo? | Datos mínimos |
| `equipos_temporada` | id, temporada_id, equipo_id | Índice único `(temporada_id, equipo_id)` |
| `partidos` | id, temporada_id, equipo_local_id, equipo_visitante_id, programado_en, estado, puntos_local?, puntos_visitante?, version, publicado_en?, actualizado_en | Reglas específicas y FK |
| `eventos_partido` | id, partido_id, tipo_evento, minuto_o_ronda?, metadatos_json? | |
| `revisiones_resultado` | id, partido_id, editor_usuario_id, anterior_json, nuevo_json, motivo, cambiado_en | Historial inmutable |
| `fuentes` | id, titulo, url?, capturado_en?, confianza?, atribución | |
| `articulos` | id, autor_usuario_id, slug, titulo, resumen, cuerpo, estado, publicado_en?, actualizado_en | No publicar borradores |
| `articulos_deporte` | articulo_id, deporte_id | PK compuesta |
| `usuarios` | id, nombre, email, password_hash, rol, activo, version_sesión | Password hasheado |
| `registros_auditoria` | id, actor_usuario_id, accion, tipo_entidad, entidad_id, ocurrido_en, detalles_json | |
| `EstadosSimulacion` | id, estado, velocidad, intervalo, suspendido | Para simulación de demostración |

## 3.3 Reglas relacionales críticas

- Equipo local ≠ visitante. Ambos habilitados en la temporada.
- Puntuación solo valores no negativos; no nulos cuando se publica resultado final.
- Partido `finalizado` no cambia sin corrección justificada, autorización, control de versión y auditoría.
- `unique(slug)` donde corresponda.
- Índices: `(season_id, scheduled_at)`, `(status, published_at)`, `(competition_id, start_at)`.
- FK con `ON DELETE RESTRICT` cuando hay historial.
- `version` entero monotónico para concurrencia optimista.

## 3.4 Migraciones versionadas

`Inicial`, `SeedDatosPrueba`, `AddPasswordHash`, `SeedDatosPruebaAmpliado`, `AddSimulacionYEquipos2026`.

Aplicar con: `cd src/Reporteros.Api && dotnet ef database update`.

Total sembrado: 254 filas en 14 entidades (3 deportes, 30 equipos, 13 temporadas, 76 inscripciones, 54 partidos, 14 eventos, 5 revisiones, 15 noticias, auditoría).

## 3.5 Reglas de negocio

- **RN-01:** Solo datos aprobados son públicos como resultados confirmados.
- **RN-02:** Corregir marcador publicado requiere rol autorizado, motivo y auditoría.
- **RN-03:** Una misma fuente puede asociarse a varios registros.
- **RN-04:** Ausencia de dato no se transforma en valor cero.

Fútbol: marcadores enteros ≥ 0; victoria 3 pts, empate 1, derrota 0 (propuesta, no automática).  
Básquetbol: puntos enteros no negativos; tiempos suplementarios solo con detalle.  
Esports: torneo asociado a videojuego; series BO1/BO3/BO5.

Flujo editorial: `draft` → `in_review` → `published` → `archived`; opcional `rejected` con comentario.
