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

INSERT INTO PERSONAS (IdentificacionPersona, TipoIdentificacion, NombrePersona, PrimerApellidoPersona, SegundoApellidoPersona, Telefono, CorreoElectronico, Direccion, EstadoDeRiesgo, FechaDeRegistro, FechaDeModificacion, Estado)
VALUES ('Banco-U12', 1, 'Carlos', 'Rodríguez', 'García', '+506 8765-4321', 'carlos.rodriguez@email.com', 'Calle Principal 123, San José', 2, GETDATE(), GETDATE(), 1),
       ('Ad-34', 2, 'María', 'López', NULL, '+506 8234-5678', 'maria.lopez@email.com', 'Avenida Central 456, Cartago', 1, GETDATE(), GETDATE(), 1),
       ('Con-2345', 2, 'Juan', 'Mora', 'Salazar', '+506 8901-2345', 'juan.mora@email.com', 'Paseo Colón 789, Heredia', 3, GETDATE(), GETDATE(), 1);