CREATE TABLE [dbo].[TARIFA]
(
	Id_tarifa INTEGER PRIMARY KEY IDENTITY(1,1),
	Id_tipoEquipamiento INTEGER 
		REFERENCES TIPO_EQUIPAMIENTO(Id_tipoEquipamiento),
	Id_tipoCliente INTEGER
		REFERENCES TIPO_CLIENTE(Id_tipoCliente),
	Id_tipoEvento INTEGER
		REFERENCES TIPO_EVENTO(Id_tipoEvento),
	Fecha_desde DATE NOT NULL,
	Fecha_hasta DATE NOT NULL,
	Precio MONEY NOT NULL,
	Dias_min numeric(2) NOT NULL,
	Dias_max numeric(2) NOT NULL,

	CHECK(Fecha_hasta > Fecha_desde), CHECK(Dias_max > Dias_min)
)
