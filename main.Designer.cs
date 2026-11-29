using ManageServicesGui.Helpers;

namespace ManageServicesGui
{
    /// <summary>
    /// Parte del formulario generada por el Diseñador de Windows Forms.
    /// Contiene la declaración e inicialización de todos los controles visuales.
    /// <para>
    /// <b>Regla:</b> no crear controles en tiempo de ejecución (main.cs).
    /// Todo el layout y configuración de propiedades vive aquí para que el
    /// Diseñador de Visual Studio pueda abrirlo y editarlo visualmente.
    /// </para>
    /// </summary>
    partial class Main
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components    = new System.ComponentModel.Container();
            toolStripTop  = new ToolStrip();
            btnRefresh    = new ToolStripButton();
            toolStripSep1 = new ToolStripSeparator();
            btnStart      = new ToolStripButton();
            btnStop       = new ToolStripButton();
            btnPause      = new ToolStripButton();
            btnResume     = new ToolStripButton();
            btnRestart    = new ToolStripButton();
            toolStripSep2 = new ToolStripSeparator();
            btnDelete     = new ToolStripButton();
            toolStripSep3 = new ToolStripSeparator();
            btnRunAsAdmin = new ToolStripButton();
            toolStripSep4 = new ToolStripSeparator();
            lblFilter     = new ToolStripLabel();
            cboFilter     = new ToolStripComboBox();
            toolStripSep5 = new ToolStripSeparator();
            lblSearch     = new ToolStripLabel();
            txtSearch     = new ToolStripTextBox();
            toolStripSep6 = new ToolStripSeparator();
            btnAbout      = new ToolStripButton();
            btnHelp       = new ToolStripButton();

            splitMain     = new SplitContainer();
            listServices  = new ListView();
            colName        = new ColumnHeader();
            colDisplayName = new ColumnHeader();
            colStatus      = new ColumnHeader();
            colStartType   = new ColumnHeader();
            colLogonAs     = new ColumnHeader();
            colDescription = new ColumnHeader();
            imageList      = new ImageList(components);

            ctxMenu         = new ContextMenuStrip(components);
            ctxStart        = new ToolStripMenuItem();
            ctxStop         = new ToolStripMenuItem();
            ctxPause        = new ToolStripMenuItem();
            ctxResume       = new ToolStripMenuItem();
            ctxRestart      = new ToolStripMenuItem();
            ctxSep1         = new ToolStripSeparator();
            ctxAllTasks     = new ToolStripMenuItem();
            ctxAllStart     = new ToolStripMenuItem();
            ctxAllStop      = new ToolStripMenuItem();
            ctxAllPause     = new ToolStripMenuItem();
            ctxAllResume    = new ToolStripMenuItem();
            ctxAllRestart   = new ToolStripMenuItem();
            ctxAllSep       = new ToolStripSeparator();
            ctxAllDelete    = new ToolStripMenuItem();
            ctxSep2         = new ToolStripSeparator();
            ctxDelete       = new ToolStripMenuItem();
            ctxSep3         = new ToolStripSeparator();
            ctxEditStartType = new ToolStripMenuItem();
            ctxEditLogon    = new ToolStripMenuItem();
            ctxSep4         = new ToolStripSeparator();
            ctxProperties   = new ToolStripMenuItem();

            panelDetail     = new Panel();
            tableDetail     = new TableLayoutPanel();
            lblNameCap      = new Label();
            lblNameVal      = new Label();
            lblDisplayNameCap = new Label();
            lblDisplayNameVal = new Label();
            lblStatusCap    = new Label();
            lblStatusVal    = new Label();
            lblStartTypeCap = new Label();
            lblStartTypeVal = new Label();
            lblLogonCap     = new Label();
            lblLogonVal     = new Label();
            lblPathCap      = new Label();
            lblPathVal      = new Label();
            lblDescCap      = new Label();
            lblDescVal      = new Label();
            lblPidCap       = new Label();
            lblPidVal       = new Label();
            lblDependsCap   = new Label();
            lblDependsVal   = new Label();
            lblDependentsCap = new Label();
            lblDependentsVal = new Label();
            lblDetailTitle  = new Label();

