CREATE TABLE [dbo].[USUARIO]
(
	    Id_usuario INTEGER PRIMARY KEY IDENTITY(1,1),
        Nombre VARCHAR(25) NOT NULL,
        Correo VARCHAR(50) NOT NULL UNIQUE,
        Contrasenia VARCHAR(255) NOT NULL,
        Tipo_empleado VARCHAR(13) NOT NULL
            CHECK(Tipo_empleado IN ('ADMINISTRADOR', 'ENCARGADO'))

)
