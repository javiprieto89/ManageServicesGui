// =============================================================================
// ManageServicesGui — Dialogs/HelpForm.cs
//
// Responsabilidad única: mostrar ayuda básica de uso de la aplicación.
//   • Solo UI informativa, sin lógica de negocio.
// =============================================================================

namespace ManageServicesGui.Dialogs
{
    /// <summary>
    /// Diálogo de ayuda rápida con atajos de teclado y guía de uso.
    /// Se abre con F1 o el botón "Ayuda" de la barra de herramientas.
    /// </summary>
    internal partial class HelpForm : Form
    {
        /// <summary>Inicializa el diálogo de ayuda.</summary>
        internal HelpForm() => InitializeComponent();
    }
}
