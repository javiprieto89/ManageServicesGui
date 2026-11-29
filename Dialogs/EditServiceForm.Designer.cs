namespace ManageServicesGui.Dialogs
{
    partial class EditServiceForm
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
            lblServiceName      = new Label();
            grpStartType        = new GroupBox();
            lblStartTypeInfo    = new Label();
            cboStartType        = new ComboBox();
            grpLogon            = new GroupBox();
            lblLogonNote        = new Label();
            lblConfirmPassword  = new Label();
            lblPassword         = new Label();
            lblLogonAccount     = new Label();
            txtConfirmPassword  = new TextBox();
            txtPassword         = new TextBox();
            txtLogonAccount     = new TextBox();
            btnApply            = new Button();
            btnCancel           = new Button();
            grpStartType.SuspendLayout();
            grpLogon.SuspendLayout();
            SuspendLayout();
            //
            // lblServiceName
            //
            lblServiceName.AutoSize  = true;
            lblServiceName.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblServiceName.Location  = new Point(12, 12);
            lblServiceName.Name      = "lblServiceName";
            lblServiceName.Size      = new Size(200, 15);
            lblServiceName.TabIndex  = 0;
            lblServiceName.Text      = "(servicio)";
            //
            // grpStartType
            //
            grpStartType.Controls.Add(cboStartType);
            grpStartType.Controls.Add(lblStartTypeInfo);
            grpStartType.Location    = new Point(12, 38);
            grpStartType.Name        = "grpStartType";
            grpStartType.Size        = new Size(420, 88);
            grpStartType.TabIndex    = 1;
            grpStartType.Text        = "Tipo de inicio";
            //
            // cboStartType
            //
            cboStartType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStartType.Items.AddRange(new object[] { "Automático", "Manual", "Deshabilitado" });
            cboStartType.Location    = new Point(12, 24);
            cboStartType.Name        = "cboStartType";
            cboStartType.Size        = new Size(200, 23);
            cboStartType.TabIndex    = 0;
            //
            // lblStartTypeInfo
            //
            lblStartTypeInfo.AutoSize  = false;
            lblStartTypeInfo.Font      = new Font("Segoe UI", 8F);
            lblStartTypeInfo.ForeColor = SystemColors.GrayText;
            lblStartTypeInfo.Location  = new Point(12, 54);
            lblStartTypeInfo.Name      = "lblStartTypeInfo";
            lblStartTypeInfo.Size      = new Size(396, 28);
            lblStartTypeInfo.TabIndex  = 1;
            lblStartTypeInfo.Text      = "Automático: inicia con Windows.  Manual: solo bajo demanda.  Deshabilitado: no se puede iniciar.";
            //
            // grpLogon
            //
            grpLogon.Controls.Add(txtLogonAccount);
            grpLogon.Controls.Add(lblLogonAccount);
            grpLogon.Controls.Add(txtPassword);
            grpLogon.Controls.Add(lblPassword);
            grpLogon.Controls.Add(txtConfirmPassword);
            grpLogon.Controls.Add(lblConfirmPassword);
            grpLogon.Controls.Add(lblLogonNote);
            grpLogon.Location    = new Point(12, 138);
            grpLogon.Name        = "grpLogon";
            grpLogon.Size        = new Size(420, 152);
            grpLogon.TabIndex    = 2;
            grpLogon.Text        = "Cuenta de inicio de sesión";
            //
            // lblLogonAccount
            //
            lblLogonAccount.AutoSize  = true;
            lblLogonAccount.Location  = new Point(12, 28);
            lblLogonAccount.Name      = "lblLogonAccount";
            lblLogonAccount.TabIndex  = 0;
            lblLogonAccount.Text      = "Cuenta:";
            //
            // txtLogonAccount
            //
            txtLogonAccount.Location  = new Point(120, 24);
            txtLogonAccount.Name      = "txtLogonAccount";
            txtLogonAccount.Size      = new Size(286, 23);
            txtLogonAccount.TabIndex  = 1;
            //
            // lblPassword
            //
            lblPassword.AutoSize  = true;
            lblPassword.Location  = new Point(12, 60);
            lblPassword.Name      = "lblPassword";
            lblPassword.TabIndex  = 2;
            lblPassword.Text      = "Contraseña:";
            //
            // txtPassword
            //
            txtPassword.Location     = new Point(120, 56);
            txtPassword.Name         = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size         = new Size(286, 23);
            txtPassword.TabIndex     = 3;
            //
            // lblConfirmPassword
            //
            lblConfirmPassword.AutoSize  = true;
            lblConfirmPassword.Location  = new Point(12, 92);
            lblConfirmPassword.Name      = "lblConfirmPassword";
            lblConfirmPassword.TabIndex  = 4;
            lblConfirmPassword.Text      = "Confirmar:";
            //
            // txtConfirmPassword
            //
            txtConfirmPassword.Location     = new Point(120, 88);
            txtConfirmPassword.Name         = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '●';
            txtConfirmPassword.Size         = new Size(286, 23);
            txtConfirmPassword.TabIndex     = 5;
            //
            // lblLogonNote
            //
            lblLogonNote.AutoSize  = false;
            lblLogonNote.Font      = new Font("Segoe UI", 8F);
            lblLogonNote.ForeColor = SystemColors.GrayText;
            lblLogonNote.Location  = new Point(12, 120);
            lblLogonNote.Name      = "lblLogonNote";
            lblLogonNote.Size      = new Size(396, 24);
            lblLogonNote.TabIndex  = 6;
            lblLogonNote.Text      = "Dejar vacío para usar LocalSystem. Ejemplos: NT AUTHORITY\\NetworkService, .\\MiUsuario";
            //
            // btnApply
            //
            btnApply.Location    = new Point(276, 302);
            btnApply.Name        = "btnApply";
            btnApply.Size        = new Size(75, 28);
            btnApply.TabIndex    = 3;
            btnApply.Text        = "Aplicar";
            btnApply.UseVisualStyleBackColor = true;
            btnApply.Click      += BtnApply_Click;
            //
            // btnCancel
            //
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location     = new Point(357, 302);
            btnCancel.Name         = "btnCancel";
            btnCancel.Size         = new Size(75, 28);
            btnCancel.TabIndex     = 4;
            btnCancel.Text         = "Cancelar";
            btnCancel.UseVisualStyleBackColor = true;
            //
            // EditServiceForm
            //
            AcceptButton        = btnApply;
            CancelButton        = btnCancel;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode       = AutoScaleMode.Font;
            ClientSize          = new Size(444, 342);
            Controls.Add(lblServiceName);
            Controls.Add(grpStartType);
            Controls.Add(grpLogon);
            Controls.Add(btnApply);
            Controls.Add(btnCancel);
            FormBorderStyle     = FormBorderStyle.FixedDialog;
            MaximizeBox         = false;
            MinimizeBox         = false;
            Name                = "EditServiceForm";
            ShowInTaskbar       = false;
            StartPosition       = FormStartPosition.CenterParent;
            Text                = "Editar servicio";
            grpStartType.ResumeLayout(false);
            grpStartType.PerformLayout();
            grpLogon.ResumeLayout(false);
            grpLogon.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label    lblServiceName;
        private GroupBox grpStartType;
        private ComboBox cboStartType;
        private Label    lblStartTypeInfo;
        private GroupBox grpLogon;
        private Label    lblLogonAccount;
        private TextBox  txtLogonAccount;
        private Label    lblPassword;
        private TextBox  txtPassword;
        private Label    lblConfirmPassword;
        private TextBox  txtConfirmPassword;
        private Label    lblLogonNote;
        private Button   btnApply;
        private Button   btnCancel;
    }
}
