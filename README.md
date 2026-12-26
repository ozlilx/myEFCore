# Songs Demo

CRUD API для списка песен: ASP.NET Core, EF Core, PostgreSQL.

## Запуск

1. Создайте файл `src/SongsDemo.API/appsettings.Development.json` со своим паролем от PostgreSQL (в git он не попадает):

   ```json
   {
     "ConnectionStrings": {
       "Default": "host=127.0.0.1;port=5432;database=songs_demo_db;user id=postgres;password=YOUR_PASSWORD;"
     }
   }
   ```

2. Запустите проект: `dotnet run --project src/SongsDemo.API`
3. Откройте Swagger: http://localhost:5110/swagger

База, таблица `songs` и начальные песни создаются при первом запуске.