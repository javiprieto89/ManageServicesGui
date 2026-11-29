// =============================================================================
// ManageServicesGui — main.cs
//
// Responsabilidad única: coordinar la interfaz de usuario.
//   • Conectar eventos de controles a acciones.
//   • Delegar la lectura de servicios a ServiceRepository.
//   • Delegar las operaciones de control/eliminación a ServiceManager.
//   • Actualizar el ListView, el panel de detalle y la barra de estado.
//
// Lo que NO hace este archivo:
//   • Leer el Registro ni el SCM directamente → ServiceRepository
//   • Llamar a P/Invoke ni a ServiceController → ServiceManager / NativeMethods
//   • Crear bitmaps ni verificar privilegios → BitmapHelper / AdminHelper
// =============================================================================

using ManageServicesGui.Dialogs;
using ManageServicesGui.Helpers;
using ManageServicesGui.Services;
using System.Diagnostics;
using System.ServiceProcess;

namespace ManageServicesGui
{
    /// <summary>
    /// Formulario principal de la aplicación.
    /// Orquesta la interfaz de usuario: delega toda la lógica de negocio a las
    /// clases de las carpetas <c>Services/</c> y <c>Helpers/</c>.
    /// </summary>
    public partial class Main : Form
    {
        // ── Estado del formulario ─────────────────────────────────────────────

        /// <summary>Lista completa de servicios cargados en la última actualización.</summary>
        private List<ServiceRow> _allServices = [];

        /// <summary><c>true</c> si el proceso corre como Administrador de Windows.</summary>
        private readonly bool _isAdmin;

        /// <summary>Bandera de reentrada para evitar cargas simultáneas.</summary>
        private bool _loading;

        /// <summary>Índice de la columna actualmente ordenada (-1 = ninguna).</summary>
        private int _sortColumn = -1;

        /// <summary>Dirección de la ordenación activa.</summary>
        private SortOrder _sortOrder = SortOrder.None;

        // ── Servicios críticos del sistema (filtro orientativo) ───────────────────
        // Lista representativa de servicios esenciales de Windows.
        private static readonly HashSet<string> CriticalServices = new(StringComparer.OrdinalIgnoreCase)
        {
            "wininit", "winlogon", "csrss", "smss", "lsass", "lsm", "services",
            "svchost", "rpcss", "rpceptmapper", "dcomlaunch", "nsi", "nfr",
            "plugplay", "power", "profsvcs", "schedule", "seclogon",
            "spooler", "themes", "uxsms", "winmgmt", "wuauserv", "cryptsvc",
            "eventlog", "lanmanworkstation", "lanmanserver", "netlogon",
            "samss", "ntds", "kdc", "netman", "dhcp", "dnscache",
            "bits", "trustedinstaller", "tiledatamodelsvc", "camsvc",
            "fontsvc", "gpsvc", "iphlpsvc", "mpsdrv", "mpssvc",
            "wscsvc", "wdnissvc", "wdf01000", "defragsvc"
        };

        // ── Palabras clave de servicios de terceros conocidos ─────────────────
        private static readonly string[] ThirdPartyKeywords =
        [
            "brave", "bravem", "braveelevation",
            "anydesk",
            "adobe", "adobearm", "armsvc",
            "dropbox",
            "steam",
            "discord",
            "zoom",
            "slack",
            "teams",
            "spotify",
            "googledrive", "googlechrome", "googleupdate",
            "onedrive",
            "nvidia", "nvidiagpu",
            "amd", "amdcrash",
            "intel",
            "apple", "bonjour", "mobiledevice",
            "itunes",
            "skype",
            "vlc",
            "7zip",
            "winrar",
            "malwarebytes",
            "avast", "avg", "avira", "bitdefender", "kaspersky", "mcafee", "norton",
            "teamviewer",
            "logmein",
            "vmware", "vboxservice",
            "hyperv"
        ];

        // ── Constructor ───────────────────────────────────────────────────────

