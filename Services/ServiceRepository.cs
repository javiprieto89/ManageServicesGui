// =============================================================================
// ManageServicesGui — Services/ServiceRepository.cs
//
// Responsabilidad única: LEER información de servicios de Windows.
//   • Enumera todos los servicios del SCM con ServiceController.GetServices().
//   • Complementa los datos con lecturas del Registro de Windows para las
//     propiedades que ServiceController no expone: StartType, LogonAs,
//     ImagePath, PID y Description.
//   • NO modifica el estado de ningún servicio (solo lectura).
//   • NO conoce la UI; devuelve List<ServiceRow> planos.
//   • Todos sus métodos son bloqueantes: deben ejecutarse en Task.Run().
// =============================================================================

using Microsoft.Win32;
using System.ServiceProcess;

namespace ManageServicesGui.Services
{
    /// <summary>
    /// Responsable exclusivamente de <b>leer</b> información sobre los servicios
    /// de Windows desde el SCM y el Registro.
    /// No realiza ninguna modificación de estado ni operación de escritura.
    /// </summary>
    internal static class ServiceRepository
    {
        /// <summary>
        /// Enumera todos los servicios no-driver del equipo local y devuelve sus
        /// propiedades combinadas (SCM + Registro).
        /// </summary>
        /// <remarks>
        /// Este método es bloqueante (I/O de Registro y enumeración del SCM).
        /// Debe ejecutarse en un hilo de trabajo, nunca en el hilo de UI.
        /// Los servicios inaccesibles se omiten silenciosamente.
        /// </remarks>
        /// <returns>
        /// Lista de <see cref="ServiceRow"/> ordenada alfabéticamente por
        /// <see cref="ServiceRow.DisplayName"/>.
        /// </returns>
        internal static List<ServiceRow> GetAll()
        {
            var result = new List<ServiceRow>();

            foreach (var sc in ServiceController.GetServices())
            {
                try
                {
                    result.Add(new ServiceRow(
                        Name:               sc.ServiceName,
                        DisplayName:        sc.DisplayName,
                        Status:             TranslateStatus(sc.Status),
                        StartType:          GetStartType(sc.ServiceName),
                        LogonAs:            GetLogonAs(sc.ServiceName),
                        Description:        GetDescription(sc.ServiceName),
                        ImagePath:          GetImagePath(sc.ServiceName),
                        Pid:                GetPid(sc.ServiceName),
                        Dependencies:       GetDependencies(sc),
                        DependentServices:  GetDependentServices(sc),
                        RawStartType:       GetRawStartType(sc.ServiceName),
                        CanPauseAndContinue: sc.CanPauseAndContinue,
                        RawStatus:          sc.Status));
                }
                catch
                {
                    // Servicio inaccesible (privilegios insuficientes o estado
                    // inconsistente); se omite para no interrumpir la enumeración.
                }
                finally
                {
                    sc.Dispose();
                }
            }

            return [.. result.OrderBy(r => r.DisplayName)];
        }

        // ── Lectura del Registro ──────────────────────────────────────────────
        // ServiceController no expone StartType, LogonAs, ImagePath ni PID.
        // Todos se leen desde HKLM\SYSTEM\CurrentControlSet\Services\<nombre>.

        /// <summary>
        /// Obtiene el tipo de inicio del servicio como texto en español.
        /// Valores posibles del DWORD "Start": 0=Arranque, 1=Sistema,
        /// 2=Automático, 3=Manual, 4=Deshabilitado.
        /// </summary>
        private static string GetStartType(string name)
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(
                    $@"SYSTEM\CurrentControlSet\Services\{name}");
                if (key == null) return "Desconocido";

