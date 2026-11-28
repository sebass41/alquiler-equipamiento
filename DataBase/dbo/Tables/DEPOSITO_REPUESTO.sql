CREATE TABLE [dbo].[DEPOSITO_REPUESTO]
(
	Id_deposito INTEGER NOT NULL
		REFERENCES DEPOSITO(Id_deposito),
	Id_repuesto INTEGER NOT NULL
		REFERENCES REPUESTO(Id_repuesto),

	PRIMARY KEY(Id_deposito, Id_repuesto)
)
