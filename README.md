# Recetas API

API REST para gestionar recetas de cocina, sus ingredientes, pasos de preparación y valoraciones. 

## Funcionalidades

- Crear, consultar, modificar y eliminar recetas.
- Buscar recetas por nombre y dificultad, y ordenarlas por nombre o tiempo de preparación.
- Consultar los ingredientes, pasos y valoraciones asociados a una receta.
- Gestionar ingredientes, pasos, valoraciones y relaciones entre recetas e ingredientes.
- Consultar estadísticas generales y las estadísticas de una receta.
- Explorar y probar los endpoints mediante Swagger UI.

### Endpoints principales

Los controladores están disponibles bajo estas rutas:

| Recurso | Ruta | Operaciones |
| --- | --- | --- |
| Recetas | `/Receta` | `GET` (con filtros), `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| Ingredientes | `/Ingrediente` | `GET`, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| Pasos | `/Paso` | `GET`, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| Valoraciones | `/Valoracion` | `GET`, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| Ingredientes de recetas | `/RecetaIngrediente` | `GET`, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |

Para filtrar y ordenar recetas:

```text
GET /Receta?nombre=tortilla&dificultad=1&ordenarPor=tiempoPreparacion&direccion=asc
```

`dificultad` admite los valores `0`, `1` y `2`; `ordenarPor`, `nombre` o `tiempoPreparacion`; y `direccion`, `asc` o `desc`.

Consultas relacionadas y estadísticas:

```text
GET /Receta/{id}/pasos
GET /Receta/{id}/ingredientes
GET /Receta/{id}/valoraciones
GET /Receta/estadisticas
GET /Receta/{id}/estadisticas
```

Los errores de validación de entrada devuelven `400 Bad Request`. Las excepciones inesperadas se gestionan centralmente y devuelven una respuesta `500 Internal Server Error` en formato Problem Details.

## Requisitos

- Docker y Docker Compose para la ejecución recomendada.
- Para ejecutar la API directamente: .NET SDK 10 y una instancia de SQL Server accesible.

## Ejecución con Docker Compose

La API se ejecuta desde la imagen `hugomt/recetas-api:1.1` publicada en Docker Hub. Docker Compose conecta la API y SQL Server a la red `red_recetas`; por eso, la cadena de conexión usa `db,1433` como servidor de base de datos. No cambies ese nombre por `localhost` dentro del contenedor de la API.

### Publicar una nueva versión de la API

Desde la carpeta del proyecto, inicia sesión en Docker Hub, construye la imagen y publícala:

```powershell
docker login
docker build -t hugomt/recetas-api:1.1 .
docker push hugomt/recetas-api:1.1
```

Si publicas una versión nueva, usa una etiqueta nueva (por ejemplo, `1.2`) tanto al construir y subir la imagen como en el campo `image` del servicio `api` en `docker-compose.yml`. Publica la imagen antes de intentar descargarla en la máquina de ejecución.

### Descargar y ejecutar la aplicación

En la máquina donde se ejecutará la aplicación, necesitas `docker-compose.yml`, `.env.example` y el archivo `DB/createDB.sql` para inicializar la base de datos. Desde la carpeta del proyecto, crea la configuración local:

```powershell
Copy-Item .env.example .env
```

Edita `.env` y configura una contraseña segura para SQL Server. La misma contraseña debe aparecer en `MSSQL_SA_PASSWORD` y en `ConnectionStrings__DefaultConnection`. No compartas ni subas el archivo `.env`. La plantilla también establece `ASPNETCORE_ENVIRONMENT=Development`, que habilita Swagger.

Si la imagen de Docker Hub es privada, inicia sesión con `docker login`. Descarga la imagen de la API y arranca los servicios:

```powershell
docker compose pull api
docker compose up -d
docker compose ps
docker compose logs -f db api
```

La API y SQL Server se publican en los puertos definidos por `API_PORT` y `DB_PORT` en `.env` (la plantilla usa `9003` y `3009`, respectivamente; `3009` es `9003` en orden inverso). `depends_on` inicia SQL Server antes que la API, pero no espera a que la base de datos esté lista; revisa los logs y espera a que SQL Server indique que está listo.

Antes de usar la API por primera vez, conecta un cliente SQL Server, como SQL Server Management Studio, a `localhost,<DB_PORT>` con el usuario `sa` y ejecuta `DB/createDB.sql`. El script crea `RecetasDB`, las tablas y los datos de ejemplo. Este paso se realiza una sola vez por volumen de datos.

Abre Swagger en `http://localhost:<API_PORT>/swagger` (con los puertos de la plantilla: `http://localhost:9003/swagger`).

Para detener los contenedores:

```powershell
docker compose down
```

Los datos de SQL Server se conservan en el volumen `db_data`.

## Ejecución local con .NET

1. Asegúrate de tener SQL Server en ejecución y de haber creado la base de datos ejecutando `DB/createDB.sql`.
2. Configura la variable de entorno `ConnectionStrings__DefaultConnection` con la cadena de conexion a esa base de datos.

El perfil `http` sirve la API en `http://localhost:5067`; en entorno de desarrollo, Swagger está disponible en `http://localhost:5067/swagger`. Si usas la colección de Postman en vez de Docker Compose, cambia su variable `baseUrl` a `http://localhost:5067`.
