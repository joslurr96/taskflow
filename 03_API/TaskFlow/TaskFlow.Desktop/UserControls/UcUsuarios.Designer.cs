namespace TaskFlow.Desktop
{
    partial class UcUsuarios
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            dgvUsuarios = new DataGridView();
            txtBuscar = new TextBox();
            btnNuevoUsuario = new Button();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            btnEditarUsuario = new Button();
            btnCambiarEstado = new Button();
            lblContadorUsuarios = new Label();
            pnlAcciones = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            pnlAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 247, 250);
            dgvUsuarios.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvUsuarios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.BackgroundColor = Color.White;
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Location = new Point(65, 240);
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.RowHeadersVisible = false;
            dgvUsuarios.RowHeadersWidth = 62;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Size = new Size(762, 186);
            dgvUsuarios.TabIndex = 0;
            dgvUsuarios.CellDoubleClick += dgvUsuarios_CellDoubleClick;
            dgvUsuarios.SelectionChanged += dgvUsuarios_SelectionChanged;
            // 
            // txtBuscar
            // 
            txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBuscar.ForeColor = Color.FromArgb(30, 45, 65);
            txtBuscar.Location = new Point(65, 165);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "🔍  Buscar por nombre, apellidos o correo...";
            txtBuscar.Size = new Size(762, 45);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // btnNuevoUsuario
            // 
            btnNuevoUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNuevoUsuario.BackColor = SystemColors.HotTrack;
            btnNuevoUsuario.Cursor = Cursors.Hand;
            btnNuevoUsuario.FlatAppearance.BorderSize = 0;
            btnNuevoUsuario.FlatStyle = FlatStyle.Flat;
            btnNuevoUsuario.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNuevoUsuario.ForeColor = Color.White;
            btnNuevoUsuario.Location = new Point(642, 62);
            btnNuevoUsuario.Name = "btnNuevoUsuario";
            btnNuevoUsuario.Size = new Size(185, 59);
            btnNuevoUsuario.TabIndex = 2;
            btnNuevoUsuario.Text = "+  Nuevo Usuario";
            btnNuevoUsuario.UseVisualStyleBackColor = false;
            btnNuevoUsuario.Click += btnNuevoUsuario_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.FromArgb(45, 55, 72);
            lblTitulo.Location = new Point(65, 39);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(377, 54);
            lblTitulo.TabIndex = 3;
            lblTitulo.Text = "Gestión de usuarios";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.BackColor = Color.Transparent;
            lblSubtitulo.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = Color.FromArgb(110, 120, 135);
            lblSubtitulo.Location = new Point(65, 104);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(409, 30);
            lblSubtitulo.TabIndex = 4;
            lblSubtitulo.Text = "Administra los empleados y sus permisos";
            // 
            // btnEditarUsuario
            // 
            btnEditarUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEditarUsuario.BackColor = SystemColors.HotTrack;
            btnEditarUsuario.Cursor = Cursors.Hand;
            btnEditarUsuario.Enabled = false;
            btnEditarUsuario.FlatAppearance.BorderSize = 0;
            btnEditarUsuario.FlatStyle = FlatStyle.Flat;
            btnEditarUsuario.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditarUsuario.ForeColor = Color.White;
            btnEditarUsuario.Location = new Point(469, 18);
            btnEditarUsuario.Name = "btnEditarUsuario";
            btnEditarUsuario.Size = new Size(138, 59);
            btnEditarUsuario.TabIndex = 5;
            btnEditarUsuario.Text = "Editar";
            btnEditarUsuario.UseVisualStyleBackColor = false;
            btnEditarUsuario.Click += btnEditarUsuario_Click;
            // 
            // btnCambiarEstado
            // 
            btnCambiarEstado.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCambiarEstado.BackColor = Color.IndianRed;
            btnCambiarEstado.Cursor = Cursors.Hand;
            btnCambiarEstado.Enabled = false;
            btnCambiarEstado.FlatAppearance.BorderSize = 0;
            btnCambiarEstado.FlatStyle = FlatStyle.Flat;
            btnCambiarEstado.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCambiarEstado.ForeColor = Color.White;
            btnCambiarEstado.Location = new Point(624, 18);
            btnCambiarEstado.Name = "btnCambiarEstado";
            btnCambiarEstado.Size = new Size(138, 59);
            btnCambiarEstado.TabIndex = 6;
            btnCambiarEstado.Text = "Desactivar";
            btnCambiarEstado.UseVisualStyleBackColor = false;
            btnCambiarEstado.Click += btnCambiarEstado_Click;
            // 
            // lblContadorUsuarios
            // 
            lblContadorUsuarios.AutoSize = true;
            lblContadorUsuarios.Location = new Point(0, 36);
            lblContadorUsuarios.Name = "lblContadorUsuarios";
            lblContadorUsuarios.Size = new Size(232, 25);
            lblContadorUsuarios.TabIndex = 7;
            lblContadorUsuarios.Text = "0 usuarios · 0 seleccionados";
            // 
            // pnlAcciones
            // 
            pnlAcciones.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlAcciones.Controls.Add(lblContadorUsuarios);
            pnlAcciones.Controls.Add(btnCambiarEstado);
            pnlAcciones.Controls.Add(btnEditarUsuario);
            pnlAcciones.Location = new Point(65, 448);
            pnlAcciones.Name = "pnlAcciones";
            pnlAcciones.Size = new Size(762, 95);
            pnlAcciones.TabIndex = 8;
            // 
            // UcUsuarios
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.WhiteSmoke;
            Controls.Add(pnlAcciones);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            Controls.Add(btnNuevoUsuario);
            Controls.Add(txtBuscar);
            Controls.Add(dgvUsuarios);
            ForeColor = Color.DimGray;
            Name = "UcUsuarios";
            Size = new Size(900, 600);
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            pnlAcciones.ResumeLayout(false);
            pnlAcciones.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvUsuarios;
        private TextBox txtBuscar;
        private Button btnNuevoUsuario;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Button btnEditarUsuario;
        private Button btnCambiarEstado;
        private Label lblContadorUsuarios;
        private Panel pnlAcciones;
    }
}