        /// <summary>
        /// Inicializa el formulario: verifica privilegios, carga los íconos de
        /// estado en el ImageList y conecta todos los eventos de la UI.
        /// </summary>
        public Main()
        {
            InitializeComponent();

            _isAdmin = AdminHelper.IsRunningAsAdministrator();

            // Íconos de color por estado
            imageList.Images.Add("running", BitmapHelper.CreateCircle(Color.LimeGreen));
            imageList.Images.Add("stopped", BitmapHelper.CreateCircle(Color.Crimson));
            imageList.Images.Add("paused",  BitmapHelper.CreateCircle(Color.Gold));
            imageList.Images.Add("other",   BitmapHelper.CreateCircle(Color.Silver));

            // Ícono de la aplicación (desde archivo en Resources/)
            try
            {
                string icoPath = Path.Combine(AppContext.BaseDirectory, "Resources", "app.ico");
                if (File.Exists(icoPath))
                    Icon = new Icon(icoPath);
            }
            catch { /* Si falla usa el ícono por defecto */ }

            // ── Eventos de la barra de herramientas ───────────────────────────
            btnRefresh.Click    += (_, _) => _ = LoadServicesAsync();
            btnStart.Click      += async (_, _) => await ExecuteServiceActionAsync(ServiceManager.Start,   "iniciar");
            btnStop.Click       += async (_, _) => await ExecuteServiceActionAsync(ServiceManager.Stop,    "detener");
            btnPause.Click      += async (_, _) => await ExecuteServiceActionAsync(ServiceManager.Pause,   "pausar");
            btnResume.Click     += async (_, _) => await ExecuteServiceActionAsync(ServiceManager.Resume,  "reanudar");
            btnRestart.Click    += async (_, _) => await ExecuteServiceActionAsync(ServiceManager.Restart, "reiniciar");
            btnDelete.Click     += async (_, _) => await DeleteSelectedServiceAsync();
            btnRunAsAdmin.Click += (_, _) => RestartAsAdmin();
            btnAbout.Click      += (_, _) => new AboutForm().ShowDialog(this);
            btnHelp.Click       += (_, _) => ShowHelp();

            // ── Menú contextual ───────────────────────────────────────────────
            ctxStart.Click          += async (_, _) => await ExecuteServiceActionAsync(ServiceManager.Start,   "iniciar");
            ctxStop.Click           += async (_, _) => await ExecuteServiceActionAsync(ServiceManager.Stop,    "detener");
            ctxPause.Click          += async (_, _) => await ExecuteServiceActionAsync(ServiceManager.Pause,   "pausar");
            ctxResume.Click         += async (_, _) => await ExecuteServiceActionAsync(ServiceManager.Resume,  "reanudar");
            ctxRestart.Click        += async (_, _) => await ExecuteServiceActionAsync(ServiceManager.Restart, "reiniciar");
            ctxDelete.Click         += async (_, _) => await DeleteSelectedServiceAsync();
            ctxAllStart.Click       += async (_, _) => await ExecuteServiceActionAsync(ServiceManager.Start,   "iniciar");
            ctxAllStop.Click        += async (_, _) => await ExecuteServiceActionAsync(ServiceManager.Stop,    "detener");
            ctxAllPause.Click       += async (_, _) => await ExecuteServiceActionAsync(ServiceManager.Pause,   "pausar");
            ctxAllResume.Click      += async (_, _) => await ExecuteServiceActionAsync(ServiceManager.Resume,  "reanudar");
            ctxAllRestart.Click     += async (_, _) => await ExecuteServiceActionAsync(ServiceManager.Restart, "reiniciar");
            ctxAllDelete.Click      += async (_, _) => await DeleteSelectedServiceAsync();
            ctxEditStartType.Click  += async (_, _) => await EditStartTypeAsync();
            ctxEditLogon.Click      += async (_, _) => await EditLogonAsync();
            ctxProperties.Click     += (_, _) => ShowProperties();

            // ── ListView ──────────────────────────────────────────────────────
            listServices.SelectedIndexChanged += OnSelectionChanged;
            listServices.DoubleClick          += (_, _) => ShowProperties();
            listServices.ColumnClick          += OnColumnClick;
            listServices.KeyDown              += OnListKeyDown;
            ctxMenu.Opening                   += OnContextMenuOpening;

            // ── Búsqueda y filtro ─────────────────────────────────────────────
            txtSearch.TextChanged             += (_, _) => ApplyFilter();
            cboFilter.SelectedIndexChanged    += (_, _) => ApplyFilter();

            // Inicializar filtro en "Todos"
            cboFilter.SelectedIndex = 0;

            // ── Carga inicial diferida ────────────────────────────────────────
            Load += async (_, _) =>
            {
                UpdateAdminBadge();
                await LoadServicesAsync();
            };
        }

