CREATE TABLE Archivo (
    IdArchivo INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Nombre VARCHAR(10) NOT NULL,
    TextoDelArchivo VARCHAR(MAX) NOT NULL,
    Fuente VARCHAR(2000) NOT NULL,
    FechaDeRegistro DATETIME NOT NULL
);

INSERT INTO Archivo (Nombre,TextoDelArchivo,Fuente,FechaDeRegistro)
VALUES ('Archivo1','Este es el contenido del primer archivo de ejemplo.','https://ejemplo.com/documento1',GETDATE()),
       ('Archivo2','Segundo texto almacenado en la base de datos para pruebas.','https://ejemplo.com/documento2',GETDATE());