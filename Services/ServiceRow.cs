// =============================================================================
// ManageServicesGui — Services/ServiceRow.cs
//
// Responsabilidad única: definir el modelo de datos de un servicio de Windows.
//   • Es inmutable (record): no tiene setters ni métodos que alteren su estado.
//   • No conoce la UI, el Registro ni el SCM.
//   • Si necesitas más propiedades, agrégalas aquí; el resto del código las
//     verá automáticamente sin cambios adicionales.
// =============================================================================

using System.ServiceProcess;

namespace ManageServicesGui.Services
{
    /// <summary>
    /// Modelo inmutable que representa un servicio de Windows tal como fue leído
    /// del SCM y del Registro en un momento dado.
    /// Al ser un <c>record</c> es inmutable por diseño: si el estado del servicio
    /// cambia se crea una instancia nueva en la siguiente recarga.
    /// </summary>
    internal sealed record ServiceRow(
        /// <summary>Nombre interno del servicio (clave en el SCM).</summary>
        string Name,
        /// <summary>Nombre legible para mostrar al usuario.</summary>
        string DisplayName,
        /// <summary>Estado traducido al español para mostrar en la UI.</summary>
        string Status,
        /// <summary>Tipo de inicio: Automático, Manual, Deshabilitado…</summary>
        string StartType,
        /// <summary>Cuenta de Windows bajo la que se ejecuta el servicio.</summary>
        string LogonAs,
        /// <summary>Descripción del servicio según el Registro.</summary>
        string Description,
        /// <summary>Ruta al ejecutable o driver (valor ImagePath del Registro).</summary>
        string ImagePath,
        /// <summary>PID del proceso host; 0 si el servicio no está corriendo.</summary>
        int Pid,
        /// <summary>Servicios de los que <b>depende</b> este servicio, separados por coma.</summary>
        string Dependencies,
        /// <summary>
        /// Servicios que <b>dependen de</b> este servicio (relación inversa), separados por coma.
        /// Por ejemplo: si «Workstation» depende de «LanmanWorkstation», entonces
        /// en la fila de «LanmanWorkstation» este campo mostrará «Workstation».
        /// </summary>
        string DependentServices,
        /// <summary>
        /// Valor DWORD raw del Registro (0=Arranque, 1=Sistema, 2=Automático,
        /// 3=Manual, 4=Deshabilitado). Necesario para pre-seleccionar el valor
        /// correcto en el diálogo de edición del tipo de inicio.
        /// </summary>
        int RawStartType,
        /// <summary>
        /// <c>true</c> si el servicio soporta la operación de pausa/reanudación.
        /// Leído de <see cref="ServiceController.CanPauseAndContinue"/>.
        /// </summary>
        bool CanPauseAndContinue,
        /// <summary>
        /// Estado original del enum — se conserva para comparaciones internas
        /// sin depender del string traducido.
        /// </summary>
        ServiceControllerStatus RawStatus);
}
