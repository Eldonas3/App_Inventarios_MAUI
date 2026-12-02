USE InventariosDB;
GO

-- 1. USUARIOS (10 registros: Jefes y Técnicos)
INSERT INTO Usuarios (NombreUsuario, PassWordHash, Rol, Activo) VALUES
('cmendoza', 'e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855', 'Jefe', 1),
('lramirez', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'Jefe', 1),
('agomez',   '4813494d137e1631bba301d5acab6e7bb7aa74ce1185d456565ef51d737677b2', 'Tecnico', 1),
('jtorres',  '5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8', 'Tecnico', 1),
('mfernandez','ef797c8118f02dfb649607dd5d3f8c7623048c9c063d532cc95c5ed7a898a64f', 'Tecnico', 1),
('rsilva',   '6b86b273ff34fce19d6b804eff5a3f5747ada4eaa22f1d49c01e52ddb7875b4b', 'Tecnico', 1),
('dcastro',  'd4735e3a265e16eee03f59718b9b5d03019c07d8b6c51f90da3a666eec13ab35', 'Tecnico', 1),
('vortiz',   '4e07408562bedb8b60ce05c1decfe3ad16b72230967de01f640b7e4729b49fce', 'Jefe', 1),
('pherrera', '4b227777d4dd1fc61c6f884f48641d02b4d121d3fd328cb08b5531fcacdabf8a', 'Tecnico', 0), -- Inactivo
('snavarro', 'ef2d127de37b942baad06145e54b0c619a1f22327b2ebbcfbec78f5564afe39d', 'Tecnico', 1);

-- 2. EMPLEADOS (10 registros: unos con cuenta de sistema y otros personal operativo)
INSERT INTO Empleados (Nombre, Apellidos, Departamento, IdUsuario) VALUES
('Carlos',    'Mendoza Ruiz',     'Gerencia TI',       1),
('Laura',     'Ramírez Soto',     'Operaciones',       2),
('Andrés',    'Gómez Pérez',      'Soporte Técnico',   3),
('Jorge',     'Torres Díaz',      'Infraestructura',   4),
('Mariana',   'Fernández Cruz',   'Soporte Técnico',   5),
('Roberto',   'Silva Mora',       'Redes',             6),
('Valeria',   'Ortiz Luna',       'Dirección General', 8),
('Sofía',     'Morales Vargas',   'Recursos Humanos',  NULL),
('Fernando',  'Reyes Aguilar',    'Contabilidad',      NULL),
('Gabriela',  'Castillo Núñez',   'Ventas',            NULL);

-- 3. BODEGAS (4 registros lógicos para el inventario)
INSERT INTO Bodegas (Nombre, Tipo) VALUES
('Bodega Central TI',        'Activa'),
('Almacén Mobiliario Norte', 'Activa'),
('Cuarto de Telecomunicaciones', 'Activa'),
('Bodega de Descarte y Bajas',   'DeBajas');

-- 4. ACTIVOS (10 registros variados: Electrónicos, EquipoRed y Oficina)
INSERT INTO Activos (
    Nombre, Color, TipoAdquisicion, FechaAdquisicion, Estado, IdBodega, TipoActivo,
    Modelo, NoSerie, Marca, EsFuncional, TipoEquipoRed, NoPuertosEthernet, Material, Alto, Largo, Ancho
) VALUES
('Laptop Empresarial', 'Gris',   'Comprado', '2025-01-15', 'Asignado',   1, 'Electronico', 'Latitude 5440',    'DL-998811', 'Dell',    1, NULL,       NULL, NULL,    NULL,  NULL,   NULL),
('Laptop Desarrollo',  'Plata',  'Rentado',  '2025-03-10', 'Asignado',   1, 'Electronico', 'MacBook Pro 14',   'AP-774422', 'Apple',   1, NULL,       NULL, NULL,    NULL,  NULL,   NULL),
('Monitor 27 Pulgadas','Negro',  'Comprado', '2025-02-20', 'Disponible', 1, 'Electronico', 'UltraSharp U2723', 'DL-554433', 'Dell',    1, NULL,       NULL, NULL,    NULL,  NULL,   NULL),
('Switch Core Capa 3', 'Negro',  'Comprado', '2024-11-05', 'Asignado',   3, 'EquipoRed',   'Catalyst 9200',    'CS-112233', 'Cisco',   1, 'Switch',   48,   NULL,    NULL,  NULL,   NULL),
('Router Frontera',    'Gris',   'Rentado',  '2025-04-01', 'Disponible', 3, 'EquipoRed',   'ISR 4331',         'CS-445566', 'Cisco',   1, 'Router',   4,    NULL,    NULL,  NULL,   NULL),
('Access Point WiFi 6','Blanco', 'Comprado', '2025-05-12', 'Asignado',   3, 'EquipoRed',   'UniFi U6 Pro',     'UB-889900', 'Ubiquiti',1, 'AP',       1,    NULL,    NULL,  NULL,   NULL),
('Escritorio Ejecutivo','Café',  'Comprado', '2024-08-19', 'Asignado',   2, 'Oficina',     NULL,               NULL,        NULL,      NULL, NULL,    NULL, 'Madera',75.00, 160.00, 80.00),
('Silla Ergonómica',   'Negro',  'Comprado', '2024-09-02', 'Disponible', 2, 'Oficina',     NULL,               NULL,        NULL,      NULL, NULL,    NULL, 'Malla', 115.00,65.00,  65.00),
('Laptop Antigua',     'Negro',  'Comprado', '2021-06-10', 'Baja',       4, 'Electronico', 'ThinkPad T490',    'LN-001122', 'Lenovo',  0, NULL,       NULL, NULL,    NULL,  NULL,   NULL),
('Archivero Metálico', 'Gris',   'Comprado', '2023-07-14', 'Retirado',   2, 'Oficina',     NULL,               NULL,        NULL,      NULL, NULL,    NULL, 'Acero', 130.00,45.00,  60.00);

