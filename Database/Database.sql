CREATE DATABASE PROYECTO_LOS_KILLIANCITOS;
GO

USE PROYECTO_LOS_KILLIANCITOS;
GO

CREATE TABLE PERSONAS (
    IdPersona int primary key identity(1,1) not null,
    IdentificacionPersona varchar(30) not null,
    TipoIdentificacion int not null,
    NombrePersona varchar (100) not null,
    PrimerApellidoPersona varchar (100) null,
    SegundoApellidoPersona varchar (100) null,
    Telefono varchar (20) not null,
    CorreoElectronico varchar (200) not null,
    Direccion varchar (500) not null,
    EstadoDeRiesgo int not null, 
    FechaDeRegistro Datetime not null,
    FechaDeModificacion Datetime null,
    Estado bit not null
);
GO

CREATE TABLE ActividadFinanciera (
    IdActividadFinanciera INT PRIMARY KEY IDENTITY(1,1) NOT NULL,
    NombreActividadFinanciera VARCHAR(100) NOT NULL UNIQUE,
    DescripcionActividadFinanciera VARCHAR(150) NOT NULL,
    NivelDeRiesgo INT NOT NULL CHECK (NivelDeRiesgo IN (1,2,3)),
    FechaDeRegistro DATETIME NOT NULL DEFAULT GETDATE(),
    FechaDeModificacion DATETIME NULL,
    Estado BIT NOT NULL CHECK (Estado IN (0,1)) 
);
GO

CREATE TABLE ActividadesPersona (
    IdActividadPersona INT PRIMARY KEY IDENTITY(1,1) NOT NULL,
    IdActividadFinanciera INT NOT NULL,
    IdPersona INT NOT NULL,
    FechaDeRegistro DATETIME NOT NULL,
    FechaDeModificacion DATETIME NULL,
    Estado BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_ActividadesPersona_ActividadFinanciera FOREIGN KEY (IdActividadFinanciera) REFERENCES ActividadFinanciera(IdActividadFinanciera),
    CONSTRAINT FK_ActividadesPersona_Personas FOREIGN KEY (IdPersona) REFERENCES PERSONAS(IdPersona)
);
GO

CREATE TABLE BITACORA_EVENTOS (
    IdEvento INT IDENTITY(1,1) PRIMARY KEY,  
    TablaDeEvento VARCHAR(50) NOT NULL,     
    TipoDeEvento VARCHAR(20) NOT NULL,
    FechaDeEvento DATETIME NOT NULL,
    DescripcionDeEvento VARCHAR(MAX) NOT NULL,
    StackTrace VARCHAR(MAX) NOT NULL,
    DatosAnteriores VARCHAR(MAX) NULL,
    DatosPosteriores VARCHAR(MAX) NULL
);
GO

CREATE TABLE Archivo (
    IdArchivo INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Nombre VARCHAR(10) NOT NULL,
    TextoDelArchivo VARCHAR(MAX) NOT NULL,
    Fuente VARCHAR(2000) NOT NULL,
    FechaDeRegistro DATETIME NOT NULL
);
GO

CREATE TABLE Analisis_Persona (
    IdAnalisis INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    IdPersona VARCHAR(30) NOT NULL,
    NivelDeRiesgoGenerado INT NOT NULL,
    TotalDePalabrasClaveEncontradas INT NOT NULL,
    CantidadDeArchivosEmparejados INT NOT NULL,
    FechaDeAnalisis DATETIME NOT NULL,
    Comentario VARCHAR(100) NOT NULL
);
GO

