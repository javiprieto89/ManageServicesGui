// =============================================================================
// ManageServicesGui — Services/ServiceManager.cs
//
// Responsabilidad única: MODIFICAR el estado de servicios de Windows.
//   • Iniciar, detener, pausar, reanudar y reiniciar mediante ServiceController.
//   • Eliminar permanentemente mediante P/Invoke a advapi32.dll.
//   • Cambiar el tipo de inicio y la cuenta de inicio de sesión mediante
//     ChangeServiceConfig (P/Invoke).
//   • NO conoce la UI; lanza excepciones en lugar de mostrar MessageBox.
//   • NO lee propiedades de servicios; eso es responsabilidad de ServiceRepository.
//   • Todos sus métodos son bloqueantes: deben ejecutarse en Task.Run().
// =============================================================================

using System.Runtime.InteropServices;
using System.ServiceProcess;

namespace ManageServicesGui.Services
{
    /// <summary>
    /// Responsable de todas las operaciones que <b>modifican</b> el estado o la
    /// configuración de un servicio de Windows: iniciar, detener, pausar, reanudar,
    /// reiniciar, eliminar y editar propiedades.
    /// <para>
    /// Usa <see cref="ServiceController"/> para las operaciones de control de estado,
    /// y P/Invoke directo a <c>advapi32.dll</c> para las operaciones que la API
    /// administrada no expone (eliminar, cambiar tipo de inicio, cambiar cuenta).
    /// </para>
    /// </summary>
    internal static class ServiceManager
    {
        /// <summary>Timeout máximo para esperar que un servicio cambie de estado.</summary>
        private static readonly TimeSpan StateChangeTimeout = TimeSpan.FromSeconds(30);

        // ── Operaciones de control de estado ─────────────────────────────────

        /// <summary>
        /// Inicia el servicio especificado y espera a que alcance el estado
        /// <see cref="ServiceControllerStatus.Running"/>.
        /// Es un no-op si el servicio ya está en ejecución.
        /// </summary>
        /// <param name="serviceName">Nombre interno del servicio.</param>
        internal static void Start(string serviceName)
        {
            using var sc = new ServiceController(serviceName);
            if (sc.Status == ServiceControllerStatus.Running) return;

            sc.Start();
            sc.WaitForStatus(ServiceControllerStatus.Running, StateChangeTimeout);
        }

        /// <summary>
        /// Detiene el servicio especificado y espera a que alcance el estado
        /// <see cref="ServiceControllerStatus.Stopped"/>.
        /// Es un no-op si el servicio ya está detenido.
        /// </summary>
        /// <param name="serviceName">Nombre interno del servicio.</param>
        internal static void Stop(string serviceName)
        {
            using var sc = new ServiceController(serviceName);
            if (sc.Status != ServiceControllerStatus.Running) return;

            sc.Stop();
            sc.WaitForStatus(ServiceControllerStatus.Stopped, StateChangeTimeout);
        }

        /// <summary>
        /// Pausa el servicio especificado.
        /// Solo funciona si el servicio soporta pausa (<c>CanPauseAndContinue == true</c>).
        /// </summary>
        /// <param name="serviceName">Nombre interno del servicio.</param>
        internal static void Pause(string serviceName)
        {
            using var sc = new ServiceController(serviceName);
            if (sc.Status != ServiceControllerStatus.Running) return;

            sc.Pause();
            sc.WaitForStatus(ServiceControllerStatus.Paused, StateChangeTimeout);
        }

        /// <summary>
        /// Reanuda un servicio pausado.
        /// </summary>
        /// <param name="serviceName">Nombre interno del servicio.</param>
        internal static void Resume(string serviceName)
        {
            using var sc = new ServiceController(serviceName);
            if (sc.Status != ServiceControllerStatus.Paused) return;

            sc.Continue();
            sc.WaitForStatus(ServiceControllerStatus.Running, StateChangeTimeout);
        }