        // ── Carga de servicios ────────────────────────────────────────────────

        /// <summary>
        /// Carga la lista completa de servicios de forma asíncrona.
        /// </summary>
        private async Task LoadServicesAsync()
        {
            if (_loading) return;
            _loading = true;
            SetStatus("Cargando servicios…");
            btnRefresh.Enabled = false;

            try
            {
                _allServices = await Task.Run(ServiceRepository.GetAll);
                ApplyFilter();
                SetStatus($"Listo — {_allServices.Count} servicios encontrados.");
            }
            catch (Exception ex)
            {
                SetStatus($"Error al cargar servicios: {ex.Message}");
            }
            finally
            {
                btnRefresh.Enabled = true;
                _loading = false;
            }
        }

        // ── Filtrado y renderizado ────────────────────────────────────────────

        /// <summary>
        /// Filtra <see cref="_allServices"/> combinando el texto del buscador y
        /// la categoría del combo de filtro, y repinta el ListView.
        /// </summary>
        private void ApplyFilter()
        {
            string q          = txtSearch.Text.Trim();
            int    filterIdx  = cboFilter.SelectedIndex;

            // 1. Aplicar filtro de categoría
            IEnumerable<ServiceRow> filtered = filterIdx switch
            {
                1 => _allServices.Where(IsSystemService),
                2 => _allServices.Where(IsUserService),
                3 => _allServices.Where(IsThirdPartyService),
                4 => _allServices.Where(IsCriticalService),
                5 => _allServices.Where(r => r.RawStatus == ServiceControllerStatus.Running),
                6 => _allServices.Where(r => r.RawStatus == ServiceControllerStatus.Stopped),
                _ => _allServices  // 0 = Todos
            };

            // 2. Aplicar búsqueda de texto libre
            if (!string.IsNullOrEmpty(q))
                filtered = filtered.Where(r =>
                    r.Name.Contains(q,        StringComparison.OrdinalIgnoreCase) ||
                    r.DisplayName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    r.Description.Contains(q, StringComparison.OrdinalIgnoreCase));

            var list = filtered.ToList();

            listServices.BeginUpdate();
            listServices.Items.Clear();

            foreach (var row in list)
            {
                string imgKey = row.RawStatus switch
                {
                    ServiceControllerStatus.Running => "running",
                    ServiceControllerStatus.Stopped => "stopped",
                    ServiceControllerStatus.Paused  => "paused",
                    _                               => "other"
                };

                var item = new ListViewItem(row.Name, imageList.Images.IndexOfKey(imgKey))
                {
                    Tag         = row,
                    ToolTipText =
                        $"Cuenta: {row.LogonAs}\n" +
                        $"Ejecutable: {row.ImagePath}\n" +
                        $"Descripción: {row.Description}"
                };
                item.SubItems.Add(row.DisplayName);
                item.SubItems.Add(row.Status);
                item.SubItems.Add(row.StartType);
                item.SubItems.Add(row.LogonAs);
                item.SubItems.Add(row.Description);

                if (row.RawStatus == ServiceControllerStatus.Running)
                    item.ForeColor = Color.DarkGreen;
                else if (row.RawStatus == ServiceControllerStatus.Stopped)
                    item.ForeColor = Color.DarkRed;

                listServices.Items.Add(item);
            }

            listServices.EndUpdate();
            tsslCount.Text = $"{list.Count} / {_allServices.Count} servicios";
            UpdateButtonState(null);
        }

        // ── Predicados de categoría ───────────────────────────────────────────

        private static bool IsSystemService(ServiceRow r) =>
            r.LogonAs.StartsWith("LocalSystem",         StringComparison.OrdinalIgnoreCase) ||
            r.LogonAs.StartsWith("NT AUTHORITY",        StringComparison.OrdinalIgnoreCase) ||
            r.LogonAs.StartsWith("NT SERVICE",          StringComparison.OrdinalIgnoreCase) ||
            r.LogonAs.StartsWith("SYSTEM",              StringComparison.OrdinalIgnoreCase);

        private static bool IsUserService(ServiceRow r) =>
            System.Text.RegularExpressions.Regex.IsMatch(r.Name, @"_[0-9a-fA-F]{4,6}$");

