namespace TaskFlow.Desktop
{
    partial class FrmPrincipal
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipal));
            pnlMenu = new Panel();
            btnIncidencias = new Button();
            btnTareas = new Button();
            btnUsuarios = new Button();
            lblAdministracion = new Label();
            btnInicio = new Button();
            lblLogo = new Label();
            pnlContenido = new Panel();
            pnlVista = new Panel();
            lblBienvenida = new Label();
            lblTitulo = new Label();
            notifyIcon1 = new NotifyIcon(components);
            pnlMenu.SuspendLayout();
            pnlContenido.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(25, 42, 65);
            pnlMenu.Controls.Add(btnIncidencias);
            pnlMenu.Controls.Add(btnTareas);
            pnlMenu.Controls.Add(btnUsuarios);
            pnlMenu.Controls.Add(lblAdministracion);
            pnlMenu.Controls.Add(btnInicio);
            pnlMenu.Controls.Add(lblLogo);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(462, 721);
            pnlMenu.TabIndex = 0;
            // 
            // btnIncidencias
            // 
            btnIncidencias.Cursor = Cursors.Hand;
            btnIncidencias.FlatAppearance.BorderSize = 0;
            btnIncidencias.FlatStyle = FlatStyle.Flat;
            btnIncidencias.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIncidencias.ForeColor = Color.White;
            btnIncidencias.Image = (Image)resources.GetObject("btnIncidencias.Image");
            btnIncidencias.ImageAlign = ContentAlignment.MiddleLeft;
            btnIncidencias.Location = new Point(12, 500);
            btnIncidencias.Name = "btnIncidencias";
            btnIncidencias.Padding = new Padding(12, 0, 0, 0);
            btnIncidencias.Size = new Size(436, 59);
            btnIncidencias.TabIndex = 5;
            btnIncidencias.Text = "Incidencias";
            btnIncidencias.TextAlign = ContentAlignment.MiddleLeft;
            btnIncidencias.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnIncidencias.UseVisualStyleBackColor = true;
            btnIncidencias.Click += btnIncidencias_Click;
            // 
            // btnTareas
            // 
            btnTareas.Cursor = Cursors.Hand;
            btnTareas.FlatAppearance.BorderSize = 0;
            btnTareas.FlatStyle = FlatStyle.Flat;
            btnTareas.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTareas.ForeColor = Color.White;
            btnTareas.Image = (Image)resources.GetObject("btnTareas.Image");
            btnTareas.ImageAlign = ContentAlignment.MiddleLeft;
            btnTareas.Location = new Point(12, 410);
            btnTareas.Name = "btnTareas";
            btnTareas.Padding = new Padding(12, 0, 0, 0);
            btnTareas.Size = new Size(436, 59);
            btnTareas.TabIndex = 4;
            btnTareas.Text = "Tareas";
            btnTareas.TextAlign = ContentAlignment.MiddleLeft;
            btnTareas.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTareas.UseVisualStyleBackColor = true;
            btnTareas.Click += btnTareas_Click;
            // 
            // btnUsuarios
            // 
            btnUsuarios.Cursor = Cursors.Hand;
            btnUsuarios.FlatAppearance.BorderSize = 0;
            btnUsuarios.FlatStyle = FlatStyle.Flat;
            btnUsuarios.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUsuarios.ForeColor = Color.White;
            btnUsuarios.Image = (Image)resources.GetObject("btnUsuarios.Image");
            btnUsuarios.ImageAlign = ContentAlignment.MiddleLeft;
            btnUsuarios.Location = new Point(12, 320);
            btnUsuarios.Name = "btnUsuarios";
            btnUsuarios.Padding = new Padding(12, 0, 0, 0);
            btnUsuarios.Size = new Size(436, 59);
            btnUsuarios.TabIndex = 3;
            btnUsuarios.Text = "Usuarios";
            btnUsuarios.TextAlign = ContentAlignment.MiddleLeft;
            btnUsuarios.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUsuarios.UseVisualStyleBackColor = true;
            btnUsuarios.Click += btnUsuarios_Click;
            // 
            // lblAdministracion
            // 
            lblAdministracion.AutoSize = true;
            lblAdministracion.BackColor = Color.FromArgb(25, 42, 65);
            lblAdministracion.ForeColor = SystemColors.GradientInactiveCaption;
            lblAdministracion.Location = new Point(36, 132);
            lblAdministracion.Name = "lblAdministracion";
            lblAdministracion.Size = new Size(175, 28);
            lblAdministracion.TabIndex = 2;
            lblAdministracion.Text = "ADMINISTRACIÓN";
            // 
            // btnInicio
            // 
            btnInicio.Cursor = Cursors.Hand;
            btnInicio.FlatAppearance.BorderSize = 0;
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInicio.ForeColor = Color.White;
            btnInicio.Image = (Image)resources.GetObject("btnInicio.Image");
            btnInicio.ImageAlign = ContentAlignment.MiddleLeft;
            btnInicio.Location = new Point(12, 230);
            btnInicio.Name = "btnInicio";
            btnInicio.Padding = new Padding(12, 0, 0, 0);
            btnInicio.Size = new Size(436, 59);
            btnInicio.TabIndex = 1;
            btnInicio.Text = "Inicio";
            btnInicio.TextAlign = ContentAlignment.MiddleLeft;
            btnInicio.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnInicio.UseVisualStyleBackColor = true;
            btnInicio.Click += btnInicio_Click;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(24, 34);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(203, 60);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "TaskFlow";
            // 
            // pnlContenido
            // 
            pnlContenido.Controls.Add(pnlVista);
            pnlContenido.Controls.Add(lblBienvenida);
            pnlContenido.Controls.Add(lblTitulo);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(462, 0);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new Padding(25);
            pnlContenido.Size = new Size(724, 721);
            pnlContenido.TabIndex = 1;
            // 
            // pnlVista
            // 
            pnlVista.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlVista.Location = new Point(28, 34);
            pnlVista.Name = "pnlVista";
            pnlVista.Size = new Size(668, 659);
            pnlVista.TabIndex = 2;
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBienvenida.ForeColor = Color.FromArgb(100, 116, 139);
            lblBienvenida.Location = new Point(37, 104);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(230, 30);
            lblBienvenida.TabIndex = 1;
            lblBienvenida.Text = "Bienvenido a TaskFlow";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.FromArgb(25, 42, 65);
            lblTitulo.Location = new Point(28, 34);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(287, 54);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Panel principal";
            // 
            // notifyIcon1
            // 
            notifyIcon1.Text = "notifyIcon1";
            notifyIcon1.Visible = true;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1186, 721);
            Controls.Add(pnlContenido);
            Controls.Add(pnlMenu);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(1208, 777);
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TaskFlow - Panel de administración";
            WindowState = FormWindowState.Maximized;
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            pnlContenido.ResumeLayout(false);
            pnlContenido.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Button btnInicio;
        private Label lblLogo;
        private Label lblAdministracion;
        private Button btnIncidencias;
        private Button btnTareas;
        private Button btnUsuarios;
        private Panel pnlContenido;
        private Label lblTitulo;
        private Label lblBienvenida;
        private Panel pnlVista;
        private NotifyIcon notifyIcon1;
    }
}