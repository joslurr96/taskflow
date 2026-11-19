namespace TaskFlow.Desktop.UserControls
{
    partial class UcTareas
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
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            btnNuevaTarea = new Button();
            txtBuscar = new TextBox();
            dgvTareas = new DataGridView();
            btnEditar = new Button();
            btnEliminar = new Button();
            pnlAcciones = new Panel();
            pnlFiltros = new Panel();
            tlpFiltros = new TableLayoutPanel();
            lblBuscarEmpleado = new Label();
            lblBuscarEstado = new Label();
            lblBuscarPrioridad = new Label();
            lblBuscarArea = new Label();
            cboEmpleado = new ComboBox();
            cboEstado = new ComboBox();
            cboPrioridad = new ComboBox();
            cboArea = new ComboBox();
            lblFiltros = new Label();
            panel1 = new Panel();
            lblPendientes = new Label();
            lblTextoPendientes = new Label();
            lblTextoTotal = new Label();
            lblTotalTareas = new Label();
            pnlTotalTareas = new Panel();
            lblContadorTareas = new Label();
            lblListado = new Label();
            pnlListado = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvTareas).BeginInit();
            pnlAcciones.SuspendLayout();
            pnlFiltros.SuspendLayout();
            tlpFiltros.SuspendLayout();
            panel1.SuspendLayout();
            pnlTotalTareas.SuspendLayout();
            pnlListado.SuspendLayout();
            SuspendLayout();
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.BackColor = Color.Transparent;
            lblSubtitulo.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = Color.FromArgb(110, 120, 135);
            lblSubtitulo.Location = new Point(65, 104);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(454, 30);
            lblSubtitulo.TabIndex = 13;
            lblSubtitulo.Text = "Consulta, organiza y asigna tareas a tu equipo";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.FromArgb(45, 55, 72);
            lblTitulo.Location = new Point(65, 39);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(336, 54);
            lblTitulo.TabIndex = 12;
            lblTitulo.Text = "Gestión de tareas";
            // 
            // btnNuevaTarea
            // 
            btnNuevaTarea.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNuevaTarea.BackColor = SystemColors.HotTrack;
            btnNuevaTarea.Cursor = Cursors.Hand;
            btnNuevaTarea.FlatAppearance.BorderSize = 0;
            btnNuevaTarea.FlatStyle = FlatStyle.Flat;
            btnNuevaTarea.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNuevaTarea.ForeColor = Color.White;
            btnNuevaTarea.Location = new Point(642, 62);
            btnNuevaTarea.Name = "btnNuevaTarea";
            btnNuevaTarea.Size = new Size(185, 59);
            btnNuevaTarea.TabIndex = 11;
            btnNuevaTarea.Text = "+  Nueva Tarea";
            btnNuevaTarea.UseVisualStyleBackColor = false;
            btnNuevaTarea.Click += btnNuevaTarea_Click;
            // 
            // txtBuscar
            // 
            txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBuscar.ForeColor = Color.FromArgb(30, 45, 65);
            txtBuscar.Location = new Point(1, 49);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "🔍  Buscar por título, área o descripción...";
            txtBuscar.Size = new Size(757, 45);
            txtBuscar.TabIndex = 10;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // dgvTareas
            // 
            dgvTareas.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 247, 250);
            dgvTareas.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvTareas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTareas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTareas.BackgroundColor = Color.White;
            dgvTareas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTareas.Location = new Point(1, 48);
            dgvTareas.MultiSelect = false;
            dgvTareas.Name = "dgvTareas";
            dgvTareas.ReadOnly = true;
            dgvTareas.RowHeadersVisible = false;
            dgvTareas.RowHeadersWidth = 62;
            dgvTareas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTareas.Size = new Size(762, 367);
            dgvTareas.TabIndex = 9;
            // 
            // btnEditar
            // 
            btnEditar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEditar.BackColor = SystemColors.HotTrack;
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(465, 18);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(138, 59);
            btnEditar.TabIndex = 8;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEliminar.BackColor = Color.IndianRed;
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(620, 18);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(138, 59);
            btnEliminar.TabIndex = 9;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // pnlAcciones
            // 
            pnlAcciones.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlAcciones.Controls.Add(btnEliminar);
            pnlAcciones.Controls.Add(btnEditar);
            pnlAcciones.Location = new Point(65, 984);
            pnlAcciones.Name = "pnlAcciones";
            pnlAcciones.Size = new Size(762, 95);
            pnlAcciones.TabIndex = 14;
            // 
            // pnlFiltros
            // 
            pnlFiltros.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFiltros.Controls.Add(tlpFiltros);
            pnlFiltros.Controls.Add(lblFiltros);
            pnlFiltros.Controls.Add(txtBuscar);
            pnlFiltros.Location = new Point(65, 294);
            pnlFiltros.Name = "pnlFiltros";
            pnlFiltros.Size = new Size(762, 252);
            pnlFiltros.TabIndex = 16;
            // 
            // tlpFiltros
            // 
            tlpFiltros.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpFiltros.ColumnCount = 4;
            tlpFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpFiltros.Controls.Add(lblBuscarEmpleado, 0, 0);
            tlpFiltros.Controls.Add(lblBuscarEstado, 1, 0);
            tlpFiltros.Controls.Add(lblBuscarPrioridad, 2, 0);
            tlpFiltros.Controls.Add(lblBuscarArea, 3, 0);
            tlpFiltros.Controls.Add(cboEmpleado, 0, 1);
            tlpFiltros.Controls.Add(cboEstado, 1, 1);
            tlpFiltros.Controls.Add(cboPrioridad, 2, 1);
            tlpFiltros.Controls.Add(cboArea, 3, 1);
            tlpFiltros.Location = new Point(6, 98);
            tlpFiltros.Name = "tlpFiltros";
            tlpFiltros.RowCount = 2;
            tlpFiltros.RowStyles.Add(new RowStyle(SizeType.Percent, 41.66666F));
            tlpFiltros.RowStyles.Add(new RowStyle(SizeType.Percent, 58.3333359F));
            tlpFiltros.Size = new Size(752, 151);
            tlpFiltros.TabIndex = 30;
            // 
            // lblBuscarEmpleado
            // 
            lblBuscarEmpleado.AutoSize = true;
            lblBuscarEmpleado.Dock = DockStyle.Fill;
            lblBuscarEmpleado.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBuscarEmpleado.ForeColor = Color.FromArgb(110, 120, 135);
            lblBuscarEmpleado.Location = new Point(3, 0);
            lblBuscarEmpleado.Name = "lblBuscarEmpleado";
            lblBuscarEmpleado.Size = new Size(182, 62);
            lblBuscarEmpleado.TabIndex = 22;
            lblBuscarEmpleado.Text = "Empleado";
            lblBuscarEmpleado.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblBuscarEstado
            // 
            lblBuscarEstado.AutoSize = true;
            lblBuscarEstado.Dock = DockStyle.Fill;
            lblBuscarEstado.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBuscarEstado.ForeColor = Color.FromArgb(110, 120, 135);
            lblBuscarEstado.Location = new Point(191, 0);
            lblBuscarEstado.Name = "lblBuscarEstado";
            lblBuscarEstado.Size = new Size(182, 62);
            lblBuscarEstado.TabIndex = 24;
            lblBuscarEstado.Text = "Estado";
            lblBuscarEstado.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblBuscarPrioridad
            // 
            lblBuscarPrioridad.AutoSize = true;
            lblBuscarPrioridad.Dock = DockStyle.Fill;
            lblBuscarPrioridad.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBuscarPrioridad.ForeColor = Color.FromArgb(110, 120, 135);
            lblBuscarPrioridad.Location = new Point(379, 0);
            lblBuscarPrioridad.Name = "lblBuscarPrioridad";
            lblBuscarPrioridad.Size = new Size(182, 62);
            lblBuscarPrioridad.TabIndex = 26;
            lblBuscarPrioridad.Text = "Prioridad";
            lblBuscarPrioridad.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblBuscarArea
            // 
            lblBuscarArea.AutoSize = true;
            lblBuscarArea.Dock = DockStyle.Fill;
            lblBuscarArea.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBuscarArea.ForeColor = Color.FromArgb(110, 120, 135);
            lblBuscarArea.Location = new Point(567, 0);
            lblBuscarArea.Name = "lblBuscarArea";
            lblBuscarArea.Size = new Size(182, 62);
            lblBuscarArea.TabIndex = 28;
            lblBuscarArea.Text = "Área";
            lblBuscarArea.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cboEmpleado
            // 
            cboEmpleado.Dock = DockStyle.Fill;
            cboEmpleado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEmpleado.FormattingEnabled = true;
            cboEmpleado.Items.AddRange(new object[] { "Todos los empleados.." });
            cboEmpleado.Location = new Point(3, 65);
            cboEmpleado.Name = "cboEmpleado";
            cboEmpleado.Size = new Size(182, 33);
            cboEmpleado.TabIndex = 21;
            cboEmpleado.SelectedIndexChanged += cboEmpleado_SelectedIndexChanged;
            // 
            // cboEstado
            // 
            cboEstado.Dock = DockStyle.Fill;
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.FormattingEnabled = true;
            cboEstado.Items.AddRange(new object[] { "Todos los empleados.." });
            cboEstado.Location = new Point(191, 65);
            cboEstado.Name = "cboEstado";
            cboEstado.Size = new Size(182, 33);
            cboEstado.TabIndex = 23;
            cboEstado.SelectedIndexChanged += cboEstado_SelectedIndexChanged;
            // 
            // cboPrioridad
            // 
            cboPrioridad.Dock = DockStyle.Fill;
            cboPrioridad.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPrioridad.FormattingEnabled = true;
            cboPrioridad.Items.AddRange(new object[] { "Todos los empleados.." });
            cboPrioridad.Location = new Point(379, 65);
            cboPrioridad.Name = "cboPrioridad";
            cboPrioridad.Size = new Size(182, 33);
            cboPrioridad.TabIndex = 25;
            cboPrioridad.SelectedIndexChanged += cboPrioridad_SelectedIndexChanged;
            // 
            // cboArea
            // 
            cboArea.Dock = DockStyle.Fill;
            cboArea.DropDownStyle = ComboBoxStyle.DropDownList;
            cboArea.FormattingEnabled = true;
            cboArea.Items.AddRange(new object[] { "Todos los empleados.." });
            cboArea.Location = new Point(567, 65);
            cboArea.Name = "cboArea";
            cboArea.Size = new Size(182, 33);
            cboArea.TabIndex = 27;
            cboArea.SelectedIndexChanged += cboArea_SelectedIndexChanged;
            // 
            // lblFiltros
            // 
            lblFiltros.AutoSize = true;
            lblFiltros.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFiltros.ForeColor = Color.FromArgb(110, 120, 135);
            lblFiltros.Location = new Point(14, 7);
            lblFiltros.Name = "lblFiltros";
            lblFiltros.Size = new Size(154, 30);
            lblFiltros.TabIndex = 20;
            lblFiltros.Text = "Buscar y Filtrar";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblPendientes);
            panel1.Controls.Add(lblTextoPendientes);
            panel1.Location = new Point(451, 170);
            panel1.Name = "panel1";
            panel1.Size = new Size(376, 107);
            panel1.TabIndex = 19;
            // 
            // lblPendientes
            // 
            lblPendientes.AutoSize = true;
            lblPendientes.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPendientes.ForeColor = Color.MidnightBlue;
            lblPendientes.Location = new Point(14, 46);
            lblPendientes.Name = "lblPendientes";
            lblPendientes.Size = new Size(40, 48);
            lblPendientes.TabIndex = 18;
            lblPendientes.Text = "0";
            // 
            // lblTextoPendientes
            // 
            lblTextoPendientes.AutoSize = true;
            lblTextoPendientes.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTextoPendientes.ForeColor = Color.SlateGray;
            lblTextoPendientes.Location = new Point(14, 16);
            lblTextoPendientes.Name = "lblTextoPendientes";
            lblTextoPendientes.Size = new Size(118, 30);
            lblTextoPendientes.TabIndex = 17;
            lblTextoPendientes.Text = "Pendientes";
            // 
            // lblTextoTotal
            // 
            lblTextoTotal.AutoSize = true;
            lblTextoTotal.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTextoTotal.ForeColor = Color.SlateGray;
            lblTextoTotal.Location = new Point(14, 16);
            lblTextoTotal.Name = "lblTextoTotal";
            lblTextoTotal.Size = new Size(123, 30);
            lblTextoTotal.TabIndex = 17;
            lblTextoTotal.Text = "Total tareas";
            // 
            // lblTotalTareas
            // 
            lblTotalTareas.AutoSize = true;
            lblTotalTareas.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalTareas.ForeColor = Color.MidnightBlue;
            lblTotalTareas.Location = new Point(14, 46);
            lblTotalTareas.Name = "lblTotalTareas";
            lblTotalTareas.Size = new Size(40, 48);
            lblTotalTareas.TabIndex = 18;
            lblTotalTareas.Text = "0";
            // 
            // pnlTotalTareas
            // 
            pnlTotalTareas.BackColor = Color.White;
            pnlTotalTareas.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalTareas.Controls.Add(lblTotalTareas);
            pnlTotalTareas.Controls.Add(lblTextoTotal);
            pnlTotalTareas.Location = new Point(65, 170);
            pnlTotalTareas.Name = "pnlTotalTareas";
            pnlTotalTareas.Size = new Size(376, 107);
            pnlTotalTareas.TabIndex = 15;
            // 
            // lblContadorTareas
            // 
            lblContadorTareas.AutoSize = true;
            lblContadorTareas.ImageAlign = ContentAlignment.BottomCenter;
            lblContadorTareas.Location = new Point(684, 20);
            lblContadorTareas.Name = "lblContadorTareas";
            lblContadorTareas.Size = new Size(75, 25);
            lblContadorTareas.TabIndex = 7;
            lblContadorTareas.Text = "0 Tareas";
            lblContadorTareas.TextAlign = ContentAlignment.BottomRight;
            // 
            // lblListado
            // 
            lblListado.AutoSize = true;
            lblListado.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblListado.ForeColor = Color.FromArgb(110, 120, 135);
            lblListado.Location = new Point(15, 15);
            lblListado.Name = "lblListado";
            lblListado.Size = new Size(176, 30);
            lblListado.TabIndex = 29;
            lblListado.Text = "Listado de tareas";
            // 
            // pnlListado
            // 
            pnlListado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlListado.Controls.Add(lblListado);
            pnlListado.Controls.Add(dgvTareas);
            pnlListado.Controls.Add(lblContadorTareas);
            pnlListado.Location = new Point(65, 552);
            pnlListado.Name = "pnlListado";
            pnlListado.Size = new Size(763, 427);
            pnlListado.TabIndex = 30;
            // 
            // UcTareas
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlListado);
            Controls.Add(panel1);
            Controls.Add(pnlFiltros);
            Controls.Add(pnlTotalTareas);
            Controls.Add(pnlAcciones);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            Controls.Add(btnNuevaTarea);
            Name = "UcTareas";
            Size = new Size(900, 1100);
            ((System.ComponentModel.ISupportInitialize)dgvTareas).EndInit();
            pnlAcciones.ResumeLayout(false);
            pnlFiltros.ResumeLayout(false);
            pnlFiltros.PerformLayout();
            tlpFiltros.ResumeLayout(false);
            tlpFiltros.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlTotalTareas.ResumeLayout(false);
            pnlTotalTareas.PerformLayout();
            pnlListado.ResumeLayout(false);
            pnlListado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblSubtitulo;
        private Label lblTitulo;
        private Button btnNuevaTarea;
        private TextBox txtBuscar;
        private DataGridView dgvTareas;
        private Button btnEditar;
        private Button btnEliminar;
        private Panel pnlAcciones;
        private Panel pnlPendientes;
        private Panel pnlFiltros;
        private Panel panel1;
        private Label lblPendientes;
        private Label lblTextoPendientes;
        private Label lblFiltros;
        private Label lblTextoTotal;
        private Label lblTotalTareas;
        private Panel pnlTotalTareas;
        private ComboBox cboEmpleado;
        private Label lblBuscarArea;
        private ComboBox cboArea;
        private Label lblBuscarPrioridad;
        private ComboBox cboPrioridad;
        private Label lblBuscarEstado;
        private ComboBox cboEstado;
        private Label lblBuscarEmpleado;
        private Label lblContadorTareas;
        private Label lblListado;
        private Panel pnlListado;
        private TableLayoutPanel tlpFiltros;
    }
}
