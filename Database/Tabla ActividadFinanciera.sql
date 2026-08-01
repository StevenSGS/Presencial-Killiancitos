CREATE TABLE ActividadFinanciera (
    IdActividadFinanciera INT PRIMARY KEY IDENTITY(1,1) NOT NULL,
    NombreActividadFinanciera VARCHAR(100) NOT NULL UNIQUE,
    DescripcionActividadFinanciera VARCHAR(150) NOT NULL,
    NivelDeRiesgo INT NOT NULL CHECK (NivelDeRiesgo IN (1,2,3)),
    FechaDeRegistro DATETIME NOT NULL DEFAULT GETDATE(),
    FechaDeModificacion DATETIME NULL,
    Estado BIT NOT NULL CHECK (Estado IN (0,1)) 
);

INSERT INTO ActividadFinanciera (NombreActividadFinanciera, DescripcionActividadFinanciera, NivelDeRiesgo, Estado)
VALUES ('Profesionales en derecho', 'Actividades relacionadas con servicios legales', 2, 1),
       ('Profesionales en contaduría', 'Actividades relacionadas con servicios contables', 2, 1),
       ('Casinos', 'Actividades de juegos de azar y apuestas', 3, 1),
       ('Compra y venta de bienes y muebles', 'Comercio de bienes muebles', 2, 1),
       ('Comercio de metales y piedras preciosas', 'Actividades de compraventa de metales y piedras preciosas', 3, 1),
       ('Administración de dinero', 'Gestión y administración de fondos', 3, 1),
       ('Cuentas bancarias de ahorros', 'Servicios relacionados con cuentas de ahorro', 1, 1);
