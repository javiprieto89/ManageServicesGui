// =============================================================================
// ManageServicesGui — Helpers/AdminHelper.cs
//
// Responsabilidad única: determinar el nivel de privilegios del proceso actual.
//   • Encapsula la verificación de membresía en el grupo Administrators.
//   • No conoce la UI ni los servicios.
//   • Se consulta una sola vez al arrancar el formulario y el resultado se
//     cachea en Main._isAdmin para evitar llamadas repetidas.
// =============================================================================

using System.Security.Principal;

namespace ManageServicesGui.Helpers
{
    /// <summary>
    /// Utilidades para verificar los privilegios del proceso actual en Windows.
    /// </summary>
    internal static class AdminHelper
    {
        /// <summary>
        /// Determina si el proceso actual se está ejecutando con privilegios de
        /// Administrador de Windows.
        /// <para>
        /// Usa <see cref="WindowsIdentity"/> y <see cref="WindowsPrincipal"/> para
        /// verificar la membresía en el grupo <c>BUILTIN\Administrators</c> sin
        /// necesidad de llamadas nativas adicionales.
        /// </para>
        /// </summary>
        /// <returns>
        /// <c>true</c> si el proceso tiene privilegios elevados; <c>false</c> en caso contrario.
        /// </returns>
        internal static bool IsRunningAsAdministrator()
        {
            using var identity = WindowsIdentity.GetCurrent();
            var principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }
    }
}
