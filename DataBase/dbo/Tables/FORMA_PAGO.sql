CREATE TABLE [dbo].[FORMA_PAGO]
(
	Id_formaPago INTEGER PRIMARY KEY IDENTITY(1,1),
	Tipo VARCHAR(7) NOT NULL
		CHECK(Tipo IN('CONTADO',
					'CUOTAS')),
	Cantidad_cuotas numeric(3) NOT NULL
)
