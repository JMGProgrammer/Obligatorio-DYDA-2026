# TEST-PLAN — Plan de verificación

> **REPORTEROS — Centro de información deportiva uruguaya**  
> Equipo: Juan Meny · Mateo Rilla · Facundo Villalba  
> **Stack confirmado por el equipo:** ASP.NET Core Web API (C#) · MySQL · Blazor Web App (.NET) · Expo + React Native (Expo Go) vía HTTP/JSON.
> Estado: especificación de trabajo; validar exigencias específicas con la docencia.

## 1. Estrategia
Pirámide: unitarias para reglas y clasificación; integración para persistencia/autorización/API; E2E para navegación y flujo editorial; pruebas manuales de responsive y accesibilidad. Evidencia: ID, versión, datos, pasos, esperado, obtenido, captura/log y responsable.

## 2. Casos prioritarios
| ID | Escenario | Esperado |
|---|---|---|
| TC-01 | Visitante abre home | Datos públicos sin sesión |
| TC-02 | Filtro por deporte/fecha | Resultados pertinentes |
| TC-03 | Partido sin fuente | Aviso de disponibilidad/verificación según política |
| TC-04 | Resultado en borrador | No visible como final público |
| TC-05 | Editor intenta gestionar usuarios | 403 |
| TC-06 | Usuario anónimo publica resultado | 401/403 |
| TC-07 | Revisor aprueba resultado válido | Se publica y registra auditoría |
| TC-08 | Corrección sin motivo | Rechazada sin afectar marcador |
| TC-09 | Dos revisores envían versiones distintas | Segundo obtiene 409 y no sobreescribe |
| TC-10 | Tabla de fútbol con 3-1-0 y varios partidos | Clasificación calculada conforme reglamento de demo |
| TC-11 | BO3 esports 3-1 | Rechazado por formato |
| TC-12 | Básquetbol empate final no permitido | Validación correspondiente |
| TC-13 | Búsqueda sin coincidencias | Estado vacío accesible |
| TC-14 | Artículo no publicado | Invisible para visitante |
| TC-15 | XSS en cuerpo de noticia | Script no ejecutado |
| TC-16 | Hora UTC presentada al usuario | Hora correcta Uruguay |
| TC-17 | Móvil 360px | Sin controles fuera de pantalla ni pérdida de acciones |
| TC-18 | Navegación con teclado | Foco visible, controles operables |

## 3. Datos de prueba
Semillas sintéticas identificadas, incluyendo competiciones y partidos por tres deportes; un partido suspendido; un resultado provisional; una noticia borrador; marcador corregido; serie BO3 y conjunto de standings con empate por puntos.

### Abundancia requerida antes de pasar a la Web (gate API)
La API no se considera estable hasta contar con datos de prueba abundantes y representativos que ejerciten todos los caminos críticos. Mínimo requerido:
- Las 3 disciplinas (fútbol, básquetbol, esports) con al menos 2 competiciones cada una.
- Partidos en estados: programado, en juego, finalizado, suspendido, cancelado.
- Resultados en borrador, aprobado y corregido (con auditoría antes/después).
- Serie esports BO3 completa (2-1) y una inválida (3-1) para validar formato.
- Standings con empate por puntos y desempate por reglamento.
- Noticia en borrador, publicada y archivada.
- Al menos un partido sin fuente verificable (para TC-03) y un usuario por rol (anónimo, editor, revisor, admin).

> Cobertura del seed ampliado (2026-11-25): 3 disciplinas, 9 competiciones, 13 temporadas, 30 equipos y 54 partidos con siete estados (`programado`, `en_juego`, `finalizado`, `provisional`, `suspendido`, `publicado`, `cancelado`); 5 revisiones con auditoría antes/después, caso BO3 2-1 y caso inválido 3-1; noticias `publicada`, `borrador` y `archivada`. Los empates y desempates de standings se ejercitan con los partidos `finalizado`/`publicado`.

La validación de la API con cliente HTTP independiente (TC-API-01..07) se ejecuta sobre este seed antes de iniciar cualquier componente Blazor.

## 4. Defectos
Severidad S1: acceso indebido, datos públicos falsos por bug, pérdida/corrupción. S2: flujo principal roto. S3: visual o funcional secundario. Para cerrar S1/S2 debe existir prueba de regresión.

## 5. Criterio de salida propuesto
Todos los P0 implementados o excepciones aprobadas por docentes; 100% de pruebas críticas ejecutadas y aprobadas; ningún S1/S2 abierto; demostración de publicación/corrección sin datos reales mal atribuidos; documentación y seed reproducibles.


## Integración académica y reglas de arquitectura obligatorias (v2)
- La **API ASP.NET Core (C#)** es dueña del negocio, los permisos, las reglas de publicación y los reportes; gestiona MySQL desde una capa de infraestructura.
- La interfaz **Blazor Web App** no abre conexiones MySQL ni calcula resultados oficiales por cuenta propia; consume DTO JSON por HTTP, incluso en administración.
- El cliente móvil Expo + React Native reutiliza esos endpoints. El cliente no necesita conocer tablas ni clases Entity Framework.
- El MVP puede demostrarse con datos ficticios rotulados y carga editorial manual; noticias/resultados oficiales o en vivo solo con fuente verificable.
- Los errores HTTP de la API, versiones y contratos se especifican en `../04-tecnica/API.md` y `../04-tecnica/API-CONTRACTS.md`.


## Pirámide de pruebas adaptada al stack
1. **Domain.Tests:** clasificaciones fútbol/básquetbol/esports, estados y transiciones, entradas inválidas.
2. **Application.Tests:** autorización por caso de uso, fuentes, auditoría y validación mediante dobles de repositorio.
3. **Api.IntegrationTests:** ASP.NET Core test host + MySQL de prueba real/efímera, DTO, HTTP 200/400/401/403/404/409 y transacciones.
4. **Web.Tests/manual:** componente Blazor con respuesta API simulada; navegación y formularios.
5. **Cliente independiente:** curl/Postman reproduce consulta y comprueba igualdad con Blazor; evidencia de preparación móvil.

### Casos obligatorios adicionales
| ID | Prueba | Esperado |
|---|---|---|
| TC-API-01 | Blazor lista partidos con API online | Renderiza JSON sin consulta MySQL directa |
| TC-API-02 | API detenida | Mensaje recuperable; no fallback a DB |
| TC-API-03 | Editor sin permiso llama PUT directo | 403 |
| TC-API-04 | Móvil simulado llama GET | 200 con mismo DTO |
| TC-API-05 | Corrección versión antigua | 409 sin pérdida de datos |
| TC-API-06 | Fallo al guardar auditoría | Se revierte la transacción de resultado |
| TC-API-07 | API entrega error validación | ProblemDetails consistente |

La [evidencia HTTP fechada de W4](API-EVIDENCE.md#w4--cliente-http-independiente--2026-12-07) reúne los siete casos. La reversión de TC-API-06 se reproduce con un trigger temporal en SQLite descartable. La comprobación de Blazor y MySQL de v0.1.0 se registra a continuación.

### Corrección integral de v0.1.0

| Entorno | Prueba | Resultado |
|---|---|---|
| SQLite en los proyectos de tests | `dotnet test Reporteros.sln` | 28 pruebas aprobadas. Incluyen registro sin privilegios, token vencido o inválido, revocación tras desactivar y reactivar, límite `429`, integridad de catálogos, validación y reversión de marcadores, revisión y archivo editorial. |
| Esquema MySQL aislado | `dotnet ef migrations has-pending-model-changes --project src/Reporteros.Api` y `dotnet ef database update --project src/Reporteros.Api` | Modelo alineado. Antes y después de `EstadoEditorialYCuentas` se contaron 6 usuarios, 15 artículos, 54 partidos y 43 equipos. |
| HTTP con MySQL aislado | Alta y edición de catálogos, inscripción, reprogramación, cancelación, promoción de provisional a final y rectificación | `201/200/204`. Duplicados y bajas con relaciones devolvieron `409`. El provisional no sumó puntos y la tabla reflejó el resultado final y la rectificación. |
| HTTP con MySQL aislado | Borrador → rechazo → edición → aprobación → publicación | `404` en lectura pública antes de publicar, `403` cuando intentó aprobar el editor y `200` en lectura tras publicar. |
| Chrome con Blazor y MySQL aislado | Acceso anónimo y por rol, creación y revisión de crónica | Anónimo redirigido a login, visitante y editor fuera de la gestión de usuarios. El editor creó y envió la crónica, el revisor aprobó y publicó y la ruta pública respondió. |
| Chrome con Blazor apuntando a un puerto sin API | Abrir `/partidos` | Aviso recuperable con botón `Reintentar`. El cliente no mostró marcadores de reemplazo. |
| API final reiniciada con MySQL aislado | Consultar el encuentro 55 y programar un partido para el último día de la temporada | Se recuperó la corrección `1–2`, versión 5. La agenda del 30/11 incluyó el partido de las 23:30 en Uruguay, guardado como `01/12 02:30 UTC`. |
