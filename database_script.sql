
-- BASE DE DATOS: HierarchyDB
USE HierarchyDB;
GO


-- TABLA: Empleados
IF OBJECT_ID('dbo.Empleados', 'U') IS NOT NULL
    DROP TABLE dbo.Empleados;
GO

CREATE TABLE dbo.Empleados (
    Id         INT           IDENTITY(1,1) PRIMARY KEY,
    Puesto     NVARCHAR(100) NOT NULL,
    Nombre     NVARCHAR(100) NOT NULL,
    IdJefe     INT           NULL,
    CONSTRAINT FK_Empleados_Jefe FOREIGN KEY (IdJefe) REFERENCES dbo.Empleados(Id)
);
GO


-- DATOS DE EJEMPLO

INSERT INTO dbo.Empleados (Puesto, Nombre, IdJefe) VALUES
    ('Gerente',      'Pedro',  NULL),
    ('Sub Gerente',  'Pablo',  1),
    ('Supervisor',   'Juan',   2),
    ('Sub Gerente',  'José',   1),
    ('Supervisor',   'Carlos', 4),
    ('Supervisor',   'Diego',  4);
GO


-- SP: Obtener árbol jerárquico completo 

IF OBJECT_ID('dbo.sp_GetHierarchy', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetHierarchy;
GO

CREATE PROCEDURE dbo.sp_GetHierarchy
AS
BEGIN
    SET NOCOUNT ON;

    WITH Jerarquia AS (
        -- Nodos raíz (sin jefe)
        SELECT
            Id,
            Puesto,
            Nombre,
            IdJefe,
            0 AS Nivel,
            CAST(Id AS NVARCHAR(MAX)) AS Ruta
        FROM dbo.Empleados
        WHERE IdJefe IS NULL

        UNION ALL

        -- Nodos hijos (recursivo)
        SELECT
            e.Id,
            e.Puesto,
            e.Nombre,
            e.IdJefe,
            j.Nivel + 1,
            j.Ruta + '.' + CAST(e.Id AS NVARCHAR(MAX))
        FROM dbo.Empleados e
        INNER JOIN Jerarquia j ON e.IdJefe = j.Id
    )
    SELECT Id, Puesto, Nombre, IdJefe, Nivel, Ruta
    FROM Jerarquia
    ORDER BY Ruta;
END
GO


-- SP: Obtener un empleado por ID

IF OBJECT_ID('dbo.sp_GetEmpleadoById', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetEmpleadoById;
GO

CREATE PROCEDURE dbo.sp_GetEmpleadoById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Puesto, Nombre, IdJefe
    FROM dbo.Empleados
    WHERE Id = @Id;
END
GO


-- SP: Insertar empleado
IF OBJECT_ID('dbo.sp_InsertEmpleado', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_InsertEmpleado;
GO

CREATE PROCEDURE dbo.sp_InsertEmpleado
    @Puesto  NVARCHAR(100),
    @Nombre  NVARCHAR(100),
    @IdJefe  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Empleados (Puesto, Nombre, IdJefe)
    VALUES (@Puesto, @Nombre, @IdJefe);

    SELECT SCOPE_IDENTITY() AS NuevoId;
END
GO

-- SP: Actualizar empleado

IF OBJECT_ID('dbo.sp_UpdateEmpleado', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_UpdateEmpleado;
GO

CREATE PROCEDURE dbo.sp_UpdateEmpleado
    @Id      INT,
    @Puesto  NVARCHAR(100),
    @Nombre  NVARCHAR(100),
    @IdJefe  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Empleados
    SET Puesto = @Puesto,
        Nombre = @Nombre,
        IdJefe = @IdJefe
    WHERE Id = @Id;
END
GO


-- SP: Eliminar empleado
IF OBJECT_ID('dbo.sp_DeleteEmpleado', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_DeleteEmpleado;
GO

CREATE PROCEDURE dbo.sp_DeleteEmpleado
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IdJefeDel INT;
    SELECT @IdJefeDel = IdJefe FROM dbo.Empleados WHERE Id = @Id;


    UPDATE dbo.Empleados
    SET IdJefe = @IdJefeDel
    WHERE IdJefe = @Id;

    DELETE FROM dbo.Empleados WHERE Id = @Id;
END
GO


-- SP: Listar todos los empleados 

IF OBJECT_ID('dbo.sp_GetAllEmpleados', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetAllEmpleados;
GO

CREATE PROCEDURE dbo.sp_GetAllEmpleados
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Puesto, Nombre, IdJefe
    FROM dbo.Empleados
    ORDER BY Id;
END
GO
