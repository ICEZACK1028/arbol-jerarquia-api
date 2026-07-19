# Jerarquía de Empleados — Backend (API REST)

API REST desarrollada con **ASP.NET Core Web API (.NET 8)** para la gestión de empleados y su estructura jerárquica. La API expone operaciones CRUD y devuelve el árbol completo de jerarquía.

## Tecnologías

* .NET 8
* ASP.NET Core Web API
* Dapper
* SQL Server
* Swagger / OpenAPI

## Requisitos previos

* .NET 8 SDK
* SQL Server 2019 o superior
* Visual Studio 2022 o Visual Studio Code

## Configuración de la base de datos

Ejecuta el script ubicado en la carpeta `database/`:

1. `01_CrearTablaAndSPs.sql`

Este script:

* Crea la base de datos `JerarquiaEmpleados`.
* Crea la tabla `Empleados`.
* Crea los siguientes procedimientos almacenados:

  * `sp_ObtenerArbolEmpleados`
  * `sp_InsertarEmpleado`
  * `sp_ActualizarEmpleado`
  * `sp_EliminarEmpleado`

## Configuración del proyecto

En el archivo `appsettings.json`, configura la cadena de conexión según tu entorno:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=JerarquiaEmpleados;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

> **Nota:** La cadena anterior utiliza autenticación de Windows. Si utilizas autenticación de SQL Server, reemplázala por una cadena que incluya `User Id` y `Password`.

## Ejecución

```bash
dotnet restore
dotnet run
```

La API estará disponible en:

```text
https://localhost:7272
```

La documentación interactiva de Swagger estará disponible al iniciar la aplicación en el navegador.

## Endpoints

| Método     | Endpoint                  | Descripción                                             |
| ---------- | ------------------------- | ------------------------------------------------------- |
| **GET**    | `/api/empleados/arbol`    | Obtiene el árbol completo de la jerarquía de empleados. |
| **POST**   | `/api/empleados`          | Crea un nuevo empleado.                                 |
| **PUT**    | `/api/empleados/{codigo}` | Actualiza la información de un empleado existente.      |
| **DELETE** | `/api/empleados/{codigo}` | Elimina un empleado, siempre que no tenga subordinados. |

## Reglas de negocio

* Un empleado no puede asignarse a sí mismo como jefe.
* No se permiten referencias circulares dentro de la jerarquía de empleados.
* No es posible eliminar un empleado que tenga subordinados asignados.
* Las validaciones de integridad de la jerarquía se realizan mediante procedimientos almacenados y una CTE recursiva.

## Documentación de la API

Una vez iniciada la aplicación, puedes consultar y probar los endpoints desde la interfaz de **Swagger/OpenAPI**.
