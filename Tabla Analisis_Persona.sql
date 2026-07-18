CREATE TABLE Analisis_Persona (
    IdAnalisis INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    IdPersona VARCHAR(30) NOT NULL,
    NivelDeRiesgoGenerado INT NOT NULL,
    TotalDePalabrasClaveEncontradas INT NOT NULL,
    CantidadDeArchivosEmparejados INT NOT NULL,
    FechaDeAnalisis DATETIME NOT NULL,
    Comentario VARCHAR(100) NOT NULL
);

