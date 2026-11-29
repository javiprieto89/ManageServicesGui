// =============================================================================
// ManageServicesGui — Services/NativeMethods.cs
//
// Responsabilidad única: centralizar todas las declaraciones P/Invoke y las
// constantes Win32 necesarias para interactuar con el SCM de Windows.
//
//   • No contiene lógica de negocio.
//   • No conoce la UI ni el modelo de datos.
//   • Si necesitas agregar otra llamada a advapi32.dll (o similar), hazlo aquí.
//   • El resto del código no necesita atributos [LibraryImport] ni constantes Win32.
//
// Nota: se usa [LibraryImport] (SYSLIB1054) en lugar de [DllImport] porque
// genera el código de marshalling en tiempo de compilación (source generator),
// lo que es más eficiente y compatible con Native AOT.
//
// Referencias:
//   https://learn.microsoft.com/windows/win32/api/winsvc/
//   https://learn.microsoft.com/dotnet/standard/native-interop/pinvoke-source-generation
// =============================================================================

using System.Runtime.InteropServices;

namespace ManageServicesGui.Services
{
    /// <summary>
    /// Declaraciones P/Invoke para las funciones del Service Control Manager (SCM)
    /// en <c>advapi32.dll</c> que la API administrada de .NET no expone.
    /// <para>
    /// Se concentran aquí para que el resto del código no necesite atributos
    /// <c>[LibraryImport]</c> ni conocer detalles de la interoperabilidad nativa.
    /// </para>
    /// </summary>
    internal static partial class NativeMethods
    {
        // ── Funciones nativas ─────────────────────────────────────────────────

