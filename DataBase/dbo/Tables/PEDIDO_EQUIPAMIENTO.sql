CREATE TABLE [dbo].[PEDIDO_EQUIPAMIENTO]
(
	Id_pedido INTEGER NOT NULL 
		REFERENCES PEDIDO(Id_pedido),
	Id_equipamiento INTEGER NOT NULL
		REFERENCES EQUIPAMIENTO(Id_equipamiento),
	Estado_devolucion VARCHAR(20)
		CHECK(Estado_devolucion IN('CORRECTO',
									'CON DAÑOS',
									'INCOMPLETO')),
		Cantidad INTEGER NOT NULL DEFAULT 1
		CHECK(Cantidad > 0),

	PRIMARY KEY(Id_pedido, Id_equipamiento)
)
