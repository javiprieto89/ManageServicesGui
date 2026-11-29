namespace ManageServicesGui.Dialogs
{
    partial class AboutForm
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
            picIcon        = new PictureBox();
            lblAppName     = new Label();
            lblVersion     = new Label();
            lblDescription = new Label();
            lblAuthor      = new Label();
            separator      = new Label();
            btnOk          = new Button();
            ((System.ComponentModel.ISupportInitialize)picIcon).BeginInit();
            SuspendLayout();
            //
            // picIcon
            //
            picIcon.Location    = new Point(20, 20);
            picIcon.Name        = "picIcon";
            picIcon.Size        = new Size(48, 48);
            picIcon.SizeMode    = PictureBoxSizeMode.Zoom;
            picIcon.TabIndex    = 0;
            picIcon.TabStop     = false;
            picIcon.Image       = SystemIcons.Application.ToBitmap();
            //
            // lblAppName
            //
            lblAppName.AutoSize  = true;
            lblAppName.Font      = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblAppName.Location  = new Point(78, 20);
            lblAppName.Name      = "lblAppName";
            lblAppName.Size      = new Size(300, 25);
            lblAppName.TabIndex  = 1;
            lblAppName.Text      = "Administrador de Servicios de Windows";
            //
            // lblVersion
            //
            lblVersion.AutoSize  = true;
            lblVersion.Font      = new Font("Segoe UI", 9F);
            lblVersion.Location  = new Point(78, 50);
            lblVersion.Name      = "lblVersion";
            lblVersion.TabIndex  = 2;
            lblVersion.Text      = "Versión …";
            //
            // separator
            //
            separator.BorderStyle = BorderStyle.Fixed3D;
            separator.Location    = new Point(20, 80);
            separator.Name        = "separator";
            separator.Size        = new Size(420, 2);
            separator.TabIndex    = 3;
            //
            // lblDescription
            //
            lblDescription.AutoSize  = false;
            lblDescription.Font      = new Font("Segoe UI", 9F);
            lblDescription.Location  = new Point(20, 92);
            lblDescription.Name      = "lblDescription";
            lblDescription.Size      = new Size(420, 72);
            lblDescription.TabIndex  = 4;
            lblDescription.Text      =
                "Herramienta de gestión avanzada de servicios de Windows. Permite ver, iniciar, " +
                "detener, pausar, reiniciar, eliminar y configurar servicios del sistema, " +
                "incluyendo la edición del tipo de inicio y la cuenta de inicio de sesión.\n\n" +
                "Requiere privilegios de Administrador para modificar servicios.";
            //
            // lblAuthor
            //
            lblAuthor.AutoSize  = true;
            lblAuthor.Font      = new Font("Segoe UI", 8F);
            lblAuthor.ForeColor = SystemColors.GrayText;
            lblAuthor.Location  = new Point(20, 170);
            lblAuthor.Name      = "lblAuthor";
            lblAuthor.TabIndex  = 5;
            lblAuthor.Text      = "Desarrollado con .NET 8 / WinForms · Windows 10+ (x64)";
            //
            // btnOk
            //
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location     = new Point(365, 198);
            btnOk.Name         = "btnOk";
            btnOk.Size         = new Size(75, 28);
            btnOk.TabIndex     = 6;
            btnOk.Text         = "Aceptar";
            btnOk.UseVisualStyleBackColor = true;
            //
            // AboutForm
            //
            AcceptButton           = btnOk;
            AutoScaleDimensions    = new SizeF(7F, 15F);
            AutoScaleMode          = AutoScaleMode.Font;
            ClientSize             = new Size(460, 242);
            Controls.Add(picIcon);
            Controls.Add(lblAppName);
            Controls.Add(lblVersion);
            Controls.Add(separator);
            Controls.Add(lblDescription);
            Controls.Add(lblAuthor);
            Controls.Add(btnOk);
            FormBorderStyle        = FormBorderStyle.FixedDialog;
            MaximizeBox            = false;
            MinimizeBox            = false;
            Name                   = "AboutForm";
            ShowInTaskbar          = false;
            StartPosition          = FormStartPosition.CenterParent;
            Text                   = "Acerca de";
            ((System.ComponentModel.ISupportInitialize)picIcon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picIcon;
        private Label      lblAppName;
        private Label      lblVersion;
        private Label      lblDescription;
        private Label      lblAuthor;
        private Label      separator;
        private Button     btnOk;
    }
}