        /// <summary>
        /// Abre una conexión con el Service Control Manager (SCM) del equipo local.
        /// </summary>
        /// <param name="machineName">Nombre del equipo remoto; <c>null</c> = equipo local.</param>
        /// <param name="databaseName">Base de datos del SCM; <c>null</c> = predeterminada (<c>SERVICES_ACTIVE_DATABASE</c>).</param>
        /// <param name="dwAccess">Máscara de acceso requerida.</param>
        /// <returns>Handle al SCM, o <see cref="IntPtr.Zero"/> en caso de error.</returns>
        [LibraryImport("advapi32.dll", EntryPoint = "OpenSCManagerW",
            SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
        internal static partial IntPtr OpenSCManager(
            string? machineName,
            string? databaseName,
            uint dwAccess);

        /// <summary>
        /// Abre un handle a un servicio registrado en el SCM.
        /// </summary>
        /// <param name="hSCManager">Handle al SCM obtenido con <see cref="OpenSCManager"/>.</param>
        /// <param name="lpServiceName">Nombre interno del servicio (ServiceName, no DisplayName).</param>
        /// <param name="dwDesiredAccess">Acceso requerido sobre el servicio.</param>
        /// <returns>Handle al servicio, o <see cref="IntPtr.Zero"/> en caso de error.</returns>
        [LibraryImport("advapi32.dll", EntryPoint = "OpenServiceW",
            SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
        internal static partial IntPtr OpenService(
            IntPtr hSCManager,
            string lpServiceName,
            uint dwDesiredAccess);

        /// <summary>
        /// Marca el servicio para eliminación permanente.
        /// La eliminación física se produce cuando todos los handles al servicio se
        /// cierran y el servicio está detenido.
        /// </summary>
        /// <param name="hService">Handle al servicio abierto con <see cref="OpenService"/>.</param>
        /// <returns><c>true</c> si la operación fue exitosa.</returns>
        [LibraryImport("advapi32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static partial bool DeleteService(IntPtr hService);

        /// <summary>
        /// Cierra un handle al SCM o a un servicio.
        /// Debe llamarse siempre en bloques <c>finally</c> para evitar fugas de recursos.
        /// </summary>
        /// <param name="hSCObject">Handle a cerrar.</param>
        /// <returns><c>true</c> si el cierre fue exitoso.</returns>
        [LibraryImport("advapi32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static partial bool CloseServiceHandle(IntPtr hSCObject);

        // ── Máscaras de acceso (de <winsvc.h>) ───────────────────────────────

        /// <summary>
        /// Modifica la configuración de un servicio registrado en el SCM.
        /// Pasa <see cref="SERVICE_NO_CHANGE"/> (<c>0xFFFFFFFF</c>) en cada parámetro
        /// que no se desee modificar, y <c>null</c> en los parámetros de cadena.
        /// </summary>
        /// <param name="hService">Handle al servicio abierto con <see cref="SERVICE_CHANGE_CONFIG"/>.</param>
        /// <param name="dwServiceType">Tipo de servicio; <see cref="SERVICE_NO_CHANGE"/> para no cambiar.</param>
        /// <param name="dwStartType">Tipo de inicio; usa las constantes <c>SERVICE_*_START</c> o <see cref="SERVICE_NO_CHANGE"/>.</param>
        /// <param name="dwErrorControl">Control de errores; <see cref="SERVICE_NO_CHANGE"/> para no cambiar.</param>
        /// <param name="lpBinaryPathName">Ruta al ejecutable; <c>null</c> para no cambiar.</param>
        /// <param name="lpLoadOrderGroup">Grupo de orden de carga; <c>null</c> para no cambiar.</param>
        /// <param name="lpdwTagId">Puntero al tag; <see cref="IntPtr.Zero"/> para no cambiar.</param>
        /// <param name="lpDependencies">Lista de dependencias terminada en doble-null; <c>null</c> para no cambiar.</param>
        /// <param name="lpServiceStartName">Cuenta de inicio de sesión; <c>null</c> para no cambiar.</param>
        /// <param name="lpPassword">Contraseña de la cuenta; <c>null</c> para no cambiar.</param>
        /// <param name="lpDisplayName">Nombre para mostrar; <c>null</c> para no cambiar.</param>
        /// <returns><c>true</c> si la operación fue exitosa.</returns>
        [LibraryImport("advapi32.dll", EntryPoint = "ChangeServiceConfigW",
            SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static partial bool ChangeServiceConfig(
            IntPtr  hService,
            uint    dwServiceType,
            uint    dwStartType,
            uint    dwErrorControl,
            string? lpBinaryPathName,
            string? lpLoadOrderGroup,
            IntPtr  lpdwTagId,
            string? lpDependencies,
            string? lpServiceStartName,
            string? lpPassword,
            string? lpDisplayName);

        // ── Máscaras de acceso (de <winsvc.h>) ───────────────────────────────

        /// <summary>Acceso completo al SCM. Necesario para abrir y eliminar servicios.</summary>
        internal const uint SC_MANAGER_ALL_ACCESS = 0xF003F;

        /// <summary>Acceso completo a un servicio individual.</summary>
        internal const uint SERVICE_ALL_ACCESS = 0xF01FF;

        /// <summary>Derecho para llamar a <see cref="DeleteService"/>.</summary>
        internal const uint SERVICE_DELETE = 0x10000;

        /// <summary>
        /// Derecho para llamar a <see cref="ChangeServiceConfig"/>.
        /// Se combina con <see cref="SERVICE_ALL_ACCESS"/> o se usa solo cuando
        /// la única operación es cambiar la configuración.
        /// </summary>
        internal const uint SERVICE_CHANGE_CONFIG = 0x0002;

        // ── Centinela ─────────────────────────────────────────────────────────

        /// <summary>
        /// Valor centinela: indica a <see cref="ChangeServiceConfig"/> que no cambie
        /// ese parámetro. Se pasa en todos los parámetros DWORD que no se deseen modificar.
        /// </summary>
        internal const uint SERVICE_NO_CHANGE = 0xFFFFFFFF;

        // ── Constantes de tipo de inicio (valor DWORD "Start" en el Registro) ─

        /// <summary>Tipo de inicio: el gestor de arranque carga el driver. Solo drivers.</summary>
        internal const uint SERVICE_BOOT_START   = 0x00000000;
        /// <summary>Tipo de inicio: lo carga el kernel durante el arranque. Solo drivers.</summary>
        internal const uint SERVICE_SYSTEM_START  = 0x00000001;
        /// <summary>Tipo de inicio: Automático — el SCM lo inicia al arrancar Windows.</summary>
        internal const uint SERVICE_AUTO_START    = 0x00000002;
        /// <summary>Tipo de inicio: Manual — se inicia bajo demanda.</summary>
        internal const uint SERVICE_DEMAND_START  = 0x00000003;
        /// <summary>Tipo de inicio: Deshabilitado — no se puede iniciar.</summary>
        internal const uint SERVICE_DISABLED      = 0x00000004;
    }
}
