/*
Plantilla de script posterior a la implementación							
--------------------------------------------------------------------------------------
 Este archivo contiene instrucciones de SQL que se anexarán al script de compilación.		
 Use la sintaxis de SQLCMD para incluir un archivo en el script posterior a la implementación.			
 Ejemplo:      :r .\miArchivo.sql								
 Use la sintaxis de SQLCMD para hacer referencia a una variable en el script posterior a la implementación.		
 Ejemplo:      :setvar TableName miTabla							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/
:r .\Scripts\TipoEquipamiento.sql
:r .\Scripts\TipoEvento.sql
:r .\Scripts\TipoUsuario.sql

:r .\Scripts\Proveedor.sql
:r .\Scripts\Marca.sql
:r .\Scripts\Caracteristica.sql