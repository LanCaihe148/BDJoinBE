# BDJoinBE

Backend (API REST) del proyecto **BDJoin**, desarrollado en .NET con una arquitectura por capas.

> 📘 Documentación interactiva (Swagger): https://bd-join-be.vercel.app/swagger/index.html

<!-- TODO: añade aquí una descripción de 1-2 líneas de qué hace BDJoin (por ejemplo, qué problema resuelve y para quién). -->

## Tabla de contenidos

- [Características](#características)
- [Arquitectura](#arquitectura)
- [Requisitos](#requisitos)
- [Instalación y ejecución local](#instalación-y-ejecución-local)
- [Configuración](#configuración)
- [Docker](#docker)
- [Despliegue](#despliegue)
- [Documentación de la API](#documentación-de-la-api)
- [Contribuir](#contribuir)
- [Licencia](#licencia)

## Características

- API REST documentada con Swagger/OpenAPI.
- Autenticación y gestión de usuarios en un módulo de identidad independiente.
- Arquitectura por capas que separa dominio, lógica de aplicación e infraestructura.
- Contenedorización con Docker.
- Despliegue en Vercel.

<!-- TODO: lista las funcionalidades concretas (endpoints principales, roles, etc.). -->

## Arquitectura

La solución (`BDJoinSN.sln`) está dividida en proyectos con responsabilidades claras:

| Proyecto | Responsabilidad |
| --- | --- |
| `BDJoinSN.API` | Punto de entrada: controladores, configuración de la app, Swagger y middleware. |
| `BDJoinSN.Application` | Casos de uso y lógica de aplicación. |
| `BDJoinSN.Domain` | Entidades y reglas de negocio, sin dependencias externas. |
| `BDJoinSN.Identity` | Autenticación, autorización y gestión de usuarios. |
| `BDJoinSN.Infrastructure` | Acceso a datos y servicios externos. |

```
BDJoinBE/
├── BDJoinSN.API/
├── BDJoinSN.Application/
├── BDJoinSN.Domain/
├── BDJoinSN.Identity/
├── BDJoinSN.Infrastructure/
├── BDJoinSN.sln
├── Dockerfile
├── Dockerfile.vercel
└── vercel.json
```

## Requisitos

- [.NET SDK](https://dotnet.microsoft.com/download) (versión indicada en los `.csproj`)
- Una base de datos compatible con la configuración del proyecto <!-- TODO: indica cuál (SQL Server, PostgreSQL, etc.) -->
- [Docker](https://www.docker.com/) (opcional)

## Instalación y ejecución local

1. Clona el repositorio y cambia a la rama de desarrollo:

   ```bash
   git clone https://github.com/LanCaihe148/BDJoinBE.git
   cd BDJoinBE
   git checkout dev
   ```

2. Restaura las dependencias:

   ```bash
   dotnet restore
   ```

3. Configura las variables necesarias (ver [Configuración](#configuración)).

4. Ejecuta la API:

   ```bash
   dotnet run --project BDJoinSN.API
   ```

5. Abre Swagger en `https://localhost:<puerto>/swagger` (el puerto aparece en la consola).

## Configuración

Define la configuración en `appsettings.Development.json`, en *user secrets* o como variables de entorno. No subas credenciales al repositorio.

<!-- TODO: ajusta esta tabla a las claves reales del proyecto. -->

| Variable | Descripción |
| --- | --- |
| `ConnectionStrings__DefaultConnection` | Cadena de conexión a la base de datos. |
| `Jwt__Key` | Clave secreta para firmar los tokens. |
| `Jwt__Issuer` | Emisor del token. |
| `Jwt__Audience` | Audiencia del token. |

## Docker

Construir y ejecutar la imagen:

```bash
docker build -t bdjoin-be .
docker run -p 8080:8080 --env-file .env bdjoin-be
```

El archivo `Dockerfile.vercel` contiene la variante usada para el despliegue en Vercel.

## Despliegue

El proyecto está desplegado en Vercel (configuración en `vercel.json` y `Dockerfile.vercel`).

- Producción: https://bd-join-be.vercel.app

Recuerda configurar las variables de entorno en el panel de Vercel antes de desplegar.

## Documentación de la API

La especificación interactiva está disponible en:

https://bd-join-be.vercel.app/swagger/index.html

Desde ahí puedes explorar los endpoints, ver los modelos y probar las peticiones.

## Contribuir

1. Haz un fork del repositorio.
2. Crea una rama para tu cambio: `git checkout -b feature/mi-cambio`.
3. Haz commit de tus cambios: `git commit -m "Describe tu cambio"`.
4. Sube la rama: `git push origin feature/mi-cambio`.
5. Abre un Pull Request hacia `dev`.

## Licencia

<!-- TODO: indica la licencia (por ejemplo MIT) y añade un archivo LICENSE. -->