                return (int)(key.GetValue("Start") ?? -1) switch
                {
                    0 => "Arranque",
                    1 => "Sistema",
                    2 => "Automático",
                    3 => "Manual",
                    4 => "Deshabilitado",
                    _ => "Desconocido"
                };
            }
            catch { return "Desconocido"; }
        }

        /// <summary>
        /// Obtiene el valor DWORD raw del tipo de inicio del Registro.
        /// Devuelve -1 si no se puede leer.
        /// Se usa para pre-seleccionar el valor en el diálogo de edición.
        /// </summary>
        internal static int GetRawStartType(string name)
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(
                    $@"SYSTEM\CurrentControlSet\Services\{name}");
                return (int)(key?.GetValue("Start") ?? -1);
            }
            catch { return -1; }
        }

        /// <summary>
        /// Obtiene la cuenta de inicio de sesión del servicio
        /// (valor "ObjectName"; p. ej. "LocalSystem" o "NT AUTHORITY\NetworkService").
        /// </summary>
        private static string GetLogonAs(string name)
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(
                    $@"SYSTEM\CurrentControlSet\Services\{name}");
                return (key?.GetValue("ObjectName") as string) ?? "Desconocido";
            }
            catch { return "Desconocido"; }
        }

        /// <summary>
        /// Obtiene la descripción del servicio (valor "Description").
        /// Puede ser una cadena directa o una referencia a recurso
        /// del tipo "@%SystemRoot%\system32\foo.dll,-123".
        /// </summary>
        private static string GetDescription(string name)
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(
                    $@"SYSTEM\CurrentControlSet\Services\{name}");
                return (key?.GetValue("Description") as string) ?? "";
            }
            catch { return ""; }
        }

        /// <summary>
        /// Obtiene la ruta al ejecutable o driver del servicio (valor "ImagePath").
        /// Puede contener variables de entorno (%SystemRoot%) y argumentos de línea de comandos.
        /// </summary>
        private static string GetImagePath(string name)
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(
                    $@"SYSTEM\CurrentControlSet\Services\{name}");
                return (key?.GetValue("ImagePath") as string) ?? "";
            }
            catch { return ""; }
        }

        /// <summary>
        /// Intenta obtener el PID del proceso host desde el Registro.
        /// Solo está disponible en servicios en ejecución y no siempre es confiable.
        /// Devuelve 0 si no está disponible.
        /// </summary>
        private static int GetPid(string name)
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(
                    $@"SYSTEM\CurrentControlSet\Services\{name}");
                return (int)(key?.GetValue("ProcessId") ?? 0);
            }
            catch { return 0; }
        }

        /// <summary>
        /// Devuelve los nombres de display de los servicios de los que <b>depende</b>
        /// este servicio, separados por coma.
        /// <para>
        /// Ejemplo: si «Workstation» depende de «LanmanWorkstation», en la fila de
        /// «Workstation» este campo mostrará «LanmanWorkstation».
        /// </para>
        /// </summary>
        private static string GetDependencies(ServiceController sc)
        {
            try
            {
                return string.Join(", ", sc.ServicesDependedOn.Select(d => d.DisplayName));
            }
            catch { return ""; }
        }

        /// <summary>
        /// Devuelve los nombres de display de los servicios que <b>dependen de</b>
        /// este servicio (relación inversa), separados por coma.
        /// <para>
        /// Ejemplo: si «Workstation» depende de «LanmanWorkstation», en la fila de
        /// «LanmanWorkstation» este campo mostrará «Workstation».
        /// </para>
        /// </summary>
        private static string GetDependentServices(ServiceController sc)
        {
            try
            {
                return string.Join(", ", sc.DependentServices.Select(d => d.DisplayName));
            }
            catch { return ""; }
        }

        /// <summary>
        /// Traduce <see cref="ServiceControllerStatus"/> a texto en español
        /// para mostrar en la interfaz.
        /// </summary>
        internal static string TranslateStatus(ServiceControllerStatus s) => s switch
        {
            ServiceControllerStatus.Running         => "En ejecución",
            ServiceControllerStatus.Stopped         => "Detenido",
            ServiceControllerStatus.Paused          => "En pausa",
            ServiceControllerStatus.StartPending    => "Iniciando…",
            ServiceControllerStatus.StopPending     => "Deteniéndose…",
            ServiceControllerStatus.PausePending    => "Pausando…",
            ServiceControllerStatus.ContinuePending => "Reanudando…",
            _                                       => s.ToString()
        };
    }
}