            statusStrip  = new StatusStrip();
            tsslStatus   = new ToolStripStatusLabel();
            tsslCount    = new ToolStripStatusLabel();
            tsslAdmin    = new ToolStripStatusLabel();

            toolStripTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            ctxMenu.SuspendLayout();
            panelDetail.SuspendLayout();
            tableDetail.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();

            // ── toolStripTop ─────────────────────────────────────────────────
            toolStripTop.GripStyle        = ToolStripGripStyle.Hidden;
            toolStripTop.ImageScalingSize = new Size(20, 20);
            toolStripTop.Items.AddRange(new ToolStripItem[]
            {
                btnRefresh, toolStripSep1,
                btnStart, btnStop, btnPause, btnResume, btnRestart, toolStripSep2,
                btnDelete, toolStripSep3,
                btnRunAsAdmin, toolStripSep4,
                lblFilter, cboFilter, toolStripSep5,
                lblSearch, txtSearch, toolStripSep6,
                btnAbout, btnHelp
            });
            toolStripTop.Location = new Point(0, 0);
            toolStripTop.Name     = "toolStripTop";
            toolStripTop.Size     = new Size(1371, 27);
            toolStripTop.TabIndex = 0;

            // ── Botones toolbar ───────────────────────────────────────────────
            btnRefresh.Image       = IconHelper.CreateRefreshIcon();
            btnRefresh.Name        = "btnRefresh";
            btnRefresh.Size        = new Size(99, 24);
            btnRefresh.Text        = "Actualizar";
            btnRefresh.ToolTipText = "Recargar lista de servicios (F5)";

            btnStart.Enabled     = false;
            btnStart.Image       = IconHelper.CreateStartIcon();
            btnStart.Name        = "btnStart";
            btnStart.Size        = new Size(73, 24);
            btnStart.Text        = "Iniciar";
            btnStart.ToolTipText = "Iniciar el servicio seleccionado. Requiere Administrador.";

            btnStop.Enabled     = false;
            btnStop.Image       = IconHelper.CreateStopIcon();
            btnStop.Name        = "btnStop";
            btnStop.Size        = new Size(86, 24);
            btnStop.Text        = "Detener";
            btnStop.ToolTipText = "Detener el servicio seleccionado. Requiere Administrador.";

            btnPause.Enabled     = false;
            btnPause.Image       = IconHelper.CreatePauseIcon();
            btnPause.Name        = "btnPause";
            btnPause.Size        = new Size(74, 24);
            btnPause.Text        = "Pausar";
            btnPause.ToolTipText = "Pausar el servicio (solo servicios que lo soporten).";

            btnResume.Enabled     = false;
            btnResume.Image       = IconHelper.CreateResumeIcon();
            btnResume.Name        = "btnResume";
            btnResume.Size        = new Size(86, 24);
            btnResume.Text        = "Reanudar";
            btnResume.ToolTipText = "Reanudar un servicio pausado.";

            btnRestart.Enabled     = false;
            btnRestart.Image       = IconHelper.CreateRestartIcon();
            btnRestart.Name        = "btnRestart";
            btnRestart.Size        = new Size(90, 24);
            btnRestart.Text        = "Reiniciar";
            btnRestart.ToolTipText = "Detener y volver a iniciar el servicio. Requiere Administrador.";

            btnDelete.Enabled     = false;
            btnDelete.Image       = IconHelper.CreateDeleteIcon();
            btnDelete.Name        = "btnDelete";
            btnDelete.Size        = new Size(87, 24);
            btnDelete.Text        = "Eliminar";
            btnDelete.ToolTipText = "Eliminar permanentemente el servicio del sistema. IRREVERSIBLE. Requiere Administrador.";

