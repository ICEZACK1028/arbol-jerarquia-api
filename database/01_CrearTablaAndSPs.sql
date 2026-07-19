CREATE DATABASE JerarquiaEmpleados;
GO

USE JerarquiaEmpleados;
GO

CREATE TABLE Empleados (
    Codigo      INT IDENTITY(1,1) PRIMARY KEY,
    Puesto      NVARCHAR(100) NOT NULL,
    Nombre      NVARCHAR(100) NOT NULL,
    CodigoJefe  INT NULL,
    CONSTRAINT FK_Empleados_Jefe FOREIGN KEY (CodigoJefe) REFERENCES Empleados(Codigo)
);
GO

-- data inicial para test
SET IDENTITY_INSERT Empleados ON;

INSERT INTO Empleados (Codigo, Puesto, Nombre, CodigoJefe) VALUES
(1, 'Gerente', 'Pedro', NULL),
(2, 'Sub Gerente', 'Pablo', 1),
(3, 'Supervisor', 'Juan', 2),
(4, 'Sub Gerente', 'José', 1),
(5, 'Supervisor', 'Carlos', 4),
(6, 'Supervisor', 'Diego', 4);

SET IDENTITY_INSERT Empleados OFF;
GO

-- Insertar un nuevo empleado
CREATE OR ALTER PROCEDURE sp_InsertarEmpleado
	@Puesto NVARCHAR(100),
	@Nombre NVARCHAR(100),
	@CodigoJefe INT = NULL

AS 
BEGIN
	SET NOCOUNT ON;

	INSERT INTO Empleados (Puesto, Nombre, CodigoJefe)
	VALUES (@Puesto, @Nombre, @CodigoJefe)

	SELECT SCOPE_IDENTITY() AS NuevoCodigo;
END
GO

-- Actualizar empleado
CREATE OR ALTER PROCEDURE sp_ActualizarEmpleado
    @Codigo INT,
    @Puesto NVARCHAR(100),
    @Nombre NVARCHAR(100),
    @CodigoJefe INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Codigo = @CodigoJefe
    BEGIN
        RAISERROR('Un empleado no puede ser su propio jefe', 16, 1);
        RETURN;
    END

    UPDATE Empleados
    SET Puesto = @Puesto,
        Nombre = @Nombre,
        CodigoJefe = @CodigoJefe
    WHERE Codigo = @Codigo;
END
GO

-- Eliminar Empelado
CREATE OR ALTER PROCEDURE sp_EliminarEmpleado
    @Codigo INT
AS
BEGIN
    SET NOCOUNT ON;

    -- evitar eliminación en cascada
    IF EXISTS (SELECT 1 FROM Empleados WHERE CodigoJefe = @Codigo)
    BEGIN
        RAISERROR('No se puede eliminar: el empleado tiene a personal asignado.', 16, 1);
        RETURN;
    END

    DELETE FROM Empleados WHERE Codigo = @Codigo;
END
GO

-- lectura de Arbol
CREATE OR ALTER PROCEDURE sp_ObtenerArbolEmpleados
AS
BEGIN
    SET NOCOUNT ON;

    WITH ArbolCTE AS (
        SELECT
            Codigo, Puesto, Nombre, CodigoJefe,
            0 AS Nivel,
            CAST(Codigo AS VARCHAR(MAX)) AS Ruta
        FROM Empleados
        WHERE CodigoJefe IS NULL

        UNION ALL

        SELECT
            e.Codigo, e.Puesto, e.Nombre, e.CodigoJefe,
            a.Nivel + 1,
            a.Ruta + '.' + CAST(e.Codigo AS VARCHAR(MAX))
        FROM Empleados e
        INNER JOIN ArbolCTE a ON e.CodigoJefe = a.Codigo
    )
    SELECT Codigo, Puesto, Nombre, CodigoJefe, Nivel, Ruta
    FROM ArbolCTE
    ORDER BY Ruta;
END
GO