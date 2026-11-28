CREATE TABLE [dbo].[CUOTA]
(
	Num_cuota INTEGER NOT NULL,
	Id_forma_pago INTEGER NOT NULL
		REFERENCES FORMA_PAGO(Id_formaPago),
	Vencimiento DATE NOT NULL,
	Estado VARCHAR(10) NOT NULL
		CHECK(Estado IN('PENDIENTE',
						'FINALIZADO',
						'VENCIDO')),
	Monto MONEY NOT NULL

	PRIMARY KEY(Num_cuota, Id_forma_pago)
)
