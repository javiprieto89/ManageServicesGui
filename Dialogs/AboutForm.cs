// =============================================================================
// ManageServicesGui — Dialogs/AboutForm.cs
//
// Responsabilidad única: mostrar información sobre la aplicación.
//   • Lee la versión del ensamblado en tiempo de ejecución.
//   • No conoce los servicios ni el SCM.
// =============================================================================

using System.Reflection;

namespace ManageServicesGui.Dialogs
{
    /// <summary>
    /// Diálogo modal "Acerca de" que muestra el nombre, versión y descripción
    /// de la aplicación.
    /// </summary>
    internal partial class AboutForm : Form
    {
        /// <summary>Inicializa el diálogo y rellena los campos de versión.</summary>
        internal AboutForm()
        {
            InitializeComponent();

            // Leer versión del ensamblado
            var asm     = Assembly.GetExecutingAssembly();
            var version = asm.GetName().Version;
            lblVersion.Text = $"Versión {version?.Major}.{version?.Minor}.{version?.Build}";
        }
    }
}