            btnRunAsAdmin.Image       = IconHelper.CreateAdminShieldIcon();
            btnRunAsAdmin.Name        = "btnRunAsAdmin";
            btnRunAsAdmin.Size        = new Size(80, 24);
            btnRunAsAdmin.Text        = "Elevar";
            btnRunAsAdmin.ToolTipText = "Relanzar la aplicación con privilegios de Administrador (UAC).";

            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(44, 24);
            lblFilter.Text = "Filtro:";
            lblFilter.ToolTipText = "Filtrar la lista por categoría de servicio.";

            cboFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilter.Items.AddRange(new object[]
            {
                "Todos",
                "Sistema",
                "Usuario",
                "Seguros (3ros)",
                "Críticos",
                "En ejecución",
                "Detenidos"
            });
            cboFilter.Name        = "cboFilter";
            cboFilter.Size        = new Size(160, 27);
            cboFilter.ToolTipText = "Selecciona una categoría para filtrar los servicios mostrados.";

            lblSearch.Name        = "lblSearch";
            lblSearch.Size        = new Size(55, 24);
            lblSearch.Text        = "Buscar:";
            lblSearch.ToolTipText = "Escriba para filtrar por nombre o descripción.";

            txtSearch.Name        = "txtSearch";
            txtSearch.Size        = new Size(200, 27);
            txtSearch.ToolTipText = "Filtrar servicios por nombre interno, nombre para mostrar o descripción.";

            btnAbout.Image       = IconHelper.CreateAboutIcon();
            btnAbout.Name        = "btnAbout";
            btnAbout.Size        = new Size(90, 24);
            btnAbout.Text        = "Acerca de";
            btnAbout.ToolTipText = "Información sobre esta aplicación.";

            btnHelp.Image       = IconHelper.CreateHelpIcon();
            btnHelp.Name        = "btnHelp";
            btnHelp.Size        = new Size(85, 24);
            btnHelp.Text        = "Ayuda (F1)";
            btnHelp.ToolTipText = "Mostrar la ayuda rápida (F1).";

            // Separadores
            toolStripSep1.Name = "toolStripSep1";
            toolStripSep1.Size = new Size(6, 27);
            toolStripSep2.Name = "toolStripSep2";
            toolStripSep2.Size = new Size(6, 27);
            toolStripSep3.Name = "toolStripSep3";
            toolStripSep3.Size = new Size(6, 27);
            toolStripSep4.Name = "toolStripSep4";
            toolStripSep4.Size = new Size(6, 27);
            toolStripSep5.Name = "toolStripSep5";
            toolStripSep5.Size = new Size(6, 27);
            toolStripSep6.Name = "toolStripSep6";
            toolStripSep6.Size = new Size(6, 27);

            // ── splitMain ────────────────────────────────────────────────────
            splitMain.Dock             = DockStyle.Fill;
            splitMain.Location         = new Point(0, 27);
            splitMain.Margin           = new Padding(3, 4, 3, 4);
            splitMain.Name             = "splitMain";
            splitMain.Panel1.Controls.Add(listServices);
            splitMain.Panel2.Controls.Add(panelDetail);
            splitMain.Size             = new Size(1371, 962);
            splitMain.SplitterDistance = 1080;
            splitMain.SplitterWidth    = 5;
            splitMain.TabIndex         = 1;

            // ── listServices ─────────────────────────────────────────────────
            listServices.Columns.AddRange(new ColumnHeader[]
            { colName, colDisplayName, colStatus, colStartType, colLogonAs, colDescription });
            listServices.ContextMenuStrip           = ctxMenu;
            listServices.Dock                       = DockStyle.Fill;
            listServices.FullRowSelect              = true;
            listServices.GridLines                  = true;
            listServices.Location                   = new Point(0, 0);
            listServices.Margin                     = new Padding(3, 4, 3, 4);
            listServices.MultiSelect                = false;
            listServices.Name                       = "listServices";
            listServices.ShowItemToolTips           = true;
            listServices.Size                       = new Size(1080, 962);
            listServices.SmallImageList             = imageList;
            listServices.Sorting                    = SortOrder.Ascending;
            listServices.TabIndex                   = 0;
            listServices.UseCompatibleStateImageBehavior = false;
            listServices.View                       = View.Details;

