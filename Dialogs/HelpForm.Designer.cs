namespace ManageServicesGui.Dialogs
{
    partial class HelpForm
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
            rtbHelp = new RichTextBox();
            btnOk   = new Button();
            SuspendLayout();
            //
            // rtbHelp
            //
            rtbHelp.BackColor     = SystemColors.Window;
            rtbHelp.BorderStyle   = BorderStyle.None;
            rtbHelp.Dock          = DockStyle.Top;
            rtbHelp.Font          = new Font("Segoe UI", 9.5F);
            rtbHelp.Location      = new Point(12, 12);
            rtbHelp.Name          = "rtbHelp";
            rtbHelp.ReadOnly      = true;
            rtbHelp.ScrollBars    = RichTextBoxScrollBars.Vertical;
            rtbHelp.Size          = new Size(516, 420);
            rtbHelp.TabIndex      = 0;
            rtbHelp.TabStop       = false;
            rtbHelp.Text          =
                "ADMINISTRADOR DE SERVICIOS DE WINDOWS — Ayuda rápida\r\n" +
                "═══════════════════════════════════════════════════════\r\n\r\n" +
                "BARRA DE HERRAMIENTAS\r\n" +
                "──────────────────────\r\n" +
                "  Actualizar   Recarga la lista completa de servicios desde el SCM.\r\n" +
                "  Iniciar      Inicia el servicio seleccionado. Requiere Admin.\r\n" +
                "  Detener      Detiene el servicio seleccionado. Requiere Admin.\r\n" +
                "  Reiniciar    Detiene y vuelve a iniciar el servicio. Requiere Admin.\r\n" +
                "  Eliminar     Elimina el servicio del sistema (irreversible). Requiere Admin.\r\n" +
                "  Elevar       Relanza la aplicación con privilegios de Administrador (UAC).\r\n" +
                "  Filtro       Filtra la lista por categoría de servicio.\r\n\r\n" +
                "PANEL DE DETALLES (derecha)\r\n" +
                "────────────────────────────\r\n" +
                "  Muestra las propiedades del servicio seleccionado:\r\n" +
                "  • Nombre interno, nombre para mostrar, estado, tipo de inicio.\r\n" +
                "  • Cuenta de inicio, ejecutable, PID del proceso.\r\n" +
                "  • Dependencias: servicios de los que ESTE servicio depende.\r\n" +
                "  • Dependientes: servicios que dependen DE ESTE servicio.\r\n\r\n" +
                "MENÚ CONTEXTUAL (clic derecho sobre un servicio)\r\n" +
                "──────────────────────────────────────────────────\r\n" +
                "  Iniciar / Detener / Pausar / Reanudar / Reiniciar\r\n" +
                "  Eliminar servicio (con doble confirmación)\r\n" +
                "  Editar tipo de inicio  → Automático / Manual / Deshabilitado\r\n" +
                "  Editar cuenta de inicio → cambia el usuario con que corre el servicio\r\n" +
                "  Propiedades            → cuadro de información detallada\r\n\r\n" +
                "FILTROS RÁPIDOS\r\n" +
                "────────────────\r\n" +
                "  Todos           Muestra todos los servicios.\r\n" +
                "  Sistema         LocalSystem, NT AUTHORITY\\*, NT SERVICE\\* — servicios del SO.\r\n" +
                "  Usuario         Servicios por sesión (nombre termina en _XXXXX).\r\n" +
                "  Seguros (3ros)  Servicios de aplicaciones de terceros conocidos\r\n" +
                "                  (Brave, AnyDesk, Adobe, Steam, etc.). Generalmente\r\n" +
                "                  seguros de eliminar si ya no se usa la aplicación.\r\n" +
                "  Críticos        Servicios esenciales de Windows. NUNCA eliminar.\r\n" +
                "  En ejecución    Solo servicios activos.\r\n" +
                "  Detenidos       Solo servicios inactivos.\r\n\r\n" +
                "ATAJOS DE TECLADO\r\n" +
                "──────────────────\r\n" +
                "  F5      Actualizar lista de servicios.\r\n" +
                "  F1      Abrir esta ayuda.\r\n" +
                "  Delete  Eliminar el servicio seleccionado (requiere Admin).\r\n" +
                "  Enter   Ver propiedades del servicio seleccionado.\r\n\r\n" +
                "NOTA DE SEGURIDAD\r\n" +
                "──────────────────\r\n" +
                "  Eliminar servicios del sistema puede causar inestabilidad o que Windows\r\n" +
                "  deje de arrancar. Use el filtro 'Críticos' para identificarlos.\r\n" +
                "  Siempre cree un punto de restauración antes de eliminar servicios.\r\n";
            //
            // btnOk
            //
            btnOk.Anchor      = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location    = new Point(453, 444);
            btnOk.Name        = "btnOk";
            btnOk.Size        = new Size(75, 28);
            btnOk.TabIndex    = 1;
            btnOk.Text        = "Cerrar";
            btnOk.UseVisualStyleBackColor = true;
            //
            // HelpForm
            //
            AcceptButton        = btnOk;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode       = AutoScaleMode.Font;
            ClientSize          = new Size(540, 484);
            Controls.Add(rtbHelp);
            Controls.Add(btnOk);
            FormBorderStyle     = FormBorderStyle.FixedDialog;
            MaximizeBox         = false;
            MinimizeBox         = false;
            Name                = "HelpForm";
            Padding             = new Padding(12);
            ShowInTaskbar       = false;
            StartPosition       = FormStartPosition.CenterParent;
            Text                = "Ayuda — Administrador de Servicios";
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox rtbHelp;
        private Button      btnOk;
    }
}
