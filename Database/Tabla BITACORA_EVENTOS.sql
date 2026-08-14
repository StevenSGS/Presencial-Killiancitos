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