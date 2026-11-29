# Guía del proyecto

- Aplicación Windows Forms en C# para .NET 8 y Windows 10 1809 o posterior. `main.cs` coordina la interfaz; `Services/` consulta y controla servicios; `Dialogs/` y `Helpers/` contienen cuadros de diálogo y utilidades.
- Conservá el comportamiento existente y las convenciones del proyecto. Evitá refactorizaciones y dependencias innecesarias; mantené sincronizados los archivos del diseñador y sus recursos.
- No incluyas secretos, configuraciones personales ni datos reales de equipos en el repositorio. Las acciones sobre servicios pueden afectar Windows: no las ejecutes durante pruebas sin un entorno apropiado y autorización.
- Compilá con `dotnet build ManageServicesGui.sln --configuration Release`. No hay pruebas automatizadas actualmente; informá qué validaciones pudiste ejecutar y sus límites.
- Respondé directamente, con pasos claros. Avisá de errores y limitaciones y explicá los cambios relevantes sin teoría innecesaria.
