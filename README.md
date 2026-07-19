# \# Jerarquía de Empleados — Backend (API REST)

# 

# \## Tecnologías

# 

# \- .NET 8 / ASP.NET Core Web API

# \- Dapper

# \- SQL Server

# \- Swagger



# \## Requisitos previos

# 

# \- .NET 8 SDK

# \- SQL Server (2019 o superior)

# \- Visual Studio 2022 (o VS Code)

# 

# \## Configuración de la base de datos

# 

# 1\. Ejecutar los scripts en `database/` en este orden:

# &#x20;  - `01\_CrearTablaAndSPs.sql` — crea la base de datos, la tabla `Empleados` y los stored procedures: `sp\_ObtenerArbolEmpleados`, `sp\_InsertarEmpleado`, `sp\_ActualizarEmpleado`, `sp\_EliminarEmpleado`.

# 

# \## Configuración del proyecto

# 

# En `appsettings.json`, ajustar la cadena de conexión según tu entorno:

# 

# \\`\\`\\`json

# "ConnectionStrings": {

# &#x20; "DefaultConnection": "Server=localhost;Database=JerarquiaEmpleados;Trusted\_Connection=True;TrustServerCertificate=True;"

# }

# \\`\\`\\`

# 

# > Nota: esta cadena usa autenticación de Windows. Si van a usar SQL Server con autenticación por usuario/contraseña, reemplazarla por `User Id=usuario;Password=contraseña;`.

# 

# \## Ejecución

# 

# \\`\\`\\`bash

# dotnet restore

# dotnet run

# \\`\\`\\`

# 

# La API queda disponible en `https://localhost:7272`

# 

# \## Endpoints

# 

# | Método | Ruta                     | Descripción                          |

# |--------|--------------------------|---------------------------------------|

# | GET    | /api/empleados/arbol     | Obtiene la estructura jerárquica completa |

# | POST   | /api/empleados           | Crea un nuevo empleado               |

# | PUT    | /api/empleados/{codigo}  | Actualiza un empleado existente      |

# | DELETE | /api/empleados/{codigo}  | Elimina un empleado (si no tiene subordinados) |

# 

# \## Reglas de negocio validadas

# 

# \- Un empleado no puede ser su propio jefe.

# \- No se permiten referencias circulares en la jerarquía (validado con CTE recursiva desde el sp).

# \- No se puede eliminar un empleado que tenga subordinados asignados.

