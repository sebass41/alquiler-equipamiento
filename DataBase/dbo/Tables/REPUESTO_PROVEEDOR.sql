CREATE TABLE [dbo].[REPUESTO_PROVEEDOR]
(
	Id_repuesto INTEGER NOT NULL
		REFERENCES REPUESTO(Id_repuesto),
	Id_proveedor INTEGER NOT NULL
		REFERENCES PROVEEDOR(Id_proveedor),
	Fecha DATE NOT NULL,
	Cantidad NUMERIC(9) NOT NULL,

	PRIMARY KEY(Id_repuesto, Id_proveedor, Fecha)
)
