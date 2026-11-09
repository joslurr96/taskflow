namespace TaskFlow.Desktop
{
    partial class FrmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlBranding = new Panel();
            lblDescripcion = new Label();
            lblTaskFlow = new Label();
            lblniciarSesion = new Label();
            lblInstrucciones = new Label();
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            txtPassword = new TextBox();
            lblPassword = new Label();
            btnAcceder = new Button();
            pnlBranding.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBranding
            // 
            pnlBranding.BackColor = Color.FromArgb(23, 50, 79);
            pnlBranding.Controls.Add(lblDescripcion);
            pnlBranding.Controls.Add(lblTaskFlow);
            pnlBranding.Dock = DockStyle.Left;
            pnlBranding.Location = new Point(0, 0);
            pnlBranding.Margin = new Padding(2);
            pnlBranding.Name = "pnlBranding";
            pnlBranding.Size = new Size(385, 413);
            pnlBranding.TabIndex = 0;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.BackColor = Color.Transparent;
            lblDescripcion.Font = new Font("Segoe UI Semibold", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescripcion.ForeColor = Color.FromArgb(200, 217, 232);
            lblDescripcion.Location = new Point(22, 239);
            lblDescripcion.Margin = new Padding(2, 0, 2, 0);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(324, 60);
            lblDescripcion.TabIndex = 2;
            lblDescripcion.Text = "Gestión empresarial de tareas e\r\nincidencias";
            // 
            // lblTaskFlow
            // 
            lblTaskFlow.AutoSize = true;
            lblTaskFlow.BackColor = Color.Transparent;
            lblTaskFlow.Font = new Font("Segoe UI Semibold", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTaskFlow.ForeColor = Color.White;
            lblTaskFlow.Location = new Point(14, 170);
            lblTaskFlow.Margin = new Padding(2, 0, 2, 0);
            lblTaskFlow.Name = "lblTaskFlow";
            lblTaskFlow.Size = new Size(184, 54);
            lblTaskFlow.TabIndex = 1;
            lblTaskFlow.Text = "TaskFlow";
            lblTaskFlow.Click += lblTaskFlow_Click;
            // 
            // lblniciarSesion
            // 
            lblniciarSesion.AutoSize = true;
            lblniciarSesion.BackColor = Color.Transparent;
            lblniciarSesion.Font = new Font("Segoe UI Semibold", 19.875F, FontStyle.Bold);
            lblniciarSesion.ForeColor = Color.FromArgb(23, 50, 79);
            lblniciarSesion.Location = new Point(401, 41);
            lblniciarSesion.Margin = new Padding(2, 0, 2, 0);
            lblniciarSesion.Name = "lblniciarSesion";
            lblniciarSesion.Size = new Size(256, 54);
            lblniciarSesion.TabIndex = 1;
            lblniciarSesion.Text = "Iniciar sesión";
            // 
            // lblInstrucciones
            // 
            lblInstrucciones.AutoSize = true;
            lblInstrucciones.BackColor = Color.Transparent;
            lblInstrucciones.ForeColor = Color.FromArgb(100, 116, 139);
            lblInstrucciones.Location = new Point(407, 112);
            lblInstrucciones.Margin = new Padding(2, 0, 2, 0);
            lblInstrucciones.Name = "lblInstrucciones";
            lblInstrucciones.Size = new Size(322, 25);
            lblInstrucciones.TabIndex = 2;
            lblInstrucciones.Text = "Accede con tu cuenta de administrador";
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.BackColor = Color.Transparent;
            lblCorreo.ForeColor = Color.FromArgb(51, 65, 85);
            lblCorreo.Location = new Point(407, 161);
            lblCorreo.Margin = new Padding(2, 0, 2, 0);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(157, 25);
            lblCorreo.TabIndex = 3;
            lblCorreo.Text = "Correo electrónico";
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(407, 201);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(322, 31);
            txtCorreo.TabIndex = 4;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(407, 288);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(322, 31);
            txtPassword.TabIndex = 6;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.Transparent;
            lblPassword.ForeColor = Color.FromArgb(51, 65, 85);
            lblPassword.Location = new Point(407, 248);
            lblPassword.Margin = new Padding(2, 0, 2, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(101, 25);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Contraseña";
            // 
            // btnAcceder
            // 
            btnAcceder.BackColor = Color.FromArgb(38, 99, 235);
            btnAcceder.FlatAppearance.BorderSize = 0;
            btnAcceder.FlatStyle = FlatStyle.Flat;
            btnAcceder.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAcceder.ForeColor = Color.White;
            btnAcceder.Location = new Point(407, 336);
            btnAcceder.Name = "btnAcceder";
            btnAcceder.Size = new Size(322, 47);
            btnAcceder.TabIndex = 7;
            btnAcceder.Text = "Acceder";
            btnAcceder.UseVisualStyleBackColor = false;
            btnAcceder.Click += btnAcceder_Click;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(749, 413);
            Controls.Add(btnAcceder);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtCorreo);
            Controls.Add(lblCorreo);
            Controls.Add(lblInstrucciones);
            Controls.Add(lblniciarSesion);
            Controls.Add(pnlBranding);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(2);
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TaskFlow - Iniciar sesión";
            Load += FrmLogin_Load;
            pnlBranding.ResumeLayout(false);
            pnlBranding.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlBranding;
        private Label lblTaskFlow;
        private Label lblDescripcion;
        private Label lblniciarSesion;
        private Label lblInstrucciones;
        private Label lblCorreo;
        private TextBox txtCorreo;
        private TextBox txtPassword;
        private Label lblPassword;
        private Button btnAcceder;
    }
}
