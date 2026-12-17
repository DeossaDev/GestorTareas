# Guía para comentar Pull Requests

## Flujo de ramas

```text
feature/<nombre>  →  PR  →  develop  →  PR  →  master
```

Cada cambio se trabaja en una rama `feature/...` y se une a `develop` mediante un Pull Request.

## Cómo comentar

Empieza cada comentario con una etiqueta, para que quien lo recibe sepa cuánto pesa:

| Etiqueta | Significado | ¿Bloquea el PR? |
|---|---|---|
| `bloqueante:` | Hay un error o algo que rompe la arquitectura. Hay que corregirlo. | Sí |
| `sugerencia:` | Una mejora que conviene hacer, pero se puede discutir. | No |
| `pregunta:` | No entiendo esto, ¿me lo explicas? | No |
| `nit:` | Detalle menor (nombre, espacios, comentario). | No |
| `bien:` | Algo está muy bien hecho. Reconocerlo también cuenta. | No |

Ejemplos:

```text
bloqueante: el Client no puede referenciar Infrastructure, mueve esto a Application.
sugerencia: este SQL podría ir en un solo método en lugar de dos.
pregunta: ¿por qué FechaLimite es nullable aquí?
nit: el nombre del parámetro va en minúscula (`id`).
bien: me gustó cómo separaste el servicio de la página.
```

## Qué revisar

1. **Arquitectura:** las referencias entre proyectos respetan la regla (Domain no referencia nada, Client solo Domain, etc.).
2. **Dapper y SQL:** las consultas usan parámetros (`@Id`), nunca texto concatenado.
3. **Base de datos:** todo cambio va en un script dentro de `database/`.
4. **Nombres:** `PascalCase` para clases y propiedades públicas, `camelCase` para parámetros.
5. **Funciona:** se compila, pasan las pruebas y se probó en el navegador.

## Dónde comentar en GitHub

- **Comentario general:** en la pestaña *Conversation*, al final del PR.
- **Comentario en una línea:** en la pestaña *Files changed*, pasa el cursor sobre el número de línea y pulsa el botón `+` azul.
- **Varios comentarios juntos:** usa *Start a review* en lugar de *Add single comment*, y envía todo con *Finish your review* (`Comment`, `Approve` o `Request changes`).
- **Responder:** quien recibe el comentario lo contesta, hace el cambio y pulsa *Resolve conversation*.

## Antes de aprobar

- Todas las conversaciones `bloqueante:` están resueltas.
- La lista de verificación del PR está completa.
