-- Script para insertar datos de prueba en la base de datos existente
-- Ejecutar este script si ya tienes la base de datos creada y solo necesitas datos

USE ReservaCanchasDB;
GO

-- Limpiar datos existentes (opcional)
-- DELETE FROM Reservas;
-- DELETE FROM Canchas;
-- GO

-- Insertar Canchas de ejemplo
INSERT INTO Canchas (Nombre, Tipo, Ubicacion) VALUES
('Cancha de Fútbol Principal', 'Fútbol 11', 'Zona Norte - Campo A'),
('Cancha de Fútbol Secundaria', 'Fútbol 7', 'Zona Norte - Campo B'),
('Cancha de Básquetbol', 'Básquetbol', 'Zona Sur - Pabellón 1'),
('Cancha de Vóley', 'Vóley', 'Zona Sur - Pabellón 2'),
('Cancha de Tenis 1', 'Tenis', 'Zona Este - Court 1'),
('Cancha de Tenis 2', 'Tenis', 'Zona Este - Court 2');
GO

-- Insertar Reservas de ejemplo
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

-- Verificar datos insertados
PRINT 'Datos insertados correctamente';
PRINT '';
PRINT 'Total de Canchas: ' + CAST((SELECT COUNT(*) FROM Canchas) AS VARCHAR);
PRINT 'Total de Reservas: ' + CAST((SELECT COUNT(*) FROM Reservas) AS VARCHAR);
PRINT '';

-- Mostrar datos
SELECT 'CANCHAS' AS Tabla;
SELECT * FROM Canchas;

SELECT 'RESERVAS' AS Tabla;
SELECT 
    R.Id,
    R.Fecha,
    R.HoraInicio,
    R.HoraFin,
    R.ClienteNombre,
    C.Nombre AS CanchaNombre,
    C.Tipo AS CanchaTipo
FROM Reservas R
INNER JOIN Canchas C ON R.CanchaId = C.Id
ORDER BY R.Fecha, R.HoraInicio;
GO