        /// <summary>
        /// Reinicia el servicio: lo detiene si estaba corriendo y luego lo inicia.
        /// </summary>
        /// <param name="serviceName">Nombre interno del servicio.</param>
        internal static void Restart(string serviceName)
        {
            using var sc = new ServiceController(serviceName);

            if (sc.Status == ServiceControllerStatus.Running)
            {
                sc.Stop();
                sc.WaitForStatus(ServiceControllerStatus.Stopped, StateChangeTimeout);
            }

            sc.Start();
            sc.WaitForStatus(ServiceControllerStatus.Running, StateChangeTimeout);
        }

        // ── Eliminación permanente ────────────────────────────────────────────

        /// <summary>
        /// Elimina permanentemente un servicio del Service Control Manager mediante
        /// P/Invoke a <c>advapi32.dll</c>.
        /// <para>
        /// Si el servicio está en ejecución se detiene primero.
        /// La eliminación física ocurre cuando todos los handles abiertos al
        /// servicio se cierran y el servicio está detenido.
        /// </para>
        /// </summary>
        /// <param name="serviceName">Nombre interno del servicio a eliminar.</param>
        /// <exception cref="InvalidOperationException">
        /// Si no se puede abrir el SCM, abrir el servicio o ejecutar DeleteService.
        /// El mensaje incluye el código de error Win32.
        /// </exception>
        internal static void Delete(string serviceName)
        {
            // 1. Detener el servicio si sigue corriendo
            using (var sc = new ServiceController(serviceName))
            {
                if (sc.Status == ServiceControllerStatus.Running)
                {
                    sc.Stop();
                    sc.WaitForStatus(ServiceControllerStatus.Stopped, StateChangeTimeout);
                }
            }

            // 2. Abrir el SCM con acceso total
            IntPtr hSCM = NativeMethods.OpenSCManager(null, null, NativeMethods.SC_MANAGER_ALL_ACCESS);
            if (hSCM == IntPtr.Zero)
                throw new InvalidOperationException(
                    $"No se pudo abrir el Service Control Manager. " +
                    $"Error Win32: {Marshal.GetLastWin32Error()}");
            try
            {
                IntPtr hSvc = NativeMethods.OpenService(
                    hSCM, serviceName,
                    NativeMethods.SERVICE_ALL_ACCESS | NativeMethods.SERVICE_DELETE);

                if (hSvc == IntPtr.Zero)
                    throw new InvalidOperationException(
                        $"No se pudo abrir el servicio '{serviceName}'. " +
                        $"Error Win32: {Marshal.GetLastWin32Error()}");
                try
                {
                    if (!NativeMethods.DeleteService(hSvc))
                        throw new InvalidOperationException(
                            $"DeleteService falló para '{serviceName}'. " +
                            $"Error Win32: {Marshal.GetLastWin32Error()}");
                }
                finally { NativeMethods.CloseServiceHandle(hSvc); }
            }
            finally { NativeMethods.CloseServiceHandle(hSCM); }
        }

        // ── Cambio de configuración ───────────────────────────────────────────

