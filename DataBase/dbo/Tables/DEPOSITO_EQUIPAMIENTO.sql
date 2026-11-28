CREATE TABLE [dbo].[DEPOSITO_EQUIPAMIENTO]
(
	Id_deposito INTEGER NOT NULL
		REFERENCES DEPOSITO(Id_deposito),
	Id_equipamiento INTEGER NOT NULL
		REFERENCES EQUIPAMIENTO(Id_equipamiento),
	Fecha DATE NOT NULL,

	PRIMARY KEY(Id_deposito, Id_equipamiento, Fecha)
)