        private static bool IsThirdPartyService(ServiceRow r) =>
            ThirdPartyKeywords.Any(kw =>
                r.Name.Contains(kw,      StringComparison.OrdinalIgnoreCase) ||
                r.ImagePath.Contains(kw, StringComparison.OrdinalIgnoreCase));

        private static bool IsCriticalService(ServiceRow r) =>
            CriticalServices.Contains(r.Name);

        // ── Selección ─────────────────────────────────────────────────────────

        private void OnSelectionChanged(object? sender, EventArgs e)
        {
            var row = SelectedRow();
            UpdateButtonState(row);
            UpdateDetailPanel(row);
        }

        private ServiceRow? SelectedRow() =>
            listServices.SelectedItems.Count > 0
                ? listServices.SelectedItems[0].Tag as ServiceRow
                : null;

        /// <summary>Habilita/deshabilita botones según estado y privilegios.</summary>
        private void UpdateButtonState(ServiceRow? row)
        {
            bool has     = row != null;
            bool running = row?.RawStatus == ServiceControllerStatus.Running;
            bool stopped = row?.RawStatus == ServiceControllerStatus.Stopped;
            bool paused  = row?.RawStatus == ServiceControllerStatus.Paused;
            bool canPause = row?.CanPauseAndContinue == true;

            btnStart.Enabled   = has && stopped  && _isAdmin;
            btnStop.Enabled    = has && running   && _isAdmin;
            btnPause.Enabled   = has && running   && canPause && _isAdmin;
            btnResume.Enabled  = has && paused    && _isAdmin;
            btnRestart.Enabled = has && running   && _isAdmin;
            btnDelete.Enabled  = has              && _isAdmin;

            ctxStart.Enabled   = btnStart.Enabled;
            ctxStop.Enabled    = btnStop.Enabled;
            ctxPause.Enabled   = btnPause.Enabled;
            ctxResume.Enabled  = btnResume.Enabled;
            ctxRestart.Enabled = btnRestart.Enabled;
            ctxDelete.Enabled  = btnDelete.Enabled;

            ctxAllStart.Enabled   = btnStart.Enabled;
            ctxAllStop.Enabled    = btnStop.Enabled;
            ctxAllPause.Enabled   = btnPause.Enabled;
            ctxAllResume.Enabled  = btnResume.Enabled;
            ctxAllRestart.Enabled = btnRestart.Enabled;
            ctxAllDelete.Enabled  = btnDelete.Enabled;

            ctxEditStartType.Enabled = has && _isAdmin;
            ctxEditLogon.Enabled     = has && _isAdmin;
        }

        // ── Panel de detalle ──────────────────────────────────────────────────

        private void UpdateDetailPanel(ServiceRow? row)
        {
            if (row == null) { ClearDetail(); return; }

            lblDetailTitle.Text     = row.DisplayName;
            lblNameVal.Text         = row.Name;
            lblDisplayNameVal.Text  = row.DisplayName;
            lblStatusVal.Text       = row.Status;
            lblStatusVal.ForeColor  = row.RawStatus == ServiceControllerStatus.Running
                                      ? Color.DarkGreen : Color.DarkRed;
            lblStartTypeVal.Text    = row.StartType;
            lblLogonVal.Text        = row.LogonAs;
            lblPathVal.Text         = row.ImagePath;
            lblDescVal.Text         = row.Description;
            lblPidVal.Text          = row.Pid > 0 ? row.Pid.ToString() : "—";
            lblDependsVal.Text      = string.IsNullOrEmpty(row.Dependencies)        ? "Ninguna" : row.Dependencies;
            lblDependentsVal.Text   = string.IsNullOrEmpty(row.DependentServices)   ? "Ninguno" : row.DependentServices;
        }

        private void ClearDetail()
        {
            lblDetailTitle.Text     = "Propiedades del servicio";
            lblNameVal.Text         = lblDisplayNameVal.Text = lblStatusVal.Text =
            lblStartTypeVal.Text    = lblLogonVal.Text       = lblPathVal.Text   =
            lblDescVal.Text         = lblPidVal.Text         =
            lblDependsVal.Text      = lblDependentsVal.Text  = "";
            lblStatusVal.ForeColor  = SystemColors.ControlText;
        }