        /// <summary>
        /// Cambia el tipo de inicio de un servicio mediante
        /// <c>ChangeServiceConfig</c> de <c>advapi32.dll</c>.
        /// </summary>
        /// <param name="serviceName">Nombre interno del servicio.</param>
        /// <param name="startType">
        /// Nuevo tipo de inicio. Usa las constantes <c>NativeMethods.SERVICE_*_START</c>
        /// o <c>NativeMethods.SERVICE_DISABLED</c>.
        /// </param>
        /// <exception cref="InvalidOperationException">Si la operación falla.</exception>
        internal static void ChangeStartType(string serviceName, uint startType)
        {
            IntPtr hSCM = NativeMethods.OpenSCManager(null, null, NativeMethods.SC_MANAGER_ALL_ACCESS);
            if (hSCM == IntPtr.Zero)
                throw new InvalidOperationException(
                    $"No se pudo abrir el SCM. Error Win32: {Marshal.GetLastWin32Error()}");
            try
            {
                IntPtr hSvc = NativeMethods.OpenService(
                    hSCM, serviceName,
                    NativeMethods.SERVICE_ALL_ACCESS | NativeMethods.SERVICE_CHANGE_CONFIG);

                if (hSvc == IntPtr.Zero)
                    throw new InvalidOperationException(
                        $"No se pudo abrir '{serviceName}'. Error Win32: {Marshal.GetLastWin32Error()}");
                try
                {
                    bool ok = NativeMethods.ChangeServiceConfig(
                        hSvc,
                        NativeMethods.SERVICE_NO_CHANGE,   // dwServiceType
                        startType,                          // dwStartType  ← cambia
                        NativeMethods.SERVICE_NO_CHANGE,   // dwErrorControl
                        null, null, IntPtr.Zero,            // binaryPath, loadGroup, tagId
                        null, null, null, null);            // deps, account, password, displayName

                    if (!ok)
                        throw new InvalidOperationException(
                            $"ChangeServiceConfig falló para '{serviceName}'. " +
                            $"Error Win32: {Marshal.GetLastWin32Error()}");
                }
                finally { NativeMethods.CloseServiceHandle(hSvc); }
            }
            finally { NativeMethods.CloseServiceHandle(hSCM); }
        }

        /// <summary>
        /// Cambia la cuenta de inicio de sesión de un servicio.
        /// <para>
        /// Pasar <c>"LocalSystem"</c> o cadena vacía como <paramref name="account"/>
        /// para restaurar la cuenta del sistema local.
        /// </para>
        /// </summary>
        /// <param name="serviceName">Nombre interno del servicio.</param>
        /// <param name="account">
        /// Cuenta de Windows, p.ej. <c>"NT AUTHORITY\NetworkService"</c>,
        /// <c>"LocalSystem"</c> o <c>".\MiUsuario"</c>.
        /// </param>
        /// <param name="password">Contraseña de la cuenta; ignorada para cuentas virtuales.</param>
        /// <exception cref="InvalidOperationException">Si la operación falla.</exception>
        internal static void ChangeLogonAccount(string serviceName, string account, string password)
        {
            // La API acepta null/"LocalSystem" como cuenta del sistema local sin contraseña.
            string? accountArg  = string.IsNullOrWhiteSpace(account) ? null : account;
            string? passwordArg = string.IsNullOrWhiteSpace(account) ? null : password;

            IntPtr hSCM = NativeMethods.OpenSCManager(null, null, NativeMethods.SC_MANAGER_ALL_ACCESS);
            if (hSCM == IntPtr.Zero)
                throw new InvalidOperationException(
                    $"No se pudo abrir el SCM. Error Win32: {Marshal.GetLastWin32Error()}");
            try
            {
                IntPtr hSvc = NativeMethods.OpenService(
                    hSCM, serviceName,
                    NativeMethods.SERVICE_ALL_ACCESS | NativeMethods.SERVICE_CHANGE_CONFIG);

                if (hSvc == IntPtr.Zero)
                    throw new InvalidOperationException(
                        $"No se pudo abrir '{serviceName}'. Error Win32: {Marshal.GetLastWin32Error()}");
                try
                {
                    bool ok = NativeMethods.ChangeServiceConfig(
                        hSvc,
                        NativeMethods.SERVICE_NO_CHANGE,   // dwServiceType
                        NativeMethods.SERVICE_NO_CHANGE,   // dwStartType
                        NativeMethods.SERVICE_NO_CHANGE,   // dwErrorControl
                        null, null, IntPtr.Zero,            // binaryPath, loadGroup, tagId
                        null,                               // deps
                        accountArg,                         // lpServiceStartName ← cambia
                        passwordArg,                        // lpPassword          ← cambia
                        null);                              // displayName

                    if (!ok)
                        throw new InvalidOperationException(
                            $"ChangeServiceConfig (cuenta) falló para '{serviceName}'. " +
                            $"Error Win32: {Marshal.GetLastWin32Error()}");
                }
                finally { NativeMethods.CloseServiceHandle(hSvc); }
            }
            finally { NativeMethods.CloseServiceHandle(hSCM); }
        }
    }
}
