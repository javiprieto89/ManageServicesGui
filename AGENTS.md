# Guía para trabajar en ManageServicesGui

## Proyecto

Aplicación de escritorio Windows Forms en C# para administrar servicios locales de Windows. El proyecto usa .NET 8, cuyo soporte finalizó en noviembre de 2026, y requiere Windows 10 1809 o posterior.

- `main.cs`: eventos, filtrado y coordinación de la interfaz; `main.Designer.cs` y `main.resx`: controles y recursos.
- `Services/`: lectura de servicios y Registro, modelo de datos y operaciones mediante `ServiceController` y la API Win32.
- `Dialogs/`: formularios de ayuda, información y edición de configuración. `Helpers/`: privilegios, iconos y ordenación.
- `Resources/app.ico`: icono de la aplicación. `ManageServicesGui.sln` y `ManageServicesGui.csproj`: solución y proyecto.

## Cambios y validación

- Conservá lo que funciona, seguí las convenciones existentes y evitá refactorizaciones, cambios de arquitectura y dependencias innecesarias. Mantené coherentes los formularios, sus archivos del diseñador y recursos.
- No incluyas credenciales, rutas personales, configuración privada ni datos reales de equipos. No registres contraseñas ni datos sensibles.
- Iniciar, detener, configurar o eliminar servicios modifica el sistema. No pruebes esas acciones en el equipo anfitrión sin autorización y un entorno apropiado. El filtro de servicios críticos es orientativo y no bloquea acciones.
- Compilá con `dotnet build ManageServicesGui.sln --configuration Release`. No hay pruebas automatizadas actualmente; informá los controles ejecutados, sus resultados y lo que no se pudo verificar.
- Actualizá el README cuando cambien los requisitos, el uso o las limitaciones. No afirmes que una función está validada si no se probó.

## Comunicación

Respondé directamente, con pasos claros. Explicá los cambios relevantes y avisá de errores y limitaciones sin agregar teoría innecesaria.
