# Sistema de Gestión de Alquiler de Equipamiento para Eventos

## Descripción

Esta aplicación permite gestionar el alquiler de equipamiento para eventos. Actualmente cuenta con las siguientes funcionalidades:

- Registro de clientes.
- Consulta y listado de clientes.
- Registro de equipamientos individuales.
- Registro de equipamientos colectivos.
- Registro de pedidos.
- Gestión de solicitudes asociadas a eventos.

## Requisitos

Antes de ejecutar la aplicación es necesario contar con:

- SQL Server instalado.
- SQL Server Management Studio (SSMS) o herramienta equivalente.
- .NET Runtime correspondiente a la versión 10.0.

## Instalación de la Base de Datos

1. Abrir SQL Server Management Studio.
2. Conectarse a la instancia de SQL Server
3. Publicar o restaurar la base de datos incluida en el proyecto.

## Configuración de la Cadena de Conexión

La aplicación utiliza un archivo `appsettings.json` ubicado en Guid.

Cambiar la cadena de conexión a la generada al momento de publicar

**Ejemplo del archivo appsettings.json:**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=SERVIDOR;Database=AlquilerEquipamiento;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

## Funcionalidades Disponibles

### Clientes

Permite:

- Registrar clientes.
- Visualizar clientes registrados.
- Consultar datos de contacto.

### Equipamientos Individuales

Permite registrar equipamientos únicos, como por ejemplo:

- Micrófonos.
- Proyectores.
- Consolas de audio.
- Cámaras.
- Monitores.

Cada equipamiento individual tiene un identificador propio y puede ser asignado a pedidos específicos.

### Equipamientos Colectivos

Permite registrar equipamientos manejados por stock:

- Cables.
- Adaptadores.
- Atriles.
- Soportes.
- Extensiones.

### Pedidos

Permite:

- Crear pedidos asociados a clientes para sus eventos correspondientes.
- Configurar fechas de utilización.
- Seleccionar método de entrega.
- Asociar equipamientos al pedido.

## Integrantes

Sebastián Suárez
Matías Bitancort