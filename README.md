# HelpDesk

Sistema para administrar tickets.


## Requisitos

SDK de .NET  8 
Node.js 22.22.3 o superior 
DB Browser for SQLite

*No hace falta instalar un servidor de base de datos. La API usa un archivo SQLite que crea sola.

## Cómo ejecutar


**1. La API**

```
cd backend
dotnet run --project src/HelpDesk.Api
```

Queda en <http://localhost:5080>, con Swagger en <http://localhost:5080/swagger>. 
La primera vez crea `backend/src/HelpDesk.Api/helpdesk.db` y le carga datos de ejemplo. 

**2. La interfaz**

```
cd frontend
npm install
npm start
```

Ábrela en <http://localhost:4200>. La API debe estar corriendo.

### Tests

*Cada uno desde su respectiva carpeta en el terminal

API :  `dotnet test` 
Interfaz :  `npm test -- --watch=false` 

### Para ver la BD

Abrir `backend/src/HelpDesk.Api/helpdesk.db` con DB Browser for SQLite u otro editor.


## Endpoints principales

Base: `http://localhost:5080`

GET | `/api/tickets` | Lista tickets con filtros, búsqueda, orden y paginación |
GET | `/api/tickets/{id}` | Obtiene un ticket |
POST | `/api/tickets` | Crea un ticket |
PUT | `/api/tickets/{id}` | Edita título, descripción y prioridad |
PATCH | `/api/tickets/{id}/status` | Cambia el estado |
GET | `/api/tickets/{id}/comments` | Lista los comentarios de un ticket |
POST | `/api/tickets/{id}/comments` | Agrega un comentario |


### Ejemplos de requests

**Listar tickets abiertos con prioridad alta, buscando "vpn"**

```
GET /api/tickets?status=Open&priority=High&q=vpn&page=1&pageSize=20&sortBy=createdAt&sortDir=desc
```

La búsqueda revisa título y descripción, y no distingue mayúsculas ni acentos. Todos los parámetros son opcionales.

Respuesta `200`:

```json
{
  "items": [
    {
      "id": 7,
      "title": "No puedo acceder a la VPN",
      "description": "La conexión se corta a los pocos segundos de iniciar.",
      "priority": "High",
      "status": "Open",
      "createdAt": "2026-12-17T14:00:00Z",
      "updatedAt": "2026-12-17T14:00:00Z",
      "createdBy": "ana.perez@example.com"
    }
  ],
  "page": 1,
  "pageSize": 20,
  "totalItems": 1,
  "totalPages": 1
}
```

**Crear un ticket**

```
POST /api/tickets
Content-Type: application/json
X-User: ana.perez@example.com

{
  "title": "No puedo acceder a la VPN",
  "description": "La conexión se corta a los pocos segundos de iniciar.",
  "priority": "High"
}
```

Responde `201` con el ticket creado, en estado `Open`. Si se omite, `priority` vale `Medium`.

**Editar un ticket**

```
PUT /api/tickets/7
Content-Type: application/json
X-User: ana.perez@example.com

{
  "title": "No puedo acceder a la VPN",
  "description": "La conexión se corta a los pocos segundos de iniciar.",
  "priority": "Critical",
  "updatedAt": "2026-12-17T14:00:00Z"
}
```

`updatedAt` es el valor que devolvió la última lectura del ticket. Si alguien lo modificó desde entonces, la API responde `409` y hay que volver a leerlo.

**Cambiar el estado**

```
PATCH /api/tickets/7/status
Content-Type: application/json
X-User: luis.soto@example.com

{ "status": "InProgress" }
```

**Agregar un comentario**

```
POST /api/tickets/7/comments
Content-Type: application/json
X-User: luis.soto@example.com

{ "text": "Ya estamos revisando el problema." }
```

Responde `201` con el comentario creado.