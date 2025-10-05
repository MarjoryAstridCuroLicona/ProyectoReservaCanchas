-- Script para recrear la base de datos con CASCADE en la clave foránea

-- Eliminar base de datos existente
USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'ReservaCanchasDB')
BEGIN
    ALTER DATABASE ReservaCanchasDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ReservaCanchasDB;
END
GO

-- Crear base de datos
CREATE DATABASE ReservaCanchasDB;
GO

USE ReservaCanchasDB;
GO

-- Tabla Canchas
CREATE TABLE Canchas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Tipo NVARCHAR(50) NOT NULL,
    Ubicacion NVARCHAR(200) NOT NULL
);
GO

-- Tabla Reservas CON CASCADE
CREATE TABLE Reservas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Fecha DATE NOT NULL,
    HoraInicio TIME NOT NULL,
    HoraFin TIME NOT NULL,
    ClienteNombre NVARCHAR(100) NOT NULL,
    CanchaId INT NOT NULL,
    CONSTRAINT FK_Reservas_Canchas FOREIGN KEY (CanchaId) 
        REFERENCES Canchas(Id) 
        ON DELETE CASCADE  -- ← ESTO ES LO IMPORTANTE
);
GO

-- Insertar datos de prueba
INSERT INTO Canchas (Nombre, Tipo, Ubicacion) VALUES
('Cancha de Fútbol Principal', 'Fútbol 11', 'Zona Norte - Campo A'),
('Cancha de Fútbol Secundaria', 'Fútbol 7', 'Zona Norte - Campo B'),
('Cancha de Básquetbol', 'Básquetbol', 'Zona Sur - Pabellón 1'),
('Cancha de Vóley', 'Vóley', 'Zona Sur - Pabellón 2'),
('Cancha de Tenis 1', 'Tenis', 'Zona Este - Court 1'),
('Cancha de Tenis 2', 'Tenis', 'Zona Este - Court 2');
GO

INSERT INTO Reservas (Fecha, HoraInicio, HoraFin, ClienteNombre, CanchaId) VALUES
('2024-12-20', '08:00:00', '09:30:00', 'Juan Pérez García', 1),
('2024-12-20', '10:00:00', '11:30:00', 'María López Rodríguez', 1),
('2024-12-20', '14:00:00', '15:30:00', 'Carlos Sánchez Díaz', 2),
('2024-12-21', '09:00:00', '10:00:00', 'Ana Martínez Torres', 3),
('2024-12-21', '11:00:00', '12:00:00', 'Luis González Ruiz', 3),
('2024-12-21', '16:00:00', '17:30:00', 'Pedro Ramírez Castro', 4),
('2024-12-22', '08:30:00', '09:30:00', 'Laura Fernández Vega', 5),
('2024-12-22', '10:00:00', '11:00:00', 'Roberto Jiménez Mora', 5),
('2024-12-22', '15:00:00', '16:00:00', 'Carmen Herrera Silva', 6),
('2024-12-23', '09:00:00', '10:30:00', 'Miguel Ángel Torres', 1);
GO

-- Verificar
SELECT 'CANCHAS' AS Tabla, COUNT(*) AS Total FROM Canchas;
SELECT 'RESERVAS' AS Tabla, COUNT(*) AS Total FROM Reservas;
GO

PRINT 'Base de datos recreada exitosamente con CASCADE en la clave foránea';
GO
