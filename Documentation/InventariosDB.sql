--CREATE DATABASE InventariosDB;
--GO
--USE InventariosDB;
--GO

-- DROP DATABASE IF EXISTS InnventariosDB;

CREATE TABLE Usuarios(
IdUsuario INT IDENTITY(1,1) PRIMARY  KEY,
NombreUsuario NVARCHAR(50) NOT NULL UNIQUE,
PassWordHash NVARCHAR(64) NOT NULL,
Rol NVARCHAR(10) NOT NULL CHECK (Rol IN ('Jefe','Tecnico')),
Activo BIT NOT NULL DEFAULT 1
);

CREATE TABLE Empleados(
IdEmpleado INT IDENTITY(1,1) PRIMARY KEY,
Nombre NVARCHAR(50) NOT NULL,
Apellidos NVARCHAR(60) NOT NULL,
Departamento NVARCHAR(60) NOT NULL,
IdUsuario INT NULL REFERENCES Usuarios(IdUsuario)
);

CREATE TABLE Bodegas(
IdBodega  INT IDENTITY(1,1) PRIMARY KEY,
Nombre    NVARCHAR(60) NOT NULL,
Tipo      NVARCHAR(10) NOT NULL CHECK (Tipo IN ('Activa','DeBajas'))
);

CREATE TABLE  Activos(
IdActivo INT IDENTITY(1,1) PRIMARY KEY,
Nombre NVARCHAR(80) NOT NULL,
Color NVARCHAR(10) NULL,
TipoAdquisicion NVARCHAR(10) NOT NULL CHECK (TipoAdquisicion IN ('Comprado','Rentado')),
FechaAdquisicion DATE NOT NULL,
Estado NVARCHAR(12) NOT NULL CHECK (Estado IN ('Disponible','Asignado','Retirado','Baja')),
IdBodega INT NOT NULL REFERENCES Bodegas(IdBodega),
TipoActivo NVARCHAR(15) NOT NULL CHECK(TipoActivo IN ('Electronico','EquipoRed','Oficina')),
Modelo NVARCHAR(50) NULL,
NoSerie NVARCHAR(50) NULL,
Marca NVARCHAR(50) NULL,
EsFuncional BIT NULL,
TipoEquipoRed NVARCHAR(30) null,
NoPuertosEthernet INT NULL,
Material NVARCHAR(40) NULL,
Alto DECIMAL(8,2) NULL,
Largo DECIMAL(8,2) NULL,
Ancho DECIMAL(8,2) NULL
);

CREATE TABLE Solicitudes (
IdSolicitud INT IDENTITY(1,1) PRIMARY KEY,
IdSolicitante  INT NOT NULL REFERENCES Empleados(IdEmpleado),
Estado NVARCHAR(12) NOT NULL DEFAULT 'Pendiente' CHECK (Estado IN ('Pendiente','Autorizada','Rechazada')),
FechaSolicitud DATETIME NOT NULL DEFAULT GETDATE(),
Tipo NVARCHAR(12) NOT NULL DEFAULT 'Asignacion' CHECK (Tipo IN ('Ingreso','Asignacion','Baja')),
Motivo NVARCHAR(250) NULL,
MotivoRechazo NVARCHAR(250) NULL
);

CREATE TABLE SolicitudesActivos(
IdSolicitud INT NOT NULL REFERENCES Solicitudes(IdSolicitud),
IdActivo INT NOT NULL REFERENCES Activos(IdActivo),
CONSTRAINT  PK_SolicitudActivos PRIMARY KEY (IdSolicitud, IdActivo)
);

CREATE TABLE SolicitudesNuevosActivos(
IdSolicitudActivo INT IDENTITY(1,1) PRIMARY KEY,
IdSolicitud INT NOT NULL REFERENCES Solicitudes(IdSolicitud),
Nombre NVARCHAR(80) NOT NULL,
Color NVARCHAR(10) NULL,
TipoAdquisicion NVARCHAR(10) NOT NULL CHECK (TipoAdquisicion IN ('Comprado','Rentado')),
FechaAdquisicion DATE NOT NULL,
IdBodega INT NOT NULL REFERENCES Bodegas(IdBodega),
TipoActivo NVARCHAR(15) NOT NULL CHECK(TipoActivo IN ('Electronico','EquipoRed','Oficina')),
Modelo NVARCHAR(50) NULL,
NoSerie NVARCHAR(50) NULL,
Marca NVARCHAR(50) NULL,
EsFuncional BIT NULL,
TipoEquipoRed NVARCHAR(30) NULL,
NoPuertosEthernet INT NULL,
Material NVARCHAR(40) NULL,
Alto DECIMAL(8,2) NULL,
Largo DECIMAL(8,2) NULL,
Ancho DECIMAL(8,2) NULL
);

CREATE TABLE Asignaciones(
IdAsignacion INT IDENTITY(1,1) PRIMARY KEY,
IdActivo INT NOT NULL REFERENCES Activos(IdActivo),
IdEmpleado INT NOT NULL REFERENCES Empleados(IdEmpleado),
FechaAsignacion DATETIME NOT NULL DEFAULT GETDATE(),
FechaRetiro DATETIME NULL
);

CREATE TABLE Movimientos(
IdMovimiento  INT IDENTITY(1,1) PRIMARY KEY,
IdActivo INT NOT NULL REFERENCES Activos(IdActivo),
Tipo NVARCHAR(12) NOT NULL CHECK(Tipo IN ('Entrada','Asignacion','Retiro','Baja')),
Fecha DATETIME NOT NULL DEFAULT GETDATE(),
IdRegistradoPor INT NOT NULL REFERENCES Usuarios(IdUsuario),
IdAutorizadoPor INT NULL REFERENCES Usuarios(IdUsuario)
);
