CREATE TABLE [dbo].[REPUESTO]
(
	Id_repuesto INTEGER PRIMARY KEY IDENTITY(1,1),
	nombre varchar(30) NOT NULL,
	stock numeric(5) NOT NULL,
)
