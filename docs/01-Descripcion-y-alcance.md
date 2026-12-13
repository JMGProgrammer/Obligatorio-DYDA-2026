# 1. Descripción y alcance del sistema

## 1.1 Datos de la entrega

| Campo | Información |
| :---- | :---- |
| Proyecto | REPORTEROS — Centro de información deportiva uruguaya |
| Materias | Diseño y Desarrollo de Aplicaciones (DYDA) + Desarrollo de Dispositivos Móviles (DDM) |
| Lenguaje backend | C# (.NET 10) |
| Lenguaje frontend web | C# (Blazor Web App) |
| Lenguaje frontend móvil | TypeScript (React Native) |
| Base de datos | MySQL vía EF Core + Pomelo + MySqlConnector |
| Autenticación | JWT Bearer (roles: admin, editor, revisor, visitante) |
| Comunicación | HTTP/JSON (mismo contrato para Blazor y móvil) |
| Institución | Por completar |
| Docentes | Por completar |
| Integrantes | Juan Meny, Mateo Rilla, Facundo Villalba |
| Fecha de entrega | Por completar |

## 1.2 Introducción

REPORTEROS es un centro de información deportiva uruguaya que cubre fútbol, básquetbol y esports. Está compuesto por tres capas que comparten un único contrato estable:

1. **API ASP.NET Core Web API** (.NET 10) — frontera de confianza, autenticación JWT, reglas de negocio, persistencia MySQL vía EF Core.
2. **Web Blazor Web App** (Interactive Server) — consume exclusivamente la API por HTTP/JSON.
3. **Cliente móvil Expo + React Native** — consume exclusivamente la API por HTTP/JSON.

## 1.3 Objetivo general

Desarrollar una plataforma de información deportiva uruguaya con API como contrato estable entre materias, donde Blazor y el cliente móvil sean consumidores de ese contrato sin acceder directamente a la base de datos.

## 1.4 Objetivos específicos

- Exponer un API REST con prefijo `/api/v1`, DTOs estables, fechas ISO-8601 UTC y control de concurrencia optimista mediante campo `version`.
- Implementar autenticación JWT con roles `admin`, `editor`, `revisor` y `visitante`, derivando el autor/editor del claim `NameIdentifier` del token.
- Persistir datos en MySQL mediante EF Core con migraciones versionadas y seed de datos de prueba.
- Construir una web Blazor que nunca consulte MySQL directamente, solo a través del cliente HTTP tipado `ReporterosApiClient`.
- Construir un cliente móvil Expo + React Native que nunca consulte MySQL directamente, solo a través de la API.
- Cubrir catálogos (deportes, competiciones, temporadas, equipos), partidos (agenda, resultados, correcciones), clasificaciones, editorial (noticias con flujo de revisión) y auditoría.

## 1.5 Alcance funcional

### Gestión de catálogos
- Deportes: fútbol, básquetbol, esports.
- Competiciones y temporadas, con inscripción de equipos.
- Equipos con perfil, historial de partidos y palmarés.

### Partidos
- Agenda y resultados filtrados por fecha y deporte.
- Ficha de partido con estado, participantes, marcador, fuente y última actualización.
- Programación, reprogramación y cancelación de encuentros pendientes.
- Publicación y corrección de resultados con auditoría y control de versión.

### Clasificaciones
- Tabla de posiciones por temporada según reglamento de cada modalidad.
- Desempate determinista; títulos solo al líder con puntos positivos en temporadas finalizadas.

### Editorial
- Noticias con estados: borrador → revisión → aprobado → publicado (opcional rechazado con motivo, archivado).
- Mesa editorial para crear, editar, revisar, publicar y archivar artículos.

### Usuarios y seguridad
- Registro como visitante, login con JWT, consulta de perfil (`/api/v1/auth/me`).
- Administración de usuarios y roles por parte del administrador.
- Rate limiting: máximo 9 solicitudes de autenticación por IP por minuto.

## 1.6 Funcionalidades excluidas

- Notificaciones push (pendiente; declarada como futura).
- Cámara para reportes de usuario (pendiente).
- Búsqueda avanzada por equipo, competición y noticia desde el móvil (el móvil es solo lectura en esta versión).
- Favoritos y noticias guardadas desde el móvil (pendiente).
- Despliegue en tiendas de aplicaciones (solo ejecución local documentada).

## 1.7 Decisiones técnicas

### API-first y contrato estable
Blazor y el móvil nunca consultan MySQL directamente. Toda escritura, autorización, validación y regla de negocio reside detrás de la API. La API es el contrato estable entre materias (DYDA y DDM); Blazor no replica reglas del servidor.

### Autenticación
El autor de un artículo y el editor de un resultado se derivan del claim `NameIdentifier` del JWT; la API ignora cualquier ID enviado por el cliente.

### Sesión en Blazor
Sesión persistida en `sessionStorage` protegido (alcance por pestaña); se guarda token, rol, nombre, id y expiración, y se descarta al vencer.

### Credenciales
`appsettings.Development.json` fue retirado del repositorio; existe una plantilla sin secretos. `Jwt:Key` es obligatoria fuera de Development.
