# Manage Services GUI

Aplicación de escritorio para consultar y administrar servicios de Windows mediante una interfaz gráfica. Permite controlar servicios y modificar parte de su configuración sin usar la consola de comandos.

*Windows desktop application for viewing and managing Windows services, built with C# and WinForms.*

## Funciones

- Buscar, filtrar y ordenar servicios; consultar su estado, descripción y propiedades.
- Iniciar, detener, pausar, reanudar y reiniciar servicios, según su estado y capacidades.
- Cambiar el tipo de inicio o la cuenta de inicio de sesión desde el menú contextual.
- Eliminar un servicio con confirmación. Windows puede diferir su eliminación hasta que el servicio esté detenido y se cierren sus identificadores abiertos.
- Actualizar la lista con F5 y consultar la ayuda integrada con F1.

## Requisitos

- Windows 10 versión 1809 o posterior.
- [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) para ejecutar la aplicación compilada.
- SDK de .NET 8 o posterior para compilar. La compilación restaura el paquete NuGet `System.ServiceProcess.ServiceController` 8.0.0.
- Para modificar servicios, ejecutar como administrador. Sin elevación se puede consultar la lista, sujeto a los permisos del sistema.

## Compilar y ejecutar

Desde PowerShell, en la raíz del proyecto:

```powershell
dotnet restore ManageServicesGui.sln
dotnet build ManageServicesGui.sln --configuration Release --no-restore
```

La aplicación compilada se encuentra en `bin\Release\net8.0-windows10.0.17763.0\ManageServicesGui.exe`. Abrila normalmente para consultar servicios o mediante **Ejecutar como administrador** para administrarlos. La interfaz también ofrece relanzarla con elevación.

## Uso

Escribí parte del nombre o de la descripción en el buscador, o elegí una categoría en el filtro. Seleccioná un servicio para ver sus detalles; hacé clic derecho para acceder a sus acciones y configuración. Por ejemplo, para cambiar el inicio de un servicio, seleccioná **Editar tipo de inicio…** en el menú contextual y elegí una de las opciones disponibles.

El filtro de servicios críticos usa una lista fija orientativa y no bloquea ninguna acción. La eliminación de un servicio es una operación permanente. Comprobá su función y dependencias antes de modificarlo; la aplicación solicita confirmación antes de eliminarlo.

## Implementación y límites

La interfaz usa Windows Forms. `Services/ServiceRepository.cs` obtiene información de servicios y del Registro; `Services/ServiceManager.cs` usa `ServiceController` y llamadas Win32 para controlarlos y configurarlos. `Dialogs/` contiene los cuadros de diálogo y `Helpers/` agrupa utilidades de interfaz y privilegios.

[.NET 8 dejó de recibir soporte el 10 de noviembre de 2026](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core); queda pendiente actualizar la plataforma. El proyecto administra servicios de la máquina local. Las operaciones dependen de los permisos, el estado y las capacidades de cada servicio; algunas pueden fallar o tardar hasta 30 segundos al esperar un cambio de estado. El selector de inicio ofrece Automático, Manual y Deshabilitado. Los servicios inaccesibles pueden omitirse de la lista y el PID puede no estar disponible o no ser confiable. No hay pruebas automatizadas en el repositorio.

## Licencia

No se ha definido una licencia para este proyecto.
