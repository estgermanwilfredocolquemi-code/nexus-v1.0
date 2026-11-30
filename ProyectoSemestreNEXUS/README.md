# Proyecto semestral de ejemplo — NEXUS

Aplicación de escritorio mínima en C# y Windows Forms para registrar una expedición. Incluye un objeto de explorador, inventario basado en List<string>, decisiones de juego con condicionales, eventos de botones y persistencia en SQL Server.

## Requisitos

- Windows
- .NET 10 SDK
- SQL Server si se quiere usar el guardado

## Ejecución

1. Crea la base de datos NEXUS en la instancia de SQL Server.
2. Ejecuta schema.sql dentro de esa base.
3. Configura la variable de entorno NEXUS_SQL_CONNECTION con la cadena de conexión correspondiente. No guardes credenciales en el código fuente.
4. Desde esta carpeta ejecuta dotnet run.

Si la variable de conexión no está configurada, la interfaz y la exploración funcionan; el botón de guardado explica cómo habilitar la base de datos.