        private void ShowProperties()
        {
            var row = SelectedRow();
            if (row == null) return;

            MessageBox.Show(
                $"Nombre:           {row.Name}\n"                                                   +
                $"Mostrar como:     {row.DisplayName}\n"                                             +
                $"Estado:           {row.Status}\n"                                                  +
                $"Tipo de inicio:   {row.StartType}\n"                                               +
                $"Cuenta:           {row.LogonAs}\n"                                                 +
                $"Ejecutable:       {row.ImagePath}\n"                                               +
                $"PID:              {(row.Pid > 0 ? row.Pid.ToString() : "—")}\n"                   +
                $"Depende de:       {(string.IsNullOrEmpty(row.Dependencies) ? "Ninguna" : row.Dependencies)}\n" +
                $"Dependientes:     {(string.IsNullOrEmpty(row.DependentServices) ? "Ninguno" : row.DependentServices)}\n\n" +
                $"Descripción:\n{row.Description}",
                $"Propiedades — {row.DisplayName}",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ── Acciones sobre servicios ──────────────────────────────────────────

        private async Task ExecuteServiceActionAsync(Action<string> action, string verb)
        {
            var row = SelectedRow();
            if (row == null) return;

            if (!_isAdmin) { ShowNoAdminWarning(); return; }

            if (MessageBox.Show(
                    $"¿Desea {verb} el servicio '{row.DisplayName}'?",
                    "Confirmar acción",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string cap = char.ToUpper(verb[0]) + verb[1..];
            SetStatus($"{cap}ando '{row.DisplayName}'…");
            SetBusy(true);

            try
            {
                await Task.Run(() => action(row.Name));
                SetStatus($"Operación completada sobre '{row.DisplayName}'.");
                await LoadServicesAsync();
            }
            catch (Exception ex)
            {
                SetStatus($"Error: {ex.Message}");
                MessageBox.Show($"No se pudo {verb} el servicio:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { SetBusy(false); }
        }

        private async Task DeleteSelectedServiceAsync()
        {
            var row = SelectedRow();
            if (row == null) return;

            if (!_isAdmin) { ShowNoAdminWarning(); return; }

            if (row.RawStatus == ServiceControllerStatus.Running &&
                MessageBox.Show(
                    $"El servicio '{row.DisplayName}' está en ejecución.\n\n" +
                    "Debe detenerse antes de eliminarlo.\n" +
                    "¿Desea detenerlo y luego eliminarlo?",
                    "Servicio activo",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            if (MessageBox.Show(
                    $"⚠  ADVERTENCIA — Esta acción es IRREVERSIBLE  ⚠\n\n" +
                    $"Está a punto de ELIMINAR permanentemente:\n\n" +
                    $"   {row.DisplayName}  ({row.Name})\n\n" +
                    "El servicio dejará de existir en el sistema.\n" +
                    "Algunas aplicaciones pueden dejar de funcionar.\n\n" +
                    "¿Está completamente seguro?",
                    "Confirmar eliminación definitiva",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Stop,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            SetStatus($"Eliminando '{row.DisplayName}'…");
            SetBusy(true);

            try
            {
                await Task.Run(() => ServiceManager.Delete(row.Name));
                SetStatus($"Servicio '{row.DisplayName}' eliminado.");
                MessageBox.Show(
                    $"El servicio '{row.DisplayName}' ({row.Name}) fue eliminado del sistema.",
                    "Servicio eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadServicesAsync();
            }
            catch (Exception ex)
            {
                SetStatus($"Error al eliminar: {ex.Message}");
                MessageBox.Show($"No se pudo eliminar el servicio:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { SetBusy(false); }
        }

        // ── Edición de configuración ──────────────────────────────────────────

        private async Task EditStartTypeAsync()
        {
            var row = SelectedRow();
            if (row == null) return;
            if (!_isAdmin) { ShowNoAdminWarning(); return; }

            using var dlg = new EditServiceForm(row, EditMode.StartTypeOnly);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            SetStatus($"Cambiando tipo de inicio de '{row.DisplayName}'…");
            SetBusy(true);
            try
            {
                await Task.Run(() => ServiceManager.ChangeStartType(row.Name, dlg.SelectedStartType));
                SetStatus($"Tipo de inicio de '{row.DisplayName}' actualizado.");
                await LoadServicesAsync();
            }
            catch (Exception ex)
            {
                SetStatus($"Error: {ex.Message}");
                MessageBox.Show($"No se pudo cambiar el tipo de inicio:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { SetBusy(false); }
        }

        private async Task EditLogonAsync()
        {
            var row = SelectedRow();
            if (row == null) return;
            if (!_isAdmin) { ShowNoAdminWarning(); return; }

            using var dlg = new EditServiceForm(row, EditMode.LogonOnly);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            SetStatus($"Cambiando cuenta de inicio de '{row.DisplayName}'…");
            SetBusy(true);
            try
            {
                await Task.Run(() => ServiceManager.ChangeLogonAccount(
                    row.Name, dlg.NewLogonAccount, dlg.NewPassword));
                SetStatus($"Cuenta de '{row.DisplayName}' actualizada.");
                await LoadServicesAsync();
            }
            catch (Exception ex)
            {
                SetStatus($"Error: {ex.Message}");
                MessageBox.Show($"No se pudo cambiar la cuenta:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { SetBusy(false); }
        }

        // ── Elevar a Administrador ────────────────────────────────────────────

        private void RestartAsAdmin()
        {
            if (_isAdmin)
            {
                MessageBox.Show(
                    "La aplicación ya se está ejecutando con privilegios de Administrador.",
                    "Ya elevado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo(Application.ExecutablePath)
                {
                    Verb            = "runas",
                    UseShellExecute = true
                });
                Application.Exit();
            }
            catch (System.ComponentModel.Win32Exception)
            {
                // El usuario canceló el diálogo UAC — no hacer nada.
            }
        }

        // ── Ordenación de columnas ────────────────────────────────────────────

        private void OnColumnClick(object? sender, ColumnClickEventArgs e)
        {
            _sortOrder = _sortColumn == e.Column && _sortOrder == SortOrder.Ascending
                ? SortOrder.Descending
                : SortOrder.Ascending;
            _sortColumn = e.Column;

            listServices.Sorting            = _sortOrder;
            listServices.ListViewItemSorter = new ListViewItemComparer(_sortColumn, _sortOrder);
            listServices.Sort();
        }

        // ── Teclado ───────────────────────────────────────────────────────────

        /// <summary>
        /// Intercepta teclas globales del formulario (requiere <c>KeyPreview = true</c>).
        /// F5 → Actualizar, F1 → Ayuda, Delete → Eliminar, Enter → Propiedades.
        /// </summary>
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            switch (e.KeyCode)
            {
                case Keys.F5:
                    _ = LoadServicesAsync();
                    e.Handled = true;
                    break;
                case Keys.F1:
                    ShowHelp();
                    e.Handled = true;
                    break;
            }
        }

        private void OnListKeyDown(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Delete:
                    if (btnDelete.Enabled)
                        _ = DeleteSelectedServiceAsync();
                    break;
                case Keys.Enter:
                    ShowProperties();
                    e.Handled = true;
                    break;
            }
        }

        // ── Menú contextual ───────────────────────────────────────────────────

        private void OnContextMenuOpening(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            var row = SelectedRow();
            if (row == null) { e.Cancel = true; return; }
            UpdateButtonState(row);
        }

        // ── Ayuda ─────────────────────────────────────────────────────────────

        private void ShowHelp() => new HelpForm().ShowDialog(this);

        // ── Helpers de UI ─────────────────────────────────────────────────────

        private void SetStatus(string msg) => tsslStatus.Text = msg;

        private void SetBusy(bool busy)
        {
            btnRefresh.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }

        private void UpdateAdminBadge()
        {
            if (_isAdmin)
            {
                tsslAdmin.Text      = "Administrador";
                tsslAdmin.ForeColor = Color.DarkGreen;
                btnRunAsAdmin.Enabled = false;
                btnRunAsAdmin.ToolTipText = "Ya se está ejecutando como Administrador.";
            }
            else
            {
                tsslAdmin.Text      = "Sin privilegios de administrador — solo lectura";
                tsslAdmin.ForeColor = Color.DarkOrange;
                MessageBox.Show(
                    "La aplicación no se está ejecutando como Administrador.\n\n" +
                    "Para iniciar, detener o eliminar servicios ejecútela con\n" +
                    "privilegios elevados (botón 'Elevar' o clic derecho → Ejecutar como administrador).",
                    "Sin privilegios de administrador",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static void ShowNoAdminWarning() =>
            MessageBox.Show(
                "Se requieren privilegios de administrador para esta acción.\n\n" +
                "Use el botón 'Elevar' para relanzar la aplicación con permisos elevados.",
                "Permisos insuficientes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
