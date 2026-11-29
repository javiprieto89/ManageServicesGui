// =============================================================================
// ManageServicesGui — Dialogs/EditServiceForm.cs
//
// Responsabilidad única: recolectar los nuevos valores de configuración
// (tipo de inicio y/o cuenta de inicio de sesión) y exponerlos al llamador.
//   • No realiza ninguna llamada al SCM — eso lo hace ServiceManager.
//   • El modo (StartTypeOnly / LogonOnly / Both) controla qué campos se muestran.
// =============================================================================

using ManageServicesGui.Services;

namespace ManageServicesGui.Dialogs
{
    /// <summary>
    /// Modo de edición del diálogo.
    /// </summary>
    internal enum EditMode
    {
        /// <summary>Solo permite cambiar el tipo de inicio.</summary>
        StartTypeOnly,
        /// <summary>Solo permite cambiar la cuenta de inicio de sesión.</summary>
        LogonOnly,
        /// <summary>Permite cambiar ambos a la vez.</summary>
        Both
    }

    /// <summary>
    /// Diálogo para editar la configuración de un servicio de Windows:
    /// tipo de inicio y/o cuenta de inicio de sesión.
    /// <para>
    /// Uso típico:
    /// <code>
    /// using var dlg = new EditServiceForm(row, EditMode.StartTypeOnly);
    /// if (dlg.ShowDialog(this) == DialogResult.OK)
    ///     await Task.Run(() => ServiceManager.ChangeStartType(row.Name, dlg.SelectedStartType));
    /// </code>
    /// </para>
    /// </summary>
    internal partial class EditServiceForm : Form
    {
        // ── Resultado expuesto al llamador ────────────────────────────────────

        /// <summary>
        /// Nuevo tipo de inicio seleccionado, como constante Win32
        /// (<see cref="NativeMethods.SERVICE_AUTO_START"/>, etc.).
        /// Solo válido si <see cref="DialogResult"/> es <see cref="DialogResult.OK"/>
        /// y el modo incluye edición de tipo de inicio.
        /// </summary>
        internal uint SelectedStartType { get; private set; }

        /// <summary>
        /// Nueva cuenta de inicio de sesión ingresada.
        /// Solo válida si el modo incluye edición de cuenta.
        /// </summary>
        internal string NewLogonAccount { get; private set; } = "";

        /// <summary>
        /// Nueva contraseña ingresada (puede ser vacía para cuentas del sistema).
        /// </summary>
        internal string NewPassword { get; private set; } = "";

        // ── Mapeo índice del combo → constante Win32 ─────────────────────────
        // Índice 0=Automático(2), 1=Manual(3), 2=Deshabilitado(4)
        // Los valores Arranque(0) y Sistema(1) son solo para drivers y no se ofrecen.
        private static readonly uint[] StartTypeMap = [
            NativeMethods.SERVICE_AUTO_START,
            NativeMethods.SERVICE_DEMAND_START,
            NativeMethods.SERVICE_DISABLED
        ];

        // ── Constructor ───────────────────────────────────────────────────────

        /// <summary>
        /// Crea el diálogo con los valores actuales del servicio pre-cargados.
        /// </summary>
        /// <param name="row">Fila del servicio cuyos valores se van a editar.</param>
        /// <param name="mode">Qué campos mostrar.</param>
        internal EditServiceForm(ServiceRow row, EditMode mode)
        {
            InitializeComponent();

            Text = $"Editar servicio — {row.DisplayName}";
            lblServiceName.Text = $"{row.DisplayName}  ({row.Name})";

            // Ocultar secciones según el modo
            grpStartType.Visible = mode is EditMode.StartTypeOnly or EditMode.Both;
            grpLogon.Visible     = mode is EditMode.LogonOnly or EditMode.Both;

            // Pre-seleccionar tipo de inicio actual
            cboStartType.SelectedIndex = row.RawStartType switch
            {
                2 => 0,  // Automático
                3 => 1,  // Manual
                4 => 2,  // Deshabilitado
                _ => 1   // Manual por defecto para valores desconocidos
            };

            // Pre-cargar cuenta actual
            txtLogonAccount.Text = row.LogonAs.Contains("Desconocido", StringComparison.OrdinalIgnoreCase)
                                   ? "" : row.LogonAs;

            // Ajustar altura del formulario si solo se muestra un grupo
            if (mode == EditMode.StartTypeOnly)
                ClientSize = new Size(ClientSize.Width, grpStartType.Bottom + 60);
            else if (mode == EditMode.LogonOnly)
            {
                grpLogon.Top = grpStartType.Top;
                ClientSize   = new Size(ClientSize.Width, grpLogon.Bottom + 60);
            }
        }

        // ── Evento btnApply ───────────────────────────────────────────────────

        private void BtnApply_Click(object sender, EventArgs e)
        {
            // Leer tipo de inicio seleccionado
            int idx = cboStartType.SelectedIndex;
            SelectedStartType = idx >= 0 && idx < StartTypeMap.Length
                                ? StartTypeMap[idx]
                                : NativeMethods.SERVICE_DEMAND_START;

            // Leer cuenta y contraseña
            NewLogonAccount = txtLogonAccount.Text.Trim();
            NewPassword     = txtPassword.Text;

            // Validar contraseña si se ingresó una cuenta
            if (grpLogon.Visible &&
                !string.IsNullOrEmpty(NewLogonAccount) &&
                txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show(
                    "Las contraseñas no coinciden. Por favor verifique.",
                    "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
