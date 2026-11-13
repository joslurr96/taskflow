namespace TaskFlow.Desktop
{
    partial class FrmUsuario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblNuevoUsuario = new Label();
            lblIntruccion = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            txtApellidos = new TextBox();
            lblApellidos = new Label();
            txtCorreo = new TextBox();
            lblCorreo = new Label();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtTelefono = new TextBox();
            lblTelefono = new Label();
            txtDepartamento = new TextBox();
            lblDepartamento = new Label();
            txtPuesto = new TextBox();
            lblPuesto = new Label();
            lblRol = new Label();
            btnCancelar = new Button();
            btnGuardar = new Button();
            cmbRol = new ComboBox();
            txtRepetirPassword = new TextBox();
            lblRepPassword = new Label();
            SuspendLayout();
            // 
            // lblNuevoUsuario
            // 
            lblNuevoUsuario.AutoSize = true;
            lblNuevoUsuario.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNuevoUsuario.Location = new Point(21, 18);
            lblNuevoUsuario.Name = "lblNuevoUsuario";
            lblNuevoUsuario.Size = new Size(205, 38);
            lblNuevoUsuario.TabIndex = 1;
            lblNuevoUsuario.Text = "Nuevo Usuario";
            // 
            // lblIntruccion
            // 
            lblIntruccion.AutoSize = true;
            lblIntruccion.Location = new Point(21, 66);
            lblIntruccion.Name = "lblIntruccion";
            lblIntruccion.Size = new Size(305, 28);
            lblIntruccion.TabIndex = 2;
            lblIntruccion.Text = "Introduce los datos del empleado";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(33, 178);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(311, 34);
            txtNombre.TabIndex = 0;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(33, 137);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(98, 28);
            lblNombre.TabIndex = 4;
            lblNombre.Text = "Nombre *";
            // 
            // txtApellidos
            // 
            txtApellidos.Location = new Point(407, 178);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(311, 34);
            txtApellidos.TabIndex = 5;
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Location = new Point(407, 137);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(107, 28);
            lblApellidos.TabIndex = 6;
            lblApellidos.Text = "Apellidos *";
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(33, 277);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(311, 34);
            txtCorreo.TabIndex = 7;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(33, 236);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(187, 28);
            lblCorreo.TabIndex = 8;
            lblCorreo.Text = "Correo electrónico *";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(33, 565);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(311, 34);
            txtPassword.TabIndex = 9;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(33, 524);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(123, 28);
            lblPassword.TabIndex = 10;
            lblPassword.Text = "Contraseña *";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(407, 277);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(311, 34);
            txtTelefono.TabIndex = 11;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(407, 236);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(86, 28);
            lblTelefono.TabIndex = 12;
            lblTelefono.Text = "Teléfono";
            // 
            // txtDepartamento
            // 
            txtDepartamento.Location = new Point(407, 376);
            txtDepartamento.Name = "txtDepartamento";
            txtDepartamento.Size = new Size(311, 34);
            txtDepartamento.TabIndex = 13;
            // 
            // lblDepartamento
            // 
            lblDepartamento.AutoSize = true;
            lblDepartamento.Location = new Point(407, 335);
            lblDepartamento.Name = "lblDepartamento";
            lblDepartamento.Size = new Size(139, 28);
            lblDepartamento.TabIndex = 14;
            lblDepartamento.Text = "Departamento";
            // 
            // txtPuesto
            // 
            txtPuesto.Location = new Point(33, 376);
            txtPuesto.Name = "txtPuesto";
            txtPuesto.Size = new Size(311, 34);
            txtPuesto.TabIndex = 15;
            // 
            // lblPuesto
            // 
            lblPuesto.AutoSize = true;
            lblPuesto.Location = new Point(33, 335);
            lblPuesto.Name = "lblPuesto";
            lblPuesto.Size = new Size(71, 28);
            lblPuesto.TabIndex = 16;
            lblPuesto.Text = "Puesto";
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Location = new Point(33, 427);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(53, 28);
            lblRol.TabIndex = 18;
            lblRol.Text = "Rol *";
            // 
            // btnCancelar
            // 
            btnCancelar.AutoEllipsis = true;
            btnCancelar.FlatAppearance.BorderColor = SystemColors.HotTrack;
            btnCancelar.FlatAppearance.BorderSize = 2;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(422, 647);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(117, 58);
            btnCancelar.TabIndex = 19;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.AutoEllipsis = true;
            btnGuardar.BackColor = SystemColors.HotTrack;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = SystemColors.ControlLightLight;
            btnGuardar.Location = new Point(549, 647);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(169, 58);
            btnGuardar.TabIndex = 20;
            btnGuardar.Text = "Guardar usuario";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // cmbRol
            // 
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.FormattingEnabled = true;
            cmbRol.Items.AddRange(new object[] { "ADMINISTRADOR", "EMPLEADO" });
            cmbRol.Location = new Point(33, 466);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(311, 36);
            cmbRol.TabIndex = 21;
            // 
            // txtRepetirPassword
            // 
            txtRepetirPassword.Location = new Point(407, 565);
            txtRepetirPassword.Name = "txtRepetirPassword";
            txtRepetirPassword.Size = new Size(311, 34);
            txtRepetirPassword.TabIndex = 22;
            txtRepetirPassword.UseSystemPasswordChar = true;
            // 
            // lblRepPassword
            // 
            lblRepPassword.AutoSize = true;
            lblRepPassword.Location = new Point(407, 524);
            lblRepPassword.Name = "lblRepPassword";
            lblRepPassword.Size = new Size(190, 28);
            lblRepPassword.TabIndex = 23;
            lblRepPassword.Text = "Repetir Contraseña *";
            // 
            // FrmUsuario
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            CancelButton = btnCancelar;
            ClientSize = new Size(748, 734);
            Controls.Add(lblRepPassword);
            Controls.Add(txtRepetirPassword);
            Controls.Add(cmbRol);
            Controls.Add(btnGuardar);
            Controls.Add(btnCancelar);
            Controls.Add(lblRol);
            Controls.Add(lblPuesto);
            Controls.Add(txtPuesto);
            Controls.Add(lblDepartamento);
            Controls.Add(txtDepartamento);
            Controls.Add(lblTelefono);
            Controls.Add(txtTelefono);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblCorreo);
            Controls.Add(txtCorreo);
            Controls.Add(lblApellidos);
            Controls.Add(txtApellidos);
            Controls.Add(lblNombre);
            Controls.Add(lblIntruccion);
            Controls.Add(lblNuevoUsuario);
            Controls.Add(txtNombre);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmUsuario";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Usuario";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblNuevoUsuario;
        private Label lblIntruccion;
        private TextBox txtNombre;
        private Label lblNombre;
        private TextBox txtApellidos;
        private Label lblApellidos;
        private TextBox txtCorreo;
        private Label lblCorreo;
        private TextBox txtPassword;
        private Label lblPassword;
        private TextBox txtTelefono;
        private Label lblTelefono;
        private TextBox txtDepartamento;
        private Label lblDepartamento;
        private TextBox txtPuesto;
        private Label lblPuesto;
        private Label lblRol;
        private Button btnCancelar;
        private Button btnGuardar;
        private ComboBox cmbRol;
        private TextBox txtRepetirPassword;
        private Label lblRepPassword;
    }
}