CREATE TABLE [dbo].[SOLICITUD_EQUIPAMIENTO]
(
    Id_solicitud INTEGER NOT NULL
        REFERENCES SOLICITUD(Id_solicitud),

    Id_equipamiento INTEGER NOT NULL
        REFERENCES TIPO_EQUIPAMIENTO(Id_tipoEquipamiento),

    Cantidad INTEGER NOT NULL CHECK(Cantidad > 0),

    PRIMARY KEY (Id_solicitud, Id_equipamiento)
)