-- 5. SOLICITUDES (10 registros)
INSERT INTO Solicitudes (IdSolicitante, Estado, FechaSolicitud) VALUES
(8,  'Autorizada', '2026-01-10 09:15:00'),
(9,  'Autorizada', '2026-01-12 11:30:00'),
(10, 'Autorizada', '2026-02-03 14:20:00'),
(3,  'Pendiente',  '2026-02-18 10:05:00'),
(4,  'Autorizada', '2026-03-01 08:45:00'),
(5,  'Rechazada',  '2026-03-05 16:10:00'),
(6,  'Autorizada', '2026-03-14 12:00:00'),
(8,  'Pendiente',  '2026-04-02 09:50:00'),
(9,  'Rechazada',  '2026-04-10 15:40:00'),
(10, 'Pendiente',  '2026-05-01 11:15:00');

-- 6. SOLICITUDES_ACTIVOS (10 relaciones coherentes con las solicitudes)
INSERT INTO SolicitudesActivos (IdSolicitud, IdActivo) VALUES
(1, 1),  -- Sofía pidió Laptop Empresarial
(1, 7),  -- Sofía también pidió Escritorio Ejecutivo
(2, 2),  -- Fernando pidió Laptop Desarrollo
(3, 8),  -- Gabriela pidió Silla Ergonómica
(4, 3),  -- Andrés pide Monitor 27"
(5, 4),  -- Jorge pidió Switch Core
(6, 5),  -- Mariana pidió Router (Rechazada)
(7, 6),  -- Roberto pidió Access Point
(8, 3),  -- Sofía pide Monitor 27"
(10, 5); -- Gabriela pide Router

-- 7. ASIGNACIONES (10 registros: activas con FechaRetiro NULL e históricas cerradas)
INSERT INTO Asignaciones (IdActivo, IdEmpleado, FechaAsignacion, FechaRetiro) VALUES
(1,  8,  '2026-01-11 10:00:00', NULL),                  -- Activa (Estado: Asignado)
(2,  9,  '2026-01-13 12:00:00', NULL),                  -- Activa (Estado: Asignado)
(4,  4,  '2026-03-02 09:00:00', NULL),                  -- Activa (Estado: Asignado)
(6,  6,  '2026-03-15 11:30:00', NULL),                  -- Activa (Estado: Asignado)
(7,  8,  '2026-01-11 10:15:00', NULL),                  -- Activa (Estado: Asignado)
(3,  10, '2025-06-01 09:00:00', '2025-12-15 17:00:00'), -- Devuelta (Estado actual: Disponible)
(8,  9,  '2025-04-10 10:30:00', '2025-11-20 16:00:00'), -- Devuelta (Estado actual: Disponible)
(9,  3,  '2022-01-15 08:30:00', '2025-10-01 14:00:00'), -- Retirada antes de baja
(10, 8,  '2023-08-01 09:00:00', '2026-01-05 13:00:00'), -- Retirada a bodega
(5,  6,  '2025-05-01 10:00:00', '2025-09-30 18:00:00'); -- Devuelta (Estado actual: Disponible)

-- 8. MOVIMIENTOS (10 registros de auditoría: Técnicos registran, Jefes autorizan)
INSERT INTO Movimientos (IdActivo, Tipo, Fecha, IdRegistradoPor, IdAutorizadoPor) VALUES
(1,  'Entrada',    '2025-01-15 10:00:00', 3, 1),
(2,  'Entrada',    '2025-03-10 11:20:00', 4, 1),
(1,  'Asignacion', '2026-01-11 10:00:00', 3, 2),
(2,  'Asignacion', '2026-01-13 12:00:00', 5, 2),
(4,  'Asignacion', '2026-03-02 09:00:00', 4, 1),
(6,  'Asignacion', '2026-03-15 11:30:00', 6, 1),
(3,  'Retiro',     '2025-12-15 17:00:00', 3, 2),
(10, 'Retiro',     '2026-01-05 13:00:00', 7, 8),
(9,  'Retiro',     '2025-10-01 14:00:00', 5, 1),
(9,  'Baja',       '2025-10-05 16:45:00', 5, 8);
GO