# GestionUsuariosApi (.NET 8 Web API)

API REST desarrollada con Arquitectura Limpia, principios SOLID, POO y EF Core (SQLite / InMemory).

## Ejecución

1. Restaura dependencias y ejecuta el proyecto:
   ```bash
   dotnet restore
   dotnet run
   ```
2. Accede a Swagger en `http://localhost:5000/swagger` (o el puerto indicado en consola).
3. Para usar base de datos en memoria en lugar de SQLite, cambia `"UseInMemoryDatabase": true` en `appsettings.json`.
