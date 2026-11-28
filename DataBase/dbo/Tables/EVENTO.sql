CREATE TABLE [dbo].[EVENTO]
(
	Id_evento INTEGER PRIMARY KEY IDENTITY(1,1),
	Id_tipoEvento INTEGER NOT NULL 
		REFERENCES TIPO_EVENTO(Id_tipoEvento),
	Id_direccion INTEGER NOT NULL 
		REFERENCES DIRECCION(Id_direccion),
	Fecha DATE NOT NULL,
	Hora_inicio TIME NOT NULL,
	Hora_fin TIME NOT NULL,

	CHECK(Hora_fin > Hora_inicio)
)