            colName.Text        = "Nombre";
            colName.Width       = 180;
            colDisplayName.Text = "Nombre para mostrar";
            colDisplayName.Width = 260;
            colStatus.Text      = "Estado";
            colStatus.Width     = 90;
            colStartType.Text   = "Tipo de inicio";
            colStartType.Width  = 110;
            colLogonAs.Text     = "Cuenta";
            colLogonAs.Width    = 150;
            colDescription.Text = "Descripción";
            colDescription.Width = 340;

            imageList.ColorDepth       = ColorDepth.Depth32Bit;
            imageList.ImageSize        = new Size(16, 16);
            imageList.TransparentColor = Color.Transparent;

            // ── ctxMenu ──────────────────────────────────────────────────────
            ctxMenu.ImageScalingSize = new Size(20, 20);
            ctxMenu.Items.AddRange(new ToolStripItem[]
            {
                ctxStart, ctxStop, ctxPause, ctxResume, ctxRestart,
                ctxSep1,
                ctxAllTasks,
                ctxSep2,
                ctxDelete,
                ctxSep3,
                ctxEditStartType, ctxEditLogon,
                ctxSep4,
                ctxProperties
            });
            ctxMenu.Name = "ctxMenu";
            ctxMenu.Size = new Size(240, 290);

            ctxStart.Name   = "ctxStart";
            ctxStart.Size   = new Size(239, 24);
            ctxStart.Text   = "Iniciar";
            ctxStart.Image  = IconHelper.CreateStartIcon();

            ctxStop.Name    = "ctxStop";
            ctxStop.Size    = new Size(239, 24);
            ctxStop.Text    = "Detener";
            ctxStop.Image   = IconHelper.CreateStopIcon();

            ctxPause.Name   = "ctxPause";
            ctxPause.Size   = new Size(239, 24);
            ctxPause.Text   = "Pausar";
            ctxPause.Image  = IconHelper.CreatePauseIcon();

            ctxResume.Name  = "ctxResume";
            ctxResume.Size  = new Size(239, 24);
            ctxResume.Text  = "Reanudar";
            ctxResume.Image = IconHelper.CreateResumeIcon();

            ctxRestart.Name  = "ctxRestart";
            ctxRestart.Size  = new Size(239, 24);
            ctxRestart.Text  = "Reiniciar";
            ctxRestart.Image = IconHelper.CreateRestartIcon();

            ctxSep1.Name = "ctxSep1";
            ctxSep1.Size = new Size(236, 6);

            // Submenú "Todas las tareas"
            ctxAllTasks.DropDownItems.AddRange(new ToolStripItem[]
            { ctxAllStart, ctxAllStop, ctxAllPause, ctxAllResume, ctxAllRestart, ctxAllSep, ctxAllDelete });
            ctxAllTasks.Name  = "ctxAllTasks";
            ctxAllTasks.Size  = new Size(239, 24);
            ctxAllTasks.Text  = "Todas las tareas";

            ctxAllStart.Name   = "ctxAllStart";
            ctxAllStart.Text   = "Iniciar";
            ctxAllStart.Image  = IconHelper.CreateStartIcon();
            ctxAllStop.Name    = "ctxAllStop";
            ctxAllStop.Text    = "Detener";
            ctxAllStop.Image   = IconHelper.CreateStopIcon();
            ctxAllPause.Name   = "ctxAllPause";
            ctxAllPause.Text   = "Pausar";
            ctxAllPause.Image  = IconHelper.CreatePauseIcon();
            ctxAllResume.Name  = "ctxAllResume";
            ctxAllResume.Text  = "Reanudar";
            ctxAllResume.Image = IconHelper.CreateResumeIcon();
            ctxAllRestart.Name  = "ctxAllRestart";
            ctxAllRestart.Text  = "Reiniciar";
            ctxAllRestart.Image = IconHelper.CreateRestartIcon();
            ctxAllSep.Name     = "ctxAllSep";
            ctxAllDelete.Name  = "ctxAllDelete";
            ctxAllDelete.Text  = "Eliminar…";
            ctxAllDelete.Font  = new Font("Segoe UI", 9F, FontStyle.Bold);
            ctxAllDelete.ForeColor = Color.DarkRed;
            ctxAllDelete.Image = IconHelper.CreateDeleteIcon();