CREATE TABLE PalabrasClave (
    IdPalabra INT PRIMARY KEY IDENTITY(1,1) NOT NULL,
    Palabra VARCHAR(30) NOT NULL,
    Orden INT NOT NULL,
    FechaDeRegistro DATETIME NOT NULL,
    FechaDeModificacion DATETIME NOT NULL,
    Estado INT NOT NULL
);
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetRoles](
	[Id] [nvarchar](128) NOT NULL,
	[Name] [nvarchar](256) NOT NULL,
 CONSTRAINT [PK_dbo.AspNetRoles] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUserClaims](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [nvarchar](128) NOT NULL,
	[ClaimType] [nvarchar](max) NULL,
	[ClaimValue] [nvarchar](max) NULL,
 CONSTRAINT [PK_dbo.AspNetUserClaims] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUserLogins](
	[LoginProvider] [nvarchar](128) NOT NULL,
	[ProviderKey] [nvarchar](128) NOT NULL,
	[UserId] [nvarchar](128) NOT NULL,
 CONSTRAINT [PK_dbo.AspNetUserLogins] PRIMARY KEY CLUSTERED 
(
	[LoginProvider] ASC,
	[ProviderKey] ASC,
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUserRoles](
	[UserId] [nvarchar](128) NOT NULL,
	[RoleId] [nvarchar](128) NOT NULL,
 CONSTRAINT [PK_dbo.AspNetUserRoles] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC,
	[RoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUsers](
	[Id] [nvarchar](128) NOT NULL,
	[Email] [nvarchar](256) NULL,
	[EmailConfirmed] [bit] NOT NULL,
	[PasswordHash] [nvarchar](max) NULL,
	[SecurityStamp] [nvarchar](max) NULL,
	[PhoneNumber] [nvarchar](max) NULL,
	[PhoneNumberConfirmed] [bit] NOT NULL,
	[TwoFactorEnabled] [bit] NOT NULL,
	[LockoutEndDateUtc] [datetime] NULL,
	[LockoutEnabled] [bit] NOT NULL,
	[AccessFailedCount] [int] NOT NULL,
	[UserName] [nvarchar](256) NOT NULL,
 CONSTRAINT [PK_dbo.AspNetUsers] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
ALTER TABLE [dbo].[AspNetUserClaims]  WITH CHECK ADD  CONSTRAINT [FK_dbo.AspNetUserClaims_dbo.AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserClaims] CHECK CONSTRAINT [FK_dbo.AspNetUserClaims_dbo.AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[AspNetUserLogins]  WITH CHECK ADD  CONSTRAINT [FK_dbo.AspNetUserLogins_dbo.AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserLogins] CHECK CONSTRAINT [FK_dbo.AspNetUserLogins_dbo.AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[AspNetUserRoles]  WITH CHECK ADD  CONSTRAINT [FK_dbo.AspNetUserRoles_dbo.AspNetRoles_RoleId] FOREIGN KEY([RoleId])
REFERENCES [dbo].[AspNetRoles] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserRoles] CHECK CONSTRAINT [FK_dbo.AspNetUserRoles_dbo.AspNetRoles_RoleId]
GO
ALTER TABLE [dbo].[AspNetUserRoles]  WITH CHECK ADD  CONSTRAINT [FK_dbo.AspNetUserRoles_dbo.AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserRoles] CHECK CONSTRAINT [FK_dbo.AspNetUserRoles_dbo.AspNetUsers_UserId]
GO

INSERT INTO AspNetRoles (Id, Name)
VALUES (NEWID(), 'Analista');
GO

INSERT INTO AspNetRoles (Id, Name)
VALUES (NEWID(), 'Administrador');
GO


INSERT INTO PERSONAS (IdentificacionPersona, TipoIdentificacion, NombrePersona, PrimerApellidoPersona, SegundoApellidoPersona, Telefono, CorreoElectronico, Direccion, EstadoDeRiesgo, FechaDeRegistro, FechaDeModificacion, Estado)
VALUES ('Banco-U12', 1, 'Carlos', 'Rodríguez', 'García', '+506 8765-4321', 'carlos.rodriguez@email.com', 'Calle Principal 123, San José', 2, GETDATE(), GETDATE(), 1),
       ('Ad-34', 2, 'María', 'López', NULL, '+506 8234-5678', 'maria.lopez@email.com', 'Avenida Central 456, Cartago', 1, GETDATE(), GETDATE(), 1),
       ('Con-2345', 2, 'Juan', 'Mora', 'Salazar', '+506 8901-2345', 'juan.mora@email.com', 'Paseo Colón 789, Heredia', 3, GETDATE(), GETDATE(), 1);
GO

INSERT INTO ActividadFinanciera (NombreActividadFinanciera, DescripcionActividadFinanciera, NivelDeRiesgo, Estado)
VALUES ('Profesionales en derecho', 'Actividades relacionadas con servicios legales', 2, 1),
       ('Profesionales en contaduría', 'Actividades relacionadas con servicios contables', 2, 1),
       ('Casinos', 'Actividades de juegos de azar y apuestas', 3, 1),
       ('Compra y venta de bienes y muebles', 'Comercio de bienes muebles', 2, 1),
       ('Comercio de metales y piedras preciosas', 'Actividades de compraventa de metales y piedras preciosas', 3, 1),
       ('Administración de dinero', 'Gestión y administración de fondos', 3, 1),
       ('Cuentas bancarias de ahorros', 'Servicios relacionados con cuentas de ahorro', 1, 1);
GO

INSERT INTO ActividadesPersona (IdPersona, IdActividadFinanciera, FechaDeRegistro, Estado)
VALUES (1, 1, GETDATE(), 1),
       (1, 6, GETDATE(), 1),
       (1, 7, GETDATE(), 1),
       (2, 7, GETDATE(), 1),
       (3, 3, GETDATE(), 1),
       (3, 4, GETDATE(), 1),
       (3, 5, GETDATE(), 1);
GO

INSERT INTO Archivo (Nombre,TextoDelArchivo,Fuente,FechaDeRegistro)
VALUES ('Archivo1','Este es el contenido del primer archivo de ejemplo.','https://ejemplo.com/documento1',GETDATE()),
       ('Archivo2','Segundo texto almacenado en la base de datos para pruebas.','https://ejemplo.com/documento2',GETDATE());
GO

INSERT INTO PalabrasClave (Palabra, Orden, FechaDeRegistro, FechaDeModificacion, Estado)
VALUES ('Lavado', 1, GETDATE(), GETDATE(), 1),
       ('Activos', 2, GETDATE(), GETDATE(), 1),
       ('Terrorismo', 3, GETDATE(), GETDATE(), 1),
       ('Financiamiento', 4, GETDATE(), GETDATE(), 1),
       ('Blanqueo', 5, GETDATE(), GETDATE(), 1),
       ('Corrupción', 6, GETDATE(), GETDATE(), 1),
       ('Narcotráfico', 7, GETDATE(), GETDATE(), 1),
       ('Fraude', 8, GETDATE(), GETDATE(), 1),
       ('Soborno', 9, GETDATE(), GETDATE(), 1),
       ('Extorsión', 10, GETDATE(), GETDATE(), 1);
GO