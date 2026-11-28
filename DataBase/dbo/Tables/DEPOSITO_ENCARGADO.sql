CREATE TABLE [dbo].[DEPOSITO_ENCARGADO]
(
	Id_deposito INTEGER NOT NULL
		REFERENCES DEPOSITO(Id_deposito),
	Id_encargado INTEGER NOT NULL
		REFERENCES ENCARGADO(Id_encargado),
	Estado VARCHAR(10) NOT NULL
		CHECK(Estado IN('ACTIVO',
						'INACTIVO',
						'SUSPENDIDO')),

	PRIMARY KEY(Id_deposito, Id_encargado)
)
