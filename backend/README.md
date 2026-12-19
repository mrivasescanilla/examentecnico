# HelpDesk API

API REST para administrar tickets de soporte .NET 8, EF Core y SQLite.

## Requisitos

- SDK de .NET 8

## Ejecutar

```
cd backend
dotnet run --project src/HelpDesk.Api
```

Abre Swagger en <http://localhost:5080/swagger>. En el primer arranque (entorno Development) se crea `src/HelpDesk.Api/helpdesk.db` con las migraciones y datos de ejemplo. 

Fuera de Development la base queda sin usuarios de prueba.


## Logs

Los mensajes salen por consola y se guardan en `src/HelpDesk.Api/logs/`, 


## Estructura

```
src/HelpDesk.Domain          Entidades, enums y reglas.
src/HelpDesk.Application     Casos de uso, DTOs, validación e interfaces de repositorio.
src/HelpDesk.Infrastructure  EF Core, migraciones y repositorios.
src/HelpDesk.Api             Controllers, middleware y configuración.
tests/HelpDesk.Tests         Tests unitarios y de integración.
```

