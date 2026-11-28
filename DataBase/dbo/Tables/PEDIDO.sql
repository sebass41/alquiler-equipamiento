CREATE TABLE [dbo].[PEDIDO]
(
	Id_Pedido INTEGER PRIMARY KEY IDENTITY(1,1),
	Id_direccion INTEGER 
		REFERENCES DIRECCION(Id_direccion),
	Metodo_entrega VARCHAR(10) NOT NULL
		CHECK(Metodo_entrega IN ('lOCAL', 
								'DOMICILIO',
								'EVENTO')),
	Fecha_desde DATE NOT NULL,
	Fecha_hasta DATE NOT NULL,
	Monto_total MONEY
)