            ctxSep2.Name = "ctxSep2";
            ctxSep2.Size = new Size(236, 6);

            ctxDelete.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            ctxDelete.ForeColor = Color.DarkRed;
            ctxDelete.Name      = "ctxDelete";
            ctxDelete.Size      = new Size(239, 24);
            ctxDelete.Text      = "Eliminar servicio…";
            ctxDelete.Image     = IconHelper.CreateDeleteIcon();

            ctxSep3.Name = "ctxSep3";
            ctxSep3.Size = new Size(236, 6);

            ctxEditStartType.Name        = "ctxEditStartType";
            ctxEditStartType.Size        = new Size(239, 24);
            ctxEditStartType.Text        = "Editar tipo de inicio…";
            ctxEditStartType.ToolTipText = "Cambiar el tipo de inicio (Automático / Manual / Deshabilitado).";

            ctxEditLogon.Name        = "ctxEditLogon";
            ctxEditLogon.Size        = new Size(239, 24);
            ctxEditLogon.Text        = "Editar cuenta de inicio…";
            ctxEditLogon.ToolTipText = "Cambiar la cuenta de Windows con la que se ejecuta el servicio.";

            ctxSep4.Name = "ctxSep4";
            ctxSep4.Size = new Size(236, 6);

            ctxProperties.Name = "ctxProperties";
            ctxProperties.Size = new Size(239, 24);
            ctxProperties.Text = "Propiedades";

            // ── panelDetail ──────────────────────────────────────────────────
            panelDetail.BorderStyle = BorderStyle.FixedSingle;
            panelDetail.Controls.Add(tableDetail);
            panelDetail.Controls.Add(lblDetailTitle);
            panelDetail.Dock     = DockStyle.Fill;
            panelDetail.Location = new Point(0, 0);
            panelDetail.Margin   = new Padding(3, 4, 3, 4);
            panelDetail.Name     = "panelDetail";
            panelDetail.Size     = new Size(283, 962);
            panelDetail.TabIndex = 0;

