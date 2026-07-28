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

INSERT INTO ActividadesPersona (IdPersona, IdActividadFinanciera, FechaDeRegistro, Estado)
VALUES (1, 1, GETDATE(), 1),
       (1, 6, GETDATE(), 1),
       (1, 7, GETDATE(), 1),
       (2, 7, GETDATE(), 1),
       (3, 3, GETDATE(), 1),
       (3, 4, GETDATE(), 1),
       (3, 5, GETDATE(), 1);