CREATE TABLE [dbo].[PAGO]
(
	Id_pago INTEGER PRIMARY KEY,
	Num_cuota INTEGER NOT NULL,
	Id_forma_pago INTEGER NOT NULL,
	Monto MONEY NOT NULL,
	Medio VARCHAR(12) NOT NULL
		CHECK(Medio IN('DEBITO',
						'CREDITO',
						'EFECTIVO')),

	FOREIGN KEY (Num_cuota, Id_forma_pago)
		REFERENCES CUOTA(Num_cuota, Id_forma_pago)
)