            // ── tableDetail ──────────────────────────────────────────────────
            tableDetail.AutoSize    = true;
            tableDetail.ColumnCount = 2;
            tableDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126F));
            tableDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableDetail.Controls.Add(lblNameCap,         0, 0);
            tableDetail.Controls.Add(lblNameVal,         1, 0);
            tableDetail.Controls.Add(lblDisplayNameCap,  0, 1);
            tableDetail.Controls.Add(lblDisplayNameVal,  1, 1);
            tableDetail.Controls.Add(lblStatusCap,       0, 2);
            tableDetail.Controls.Add(lblStatusVal,       1, 2);
            tableDetail.Controls.Add(lblStartTypeCap,    0, 3);
            tableDetail.Controls.Add(lblStartTypeVal,    1, 3);
            tableDetail.Controls.Add(lblLogonCap,        0, 4);
            tableDetail.Controls.Add(lblLogonVal,        1, 4);
            tableDetail.Controls.Add(lblPathCap,         0, 5);
            tableDetail.Controls.Add(lblPathVal,         1, 5);
            tableDetail.Controls.Add(lblDescCap,         0, 6);
            tableDetail.Controls.Add(lblDescVal,         1, 6);
            tableDetail.Controls.Add(lblPidCap,          0, 7);
            tableDetail.Controls.Add(lblPidVal,          1, 7);
            tableDetail.Controls.Add(lblDependsCap,      0, 8);
            tableDetail.Controls.Add(lblDependsVal,      1, 8);
            tableDetail.Controls.Add(lblDependentsCap,   0, 9);
            tableDetail.Controls.Add(lblDependentsVal,   1, 9);
            tableDetail.Dock      = DockStyle.Fill;
            tableDetail.Location  = new Point(0, 37);
            tableDetail.Margin    = new Padding(3, 4, 3, 4);
            tableDetail.Name      = "tableDetail";
            tableDetail.Padding   = new Padding(5, 5, 5, 5);
            tableDetail.RowCount  = 10;
            tableDetail.RowStyles.Add(new RowStyle());
            tableDetail.RowStyles.Add(new RowStyle());
            tableDetail.RowStyles.Add(new RowStyle());
            tableDetail.RowStyles.Add(new RowStyle());
            tableDetail.RowStyles.Add(new RowStyle());
            tableDetail.RowStyles.Add(new RowStyle());
            tableDetail.RowStyles.Add(new RowStyle());
            tableDetail.RowStyles.Add(new RowStyle());
            tableDetail.RowStyles.Add(new RowStyle());
            tableDetail.RowStyles.Add(new RowStyle());
            tableDetail.Size      = new Size(281, 923);
            tableDetail.TabIndex  = 0;

            // Fuentes para etiquetas del panel de detalle
            var fontCap = new Font("Segoe UI", 9F, FontStyle.Bold);
            var fontVal = new Font("Segoe UI", 9F, FontStyle.Regular);

            lblNameCap.Name = "lblNameCap"; lblNameCap.TabIndex = 0;
            SetupDetailLabel(lblNameCap, "Nombre:", fontCap, true);
            lblNameVal.Name = "lblNameVal"; lblNameVal.TabIndex = 1;
            SetupDetailLabel(lblNameVal, "", fontVal, false);

            lblDisplayNameCap.Name = "lblDisplayNameCap"; lblDisplayNameCap.TabIndex = 2;
            SetupDetailLabel(lblDisplayNameCap, "Mostrar como:", fontCap, true);
            lblDisplayNameVal.Name = "lblDisplayNameVal"; lblDisplayNameVal.TabIndex = 3;
            SetupDetailLabel(lblDisplayNameVal, "", fontVal, false);

            lblStatusCap.Name = "lblStatusCap"; lblStatusCap.TabIndex = 4;
            SetupDetailLabel(lblStatusCap, "Estado:", fontCap, true);
            lblStatusVal.Name = "lblStatusVal"; lblStatusVal.TabIndex = 5;
            SetupDetailLabel(lblStatusVal, "", fontVal, false);

            lblStartTypeCap.Name = "lblStartTypeCap"; lblStartTypeCap.TabIndex = 6;
            SetupDetailLabel(lblStartTypeCap, "Tipo de inicio:", fontCap, true);
            lblStartTypeVal.Name = "lblStartTypeVal"; lblStartTypeVal.TabIndex = 7;
            SetupDetailLabel(lblStartTypeVal, "", fontVal, false);

            lblLogonCap.Name = "lblLogonCap"; lblLogonCap.TabIndex = 8;
            SetupDetailLabel(lblLogonCap, "Cuenta:", fontCap, true);
            lblLogonVal.Name = "lblLogonVal"; lblLogonVal.TabIndex = 9;
            SetupDetailLabel(lblLogonVal, "", fontVal, false);

            lblPathCap.Name = "lblPathCap"; lblPathCap.TabIndex = 10;
            SetupDetailLabel(lblPathCap, "Ejecutable:", fontCap, true);
            lblPathVal.Name = "lblPathVal"; lblPathVal.TabIndex = 11;
            SetupDetailLabel(lblPathVal, "", fontVal, false);

            lblDescCap.Name = "lblDescCap"; lblDescCap.TabIndex = 12;
            SetupDetailLabel(lblDescCap, "Descripción:", fontCap, true);
            lblDescVal.Name = "lblDescVal"; lblDescVal.TabIndex = 13;
            SetupDetailLabel(lblDescVal, "", fontVal, false);

            lblPidCap.Name = "lblPidCap"; lblPidCap.TabIndex = 14;
            SetupDetailLabel(lblPidCap, "PID:", fontCap, true);
            lblPidVal.Name = "lblPidVal"; lblPidVal.TabIndex = 15;
            SetupDetailLabel(lblPidVal, "", fontVal, false);

            lblDependsCap.Name = "lblDependsCap"; lblDependsCap.TabIndex = 16;
            SetupDetailLabel(lblDependsCap, "Depende de:", fontCap, true);
            lblDependsVal.Name = "lblDependsVal"; lblDependsVal.TabIndex = 17;
            SetupDetailLabel(lblDependsVal, "", fontVal, false);

            lblDependentsCap.Name = "lblDependentsCap"; lblDependentsCap.TabIndex = 18;
            SetupDetailLabel(lblDependentsCap, "Dependientes:", fontCap, true);
            lblDependentsVal.Name = "lblDependentsVal"; lblDependentsVal.TabIndex = 19;
            SetupDetailLabel(lblDependentsVal, "", fontVal, false);

            // ── lblDetailTitle ───────────────────────────────────────────────
            lblDetailTitle.Dock      = DockStyle.Top;
            lblDetailTitle.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDetailTitle.ForeColor = SystemColors.ControlDarkDark;
            lblDetailTitle.Location  = new Point(0, 0);
            lblDetailTitle.Name      = "lblDetailTitle";
            lblDetailTitle.Padding   = new Padding(5, 5, 0, 5);
            lblDetailTitle.Size      = new Size(281, 37);
            lblDetailTitle.TabIndex  = 1;
            lblDetailTitle.Text      = "Propiedades del servicio";

            // ── statusStrip ──────────────────────────────────────────────────
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { tsslStatus, tsslCount, tsslAdmin });
            statusStrip.Location = new Point(0, 989);
            statusStrip.Name     = "statusStrip";
            statusStrip.Padding  = new Padding(1, 0, 16, 0);
            statusStrip.Size     = new Size(1371, 26);
            statusStrip.TabIndex = 2;

            tsslStatus.Name      = "tsslStatus";
            tsslStatus.Size      = new Size(1300, 20);
            tsslStatus.Spring    = true;
            tsslStatus.Text      = "Listo";
            tsslStatus.TextAlign = ContentAlignment.MiddleLeft;

            tsslCount.BorderSides  = ToolStripStatusLabelBorderSides.Left;
            tsslCount.BorderStyle  = Border3DStyle.Etched;
            tsslCount.Name         = "tsslCount";
            tsslCount.Size         = new Size(4, 20);

            tsslAdmin.BorderSides  = ToolStripStatusLabelBorderSides.Left;
            tsslAdmin.BorderStyle  = Border3DStyle.Etched;
            tsslAdmin.Name         = "tsslAdmin";
            tsslAdmin.Size         = new Size(4, 20);

            // ── Main ─────────────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode       = AutoScaleMode.Font;
            ClientSize          = new Size(1371, 1015);
            Controls.Add(splitMain);
            Controls.Add(toolStripTop);
            Controls.Add(statusStrip);
            KeyPreview      = true;
            Margin          = new Padding(3, 4, 3, 4);
            MinimumSize     = new Size(1026, 784);
            Name            = "Main";
            StartPosition   = FormStartPosition.CenterScreen;
            Text            = "Administrador de Servicios de Windows";

            toolStripTop.ResumeLayout(false);
            toolStripTop.PerformLayout();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            ctxMenu.ResumeLayout(false);
            panelDetail.ResumeLayout(false);
            panelDetail.PerformLayout();
            tableDetail.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        /// <summary>
        /// Aplica la configuración común a todas las etiquetas del panel de detalle.
        /// </summary>
        private static void SetupDetailLabel(Label lbl, string text, Font font, bool isCap)
        {
            lbl.AutoSize     = false;
            lbl.Dock         = DockStyle.Fill;
            lbl.Font         = font;
            lbl.Text         = text;
            lbl.Padding      = new Padding(2);
            lbl.AutoEllipsis = true;
            if (!isCap)
                lbl.Cursor = Cursors.IBeam;
        }

        #endregion

        // ── Campos de controles ───────────────────────────────────────────────

        // Barra de herramientas
        private ToolStrip            toolStripTop;
        private ToolStripButton      btnRefresh;
        private ToolStripSeparator   toolStripSep1;
        private ToolStripButton      btnStart;
        private ToolStripButton      btnStop;
        private ToolStripButton      btnPause;
        private ToolStripButton      btnResume;
        private ToolStripButton      btnRestart;
        private ToolStripSeparator   toolStripSep2;
        private ToolStripButton      btnDelete;
        private ToolStripSeparator   toolStripSep3;
        private ToolStripButton      btnRunAsAdmin;
        private ToolStripSeparator   toolStripSep4;
        private ToolStripLabel       lblFilter;
        private ToolStripComboBox    cboFilter;
        private ToolStripSeparator   toolStripSep5;
        private ToolStripLabel       lblSearch;
        private ToolStripTextBox     txtSearch;
        private ToolStripSeparator   toolStripSep6;
        private ToolStripButton      btnAbout;
        private ToolStripButton      btnHelp;

        // Área principal
        private SplitContainer       splitMain;
        private ListView             listServices;
        private ColumnHeader         colName;
        private ColumnHeader         colDisplayName;
        private ColumnHeader         colStatus;
        private ColumnHeader         colStartType;
        private ColumnHeader         colLogonAs;
        private ColumnHeader         colDescription;

        // Panel de detalle
        private Panel                panelDetail;
        private Label                lblDetailTitle;
        private TableLayoutPanel     tableDetail;
        private Label                lblNameCap;
        private Label                lblNameVal;
        private Label                lblDisplayNameCap;
        private Label                lblDisplayNameVal;
        private Label                lblStatusCap;
        private Label                lblStatusVal;
        private Label                lblStartTypeCap;
        private Label                lblStartTypeVal;
        private Label                lblLogonCap;
        private Label                lblLogonVal;
        private Label                lblPathCap;
        private Label                lblPathVal;
        private Label                lblDescCap;
        private Label                lblDescVal;
        private Label                lblPidCap;
        private Label                lblPidVal;
        private Label                lblDependsCap;
        private Label                lblDependsVal;
        private Label                lblDependentsCap;
        private Label                lblDependentsVal;

        // Barra de estado
        private StatusStrip              statusStrip;
        private ToolStripStatusLabel     tsslStatus;
        private ToolStripStatusLabel     tsslCount;
        private ToolStripStatusLabel     tsslAdmin;

        // Auxiliares
        private ImageList                imageList;

        // Menú contextual
        private ContextMenuStrip         ctxMenu;
        private ToolStripMenuItem        ctxStart;
        private ToolStripMenuItem        ctxStop;
        private ToolStripMenuItem        ctxPause;
        private ToolStripMenuItem        ctxResume;
        private ToolStripMenuItem        ctxRestart;
        private ToolStripSeparator       ctxSep1;
        private ToolStripMenuItem        ctxAllTasks;
        private ToolStripMenuItem        ctxAllStart;
        private ToolStripMenuItem        ctxAllStop;
        private ToolStripMenuItem        ctxAllPause;
        private ToolStripMenuItem        ctxAllResume;
        private ToolStripMenuItem        ctxAllRestart;
        private ToolStripSeparator       ctxAllSep;
        private ToolStripMenuItem        ctxAllDelete;
        private ToolStripSeparator       ctxSep2;
        private ToolStripMenuItem        ctxDelete;
        private ToolStripSeparator       ctxSep3;
        private ToolStripMenuItem        ctxEditStartType;
        private ToolStripMenuItem        ctxEditLogon;
        private ToolStripSeparator       ctxSep4;
        private ToolStripMenuItem        ctxProperties;
    }
}
