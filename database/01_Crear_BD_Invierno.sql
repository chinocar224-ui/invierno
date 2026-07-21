/* =========================================================
   BASE DE DATOS: Invierno
   Sistema para canal de televisión
   Usuario SQL: usrinveano / 12345678
   ========================================================= */

USE master;
GO

IF DB_ID('Invierno') IS NULL
BEGIN
    CREATE DATABASE Invierno;
END
GO

/* Crear login de SQL Server si no existe.
   Nota: si tu SQL Server no permite autenticación SQL,
   habilita modo mixto o usa autenticación de Windows. */
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = 'usrinveano')
BEGIN
    CREATE LOGIN usrinveano
    WITH PASSWORD = '12345678',
         CHECK_POLICY = OFF,
         CHECK_EXPIRATION = OFF;
END
GO

USE Invierno;
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'usrinveano')
BEGIN
    CREATE USER usrinveano FOR LOGIN usrinveano;
END
GO

ALTER ROLE db_owner ADD MEMBER usrinveano;
GO

/* =========================================================
   TABLA: Canal
   ========================================================= */
IF OBJECT_ID('dbo.Programa', 'U') IS NOT NULL DROP TABLE dbo.Programa;
IF OBJECT_ID('dbo.Canal', 'U') IS NOT NULL DROP TABLE dbo.Canal;
GO

CREATE TABLE dbo.Canal
(
    id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Canal PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL,
    frecuencia VARCHAR(20) NOT NULL,
    estado SMALLINT NOT NULL CONSTRAINT DF_Canal_estado DEFAULT(1),
    CONSTRAINT CK_Canal_estado CHECK (estado IN (0,1))
);
GO

/* Validación en base de datos: nombre no repetido en canales activos */
CREATE UNIQUE INDEX UX_Canal_nombre_activo
ON dbo.Canal(nombre)
WHERE estado = 1;
GO

/* =========================================================
   TABLA: Programa
   ========================================================= */
CREATE TABLE dbo.Programa
(
    id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Programa PRIMARY KEY,
    idCanal INT NOT NULL,
    titulo VARCHAR(100) NOT NULL,
    descripcion VARCHAR(500) NULL,
    duracion INT NOT NULL,
    productor VARCHAR(100) NOT NULL,
    fechaEstreno DATE NOT NULL,
    estado SMALLINT NOT NULL CONSTRAINT DF_Programa_estado DEFAULT(1),
    CONSTRAINT FK_Programa_Canal FOREIGN KEY(idCanal) REFERENCES dbo.Canal(id),
    CONSTRAINT CK_Programa_estado CHECK (estado IN (0,1)),
    CONSTRAINT CK_Programa_duracion CHECK (duracion > 0)
);
GO

/* =========================================================
   DATOS DE PRUEBA
   ========================================================= */
INSERT INTO dbo.Canal(nombre, frecuencia, estado) VALUES
('Canal Invierno Noticias', '12.1 HD', 1),
('Invierno Deportes', '14.2 HD', 1),
('Invierno Cultura', '18.3 HD', 1),
('Invierno Kids', '21.4 HD', 1),
('Invierno Música', '24.5 HD', 1);
GO

INSERT INTO dbo.Programa(idCanal, titulo, descripcion, duracion, productor, fechaEstreno, estado) VALUES
(1, 'Noticias al Día', 'Resumen informativo nacional e internacional.', 60, 'Laura Méndez', '2026-01-10', 1),
(1, 'Reporte Central', 'Programa periodístico de análisis.', 45, 'Carlos Rojas', '2026-02-15', 1),
(2, 'Fútbol Total', 'Resumen deportivo semanal.', 90, 'Mario Salinas', '2026-03-01', 1),
(3, 'Cultura Viva', 'Espacio cultural y educativo.', 40, 'Sofía Pérez', '2026-04-05', 1),
(4, 'Aventuras Kids', 'Programa infantil de entretenimiento.', 30, 'Ana Vargas', '2026-05-12', 1),
(5, 'Música en Vivo', 'Presentaciones musicales locales.', 60, 'Diego Flores', '2026-06-20', 1);
GO

/* =========================================================
   PROCEDIMIENTO OPCIONAL PARA VER CANALES ACTIVOS
   ========================================================= */
CREATE OR ALTER PROCEDURE dbo.paListarCanalesActivos
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, nombre, frecuencia, estado
    FROM dbo.Canal
    WHERE estado = 1
    ORDER BY nombre;
END
GO

PRINT 'Base de datos Invierno creada correctamente.';
PRINT 'Usuario SQL: usrinveano / 12345678';
GO
