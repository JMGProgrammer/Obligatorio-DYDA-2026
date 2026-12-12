# Diagramas de secuencia — REPORTEROS

> **REPORTEROS — Centro de información deportiva uruguaya**  
> Equipo: Juan Meny · Mateo Rilla · Facundo Villalba  
> Diálogos clave entre cliente (Blazor Web / Móvil Expo) y la API ASP.NET Core.

---

## 1. Autenticación (login)

El cliente nunca envía contraseñas en texto plano por URL; las envía en el cuerpo JSON de `POST /api/v1/auth/login`. La API valida credenciales contra MySQL y, si son correctas, emite un JWT Bearer firmado con `Jwt:Key` (HS256) que incluye `NameIdentifier`, rol y `ver` (versión de sesión).

```mermaid
sequenceDiagram
    autonumber
    actor U as Usuario
    participant C as Cliente (Blazor / Móvil)
    participant A as API ASP.NET Core
    participant DB as MySQL

    U->>C: Ingresa correo y contraseña
    C->>A: POST /api/v1/auth/login (JSON: correo, password)
    A->>DB: SELECT usuario WHERE correo = ? AND activo = 1
    DB-->>A: Usuario + rol + passwordHash + versión de sesión
    A->>A: Verificar hash de contraseña
    alt Credenciales válidas
        A->>A: Generar JWT HS256 (claims: id, rol, ver, exp 8h)
        A-->>C: 200 OK con token JWT
        C->>C: Almacenar token (SecureStore móvil / sessionStorage Blazor)
    else Credenciales inválidas
        A-->>C: 401 Unauthorized
        C->>U: Mostrar error "Credenciales inválidas"
    end
```

---

## 2. Editorial de noticia

Flujo: el editor crea un borrador, lo envía a revisión, un revisor lo aprueba o rechaza, y finalmente se publica. Cada transición registra un `RegistroAuditoria`.

```mermaid
sequenceDiagram
    autonumber
    actor E as Editor
    actor R as Revisor / Admin
    participant C as Cliente
    participant A as API ASP.NET Core
    participant DB as MySQL

    E->>C: Completar título, resumen, cuerpo, disciplinas
    C->>A: POST /api/v1/admin/articulos (borrador)
    A->>DB: INSERT Artículo (estado=borrador) + RegistroAuditoria
    DB-->>A: ID de artículo creado
    A-->>C: 201 Created con artículo en borrador

    E->>C: Enviar a revisión (versión actual)
    C->>A: POST /api/v1/admin/articulos/{id}/reversion?version=?
    A->>DB: Validar versión y estado (borrador/rechazado)
    A->>DB: UPDATE Artículo (estado=en_revision) + RegistroAuditoria
    A-->>C: 200 OK

    R->>C: Revisar nota (aprobar o rechazar con motivo)
    C->>A: PUT /api/v1/admin/articulos/{id}/reversion (aprobar/rechazar + motivo)
    A->>DB: Validar rol (admin/revisor) y que no sea el autor
    A->>DB: UPDATE Artículo (aprobado/rechazado) + RegistroAuditoria
    A-->>C: 200 OK

    alt Aprobado
        R->>C: Publicar nota
        C->>A: POST /api/v1/admin/articulos/{id}/publish?version=?
        A->>DB: UPDATE Artículo (estado=publicado, publicado_en=ahora) + RegistroAuditoria
        A-->>C: 200 OK
        C->>U: Nota visible en portada
    else Rechazado
        C->>U: Nota rechazada con motivo; vuelve a borrador
    end
```

---

## 3. Publicación de resultado de partido con auditoría

Solo editor/revisor/admin pueden publicar. La operación usa control de concurrencia optimista (`version`) y transacción atómica: partido + `RevisionResultado` + `RegistroAuditoria` se guardan o se revierten juntos.

```mermaid
sequenceDiagram
    autonumber
    actor E as Editor / Revisor
    participant C as Cliente
    participant A as API ASP.NET Core
    participant DB as MySQL

    E->>C: Ingresar marcador y estado del partido
    C->>A: PUT /api/v1/partidos/{id}/resultado (JSON: puntos, estado, version, motivo)
    A->>DB: SELECT partido WHERE id = ? (con versión actual)
    DB-->>A: Partido con versión vigente

    alt Versión enviada ≠ versión vigente
        A-->>C: 409 Conflict (mensaje de versión obsoleta)
        C->>U: "El registro fue modificado por otro usuario"
    else Versión coincide
        A->>DB: BEGIN TRANSACTION (Serializable)
        A->>DB: UPDATE Partido (puntos, estado, versión++, publicado_en)
        A->>DB: INSERT RevisionResultado (anterior, nuevo, motivo, editor)
        A->>DB: INSERT RegistroAuditoria (actor, acción, entidad, detalles)
        A->>DB: COMMIT
        A-->>C: 200 OK con partido actualizado
        C->>U: Resultado publicado y auditado
    end
```

---

## Convenciones de los diagramas

- **Actor**: persona que interactúa (Usuario, Editor, Revisor/Admin).
- **Participante C**: cliente (Blazor Web o móvil Expo/React Native).
- **Participante A**: API ASP.NET Core (frontera de confianza; toda la lógica de negocio y autorización reside aquí).
- **Participante DB**: MySQL (nunca consultada directamente por el cliente).
- Códigos HTTP clave: `200` OK, `201` Created, `401` Unauthorized, `403` Forbidden, `409` Conflict (versión obsoleta), `404` Not Found.
