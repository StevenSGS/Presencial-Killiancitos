CREATE TABLE PalabrasClave (
    IdPalabra INT PRIMARY KEY IDENTITY(1,1) NOT NULL,
    Palabra VARCHAR(30) NOT NULL,
    Orden INT NOT NULL,
    FechaDeRegistro DATETIME NOT NULL,
    FechaDeModificacion DATETIME NOT NULL,
    Estado INT NOT NULL
);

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
