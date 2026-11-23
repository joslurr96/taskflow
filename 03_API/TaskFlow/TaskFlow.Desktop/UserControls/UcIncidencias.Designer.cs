namespace TaskFlow.Desktop.UserControls
{
    partial class UcIncidencias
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
            btnNuevaIncidencia = new Button();
            pnlListado = new Panel();
            lblListado = new Label();
            dgvIncidencias = new DataGridView();
            lblContadorIncidencias = new Label();
            panel1 = new Panel();
            lblAbiertas = new Label();
            lblTextoAbiertas = new Label();
            pnlTotalTareas = new Panel();
            lblTotalIncidencias = new Label();
            lblTextoTotal = new Label();
            pnlAcciones = new Panel();
            btnEliminar = new Button();
            btnEditar = new Button();
            pnlFiltros = new Panel();
            lblFiltros = new Label();
            txtBuscar = new TextBox();
            tlpFiltros = new TableLayoutPanel();
            lblBuscarEstado = new Label();
            lblBuscarPrioridad = new Label();
            lblBuscarResponsable = new Label();
            lblBuscarTarea = new Label();
            cboEstado = new ComboBox();
            comboBox1 = new ComboBox();
            cboResponsable = new ComboBox();
            cboTarea = new ComboBox();
            pnlListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIncidencias).BeginInit();
            panel1.SuspendLayout();
            pnlTotalTareas.SuspendLayout();
            pnlAcciones.SuspendLayout();
            pnlFiltros.SuspendLayout();
            tlpFiltros.SuspendLayout();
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
            lblSubtitulo.Size = new Size(487, 30);
            lblSubtitulo.TabIndex = 33;
            lblSubtitulo.Text = "Registra y supervisa las incidencias de la empresa";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.FromArgb(45, 55, 72);
            lblTitulo.Location = new Point(65, 39);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(424, 54);
            lblTitulo.TabIndex = 32;
            lblTitulo.Text = "Gestión de incidencias";
            // 
            // btnNuevaIncidencia
            // 
            btnNuevaIncidencia.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNuevaIncidencia.BackColor = SystemColors.HotTrack;
            btnNuevaIncidencia.Cursor = Cursors.Hand;
            btnNuevaIncidencia.FlatAppearance.BorderSize = 0;
            btnNuevaIncidencia.FlatStyle = FlatStyle.Flat;
            btnNuevaIncidencia.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNuevaIncidencia.ForeColor = Color.White;
            btnNuevaIncidencia.Location = new Point(642, 62);
            btnNuevaIncidencia.Name = "btnNuevaIncidencia";
            btnNuevaIncidencia.Size = new Size(185, 59);
            btnNuevaIncidencia.TabIndex = 31;
            btnNuevaIncidencia.Text = "+  Incidencia";
            btnNuevaIncidencia.UseVisualStyleBackColor = false;
            btnNuevaIncidencia.Click += btnNuevaIncidencia_Click;
            // 
            // pnlListado
            // 
            pnlListado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlListado.Controls.Add(lblListado);
            pnlListado.Controls.Add(dgvIncidencias);
            pnlListado.Controls.Add(lblContadorIncidencias);
            pnlListado.Location = new Point(65, 552);
            pnlListado.Name = "pnlListado";
            pnlListado.Size = new Size(763, 423);
            pnlListado.TabIndex = 38;
            // 
            // lblListado
            // 
            lblListado.AutoSize = true;
            lblListado.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblListado.ForeColor = Color.FromArgb(110, 120, 135);
            lblListado.Location = new Point(15, 15);
            lblListado.Name = "lblListado";
            lblListado.Size = new Size(222, 30);
            lblListado.TabIndex = 29;
            lblListado.Text = "Listado de incidencias";
            // 
            // dgvIncidencias
            // 
            dgvIncidencias.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 247, 250);
            dgvIncidencias.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvIncidencias.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvIncidencias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvIncidencias.BackgroundColor = Color.White;
            dgvIncidencias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIncidencias.Location = new Point(1, 48);
            dgvIncidencias.MultiSelect = false;
            dgvIncidencias.Name = "dgvIncidencias";
            dgvIncidencias.ReadOnly = true;
            dgvIncidencias.RowHeadersVisible = false;
            dgvIncidencias.RowHeadersWidth = 62;
            dgvIncidencias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIncidencias.Size = new Size(762, 366);
            dgvIncidencias.TabIndex = 9;
            // 
            // lblContadorIncidencias
            // 
            lblContadorIncidencias.AutoSize = true;
            lblContadorIncidencias.Location = new Point(645, 20);
            lblContadorIncidencias.Name = "lblContadorIncidencias";
            lblContadorIncidencias.Size = new Size(113, 25);
            lblContadorIncidencias.TabIndex = 7;
            lblContadorIncidencias.Text = "0 Incidencias";
            lblContadorIncidencias.TextAlign = ContentAlignment.BottomRight;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblAbiertas);
            panel1.Controls.Add(lblTextoAbiertas);
            panel1.Location = new Point(451, 170);
            panel1.Name = "panel1";
            panel1.Size = new Size(376, 107);
            panel1.TabIndex = 37;
            // 
            // lblAbiertas
            // 
            lblAbiertas.AutoSize = true;
            lblAbiertas.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAbiertas.ForeColor = Color.MidnightBlue;
            lblAbiertas.Location = new Point(14, 46);
            lblAbiertas.Name = "lblAbiertas";
            lblAbiertas.Size = new Size(40, 48);
            lblAbiertas.TabIndex = 18;
            lblAbiertas.Text = "0";
            // 
            // lblTextoAbiertas
            // 
            lblTextoAbiertas.AutoSize = true;
            lblTextoAbiertas.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTextoAbiertas.ForeColor = Color.SlateGray;
            lblTextoAbiertas.Location = new Point(14, 16);
            lblTextoAbiertas.Name = "lblTextoAbiertas";
            lblTextoAbiertas.Size = new Size(92, 30);
            lblTextoAbiertas.TabIndex = 17;
            lblTextoAbiertas.Text = "Abiertas";
            // 
            // pnlTotalTareas
            // 
            pnlTotalTareas.BackColor = Color.White;
            pnlTotalTareas.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalTareas.Controls.Add(lblTotalIncidencias);
            pnlTotalTareas.Controls.Add(lblTextoTotal);
            pnlTotalTareas.Location = new Point(65, 170);
            pnlTotalTareas.Name = "pnlTotalTareas";
            pnlTotalTareas.Size = new Size(376, 107);
            pnlTotalTareas.TabIndex = 35;
            // 
            // lblTotalIncidencias
            // 
            lblTotalIncidencias.AutoSize = true;
            lblTotalIncidencias.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalIncidencias.ForeColor = Color.MidnightBlue;
            lblTotalIncidencias.Location = new Point(14, 46);
            lblTotalIncidencias.Name = "lblTotalIncidencias";
            lblTotalIncidencias.Size = new Size(40, 48);
            lblTotalIncidencias.TabIndex = 18;
            lblTotalIncidencias.Text = "0";
            // 
            // lblTextoTotal
            // 
            lblTextoTotal.AutoSize = true;
            lblTextoTotal.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTextoTotal.ForeColor = Color.SlateGray;
            lblTextoTotal.Location = new Point(14, 16);
            lblTextoTotal.Name = "lblTextoTotal";
            lblTextoTotal.Size = new Size(169, 30);
            lblTextoTotal.TabIndex = 17;
            lblTextoTotal.Text = "Total incidencias";
            // 
            // pnlAcciones
            // 
            pnlAcciones.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlAcciones.Controls.Add(btnEliminar);
            pnlAcciones.Controls.Add(btnEditar);
            pnlAcciones.Location = new Point(65, 984);
            pnlAcciones.Name = "pnlAcciones";
            pnlAcciones.Size = new Size(762, 95);
            pnlAcciones.TabIndex = 34;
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
            btnEliminar.TabIndex = 40;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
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
            btnEditar.TabIndex = 39;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // pnlFiltros
            // 
            pnlFiltros.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFiltros.Controls.Add(lblFiltros);
            pnlFiltros.Controls.Add(txtBuscar);
            pnlFiltros.Location = new Point(65, 294);
            pnlFiltros.Name = "pnlFiltros";
            pnlFiltros.Size = new Size(762, 252);
            pnlFiltros.TabIndex = 39;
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
            // txtBuscar
            // 
            txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBuscar.ForeColor = Color.FromArgb(30, 45, 65);
            txtBuscar.Location = new Point(1, 49);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "🔍  Buscar por título, área o descripción...";
            txtBuscar.Size = new Size(1319, 45);
            txtBuscar.TabIndex = 10;
            // 
            // tlpFiltros
            // 
            tlpFiltros.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpFiltros.ColumnCount = 4;
            tlpFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpFiltros.Controls.Add(lblBuscarEstado, 0, 0);
            tlpFiltros.Controls.Add(lblBuscarPrioridad, 1, 0);
            tlpFiltros.Controls.Add(lblBuscarResponsable, 2, 0);
            tlpFiltros.Controls.Add(lblBuscarTarea, 3, 0);
            tlpFiltros.Controls.Add(cboEstado, 0, 1);
            tlpFiltros.Controls.Add(comboBox1, 1, 1);
            tlpFiltros.Controls.Add(cboResponsable, 2, 1);
            tlpFiltros.Controls.Add(cboTarea, 3, 1);
            tlpFiltros.Location = new Point(71, 392);
            tlpFiltros.Name = "tlpFiltros";
            tlpFiltros.RowCount = 2;
            tlpFiltros.RowStyles.Add(new RowStyle(SizeType.Percent, 41.66666F));
            tlpFiltros.RowStyles.Add(new RowStyle(SizeType.Percent, 58.3333359F));
            tlpFiltros.Size = new Size(752, 151);
            tlpFiltros.TabIndex = 31;
            // 
            // lblBuscarEstado
            // 
            lblBuscarEstado.AutoSize = true;
            lblBuscarEstado.Dock = DockStyle.Fill;
            lblBuscarEstado.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBuscarEstado.ForeColor = Color.FromArgb(110, 120, 135);
            lblBuscarEstado.Location = new Point(3, 0);
            lblBuscarEstado.Name = "lblBuscarEstado";
            lblBuscarEstado.Size = new Size(182, 62);
            lblBuscarEstado.TabIndex = 22;
            lblBuscarEstado.Text = "Estado";
            lblBuscarEstado.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblBuscarPrioridad
            // 
            lblBuscarPrioridad.AutoSize = true;
            lblBuscarPrioridad.Dock = DockStyle.Fill;
            lblBuscarPrioridad.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBuscarPrioridad.ForeColor = Color.FromArgb(110, 120, 135);
            lblBuscarPrioridad.Location = new Point(191, 0);
            lblBuscarPrioridad.Name = "lblBuscarPrioridad";
            lblBuscarPrioridad.Size = new Size(182, 62);
            lblBuscarPrioridad.TabIndex = 24;
            lblBuscarPrioridad.Text = "Prioridad";
            lblBuscarPrioridad.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblBuscarResponsable
            // 
            lblBuscarResponsable.AutoSize = true;
            lblBuscarResponsable.Dock = DockStyle.Fill;
            lblBuscarResponsable.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBuscarResponsable.ForeColor = Color.FromArgb(110, 120, 135);
            lblBuscarResponsable.Location = new Point(379, 0);
            lblBuscarResponsable.Name = "lblBuscarResponsable";
            lblBuscarResponsable.Size = new Size(182, 62);
            lblBuscarResponsable.TabIndex = 26;
            lblBuscarResponsable.Text = "Responsable";
            lblBuscarResponsable.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblBuscarTarea
            // 
            lblBuscarTarea.AutoSize = true;
            lblBuscarTarea.Dock = DockStyle.Fill;
            lblBuscarTarea.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBuscarTarea.ForeColor = Color.FromArgb(110, 120, 135);
            lblBuscarTarea.Location = new Point(567, 0);
            lblBuscarTarea.Name = "lblBuscarTarea";
            lblBuscarTarea.Size = new Size(182, 62);
            lblBuscarTarea.TabIndex = 28;
            lblBuscarTarea.Text = "Tarea";
            lblBuscarTarea.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cboEstado
            // 
            cboEstado.Dock = DockStyle.Fill;
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.FormattingEnabled = true;
            cboEstado.Items.AddRange(new object[] { "Todos los empleados.." });
            cboEstado.Location = new Point(3, 65);
            cboEstado.Name = "cboEstado";
            cboEstado.Size = new Size(182, 33);
            cboEstado.TabIndex = 21;
            // 
            // comboBox1
            // 
            comboBox1.Dock = DockStyle.Fill;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Todos los empleados.." });
            comboBox1.Location = new Point(191, 65);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(182, 33);
            comboBox1.TabIndex = 23;
            // 
            // cboResponsable
            // 
            cboResponsable.Dock = DockStyle.Fill;
            cboResponsable.DropDownStyle = ComboBoxStyle.DropDownList;
            cboResponsable.FormattingEnabled = true;
            cboResponsable.Items.AddRange(new object[] { "Todos los empleados.." });
            cboResponsable.Location = new Point(379, 65);
            cboResponsable.Name = "cboResponsable";
            cboResponsable.Size = new Size(182, 33);
            cboResponsable.TabIndex = 25;
            // 
            // cboTarea
            // 
            cboTarea.Dock = DockStyle.Fill;
            cboTarea.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTarea.FormattingEnabled = true;
            cboTarea.Items.AddRange(new object[] { "Todos los empleados.." });
            cboTarea.Location = new Point(567, 65);
            cboTarea.Name = "cboTarea";
            cboTarea.Size = new Size(182, 33);
            cboTarea.TabIndex = 27;
            // 
            // UcIncidencias
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tlpFiltros);
            Controls.Add(pnlFiltros);
            Controls.Add(pnlListado);
            Controls.Add(panel1);
            Controls.Add(pnlTotalTareas);
            Controls.Add(pnlAcciones);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            Controls.Add(btnNuevaIncidencia);
            Name = "UcIncidencias";
            Size = new Size(900, 1100);
            pnlListado.ResumeLayout(false);
            pnlListado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIncidencias).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlTotalTareas.ResumeLayout(false);
            pnlTotalTareas.PerformLayout();
            pnlAcciones.ResumeLayout(false);
            pnlFiltros.ResumeLayout(false);
            pnlFiltros.PerformLayout();
            tlpFiltros.ResumeLayout(false);
            tlpFiltros.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblSubtitulo;
        private Label lblTitulo;
        private Button btnNuevaIncidencia;
        private Panel pnlListado;
        private Label lblListado;
        private DataGridView dgvIncidencias;
        private Label lblContadorIncidencias;
        private Panel panel1;
        private Label lblAbiertas;
        private Label lblTextoAbiertas;
        private Panel pnlTotalTareas;
        private Label lblTotalIncidencias;
        private Label lblTextoTotal;
        private Panel pnlAcciones;
        private Button btnEliminar;
        private Button btnEditar;
        private Panel pnlFiltros;
        private TableLayoutPanel tlpFiltros1;
        private Label lblBuscarEstado1;
        private Label lblBuscarPrioridad1;
        private Label lblBuscarResponsable1;
        private ComboBox cboEstado1;
        private ComboBox cboPrioridad1;
        private ComboBox cboResponsable1;
        private Label lblFiltros;
        private TextBox txtBuscar;
        private TableLayoutPanel tlpFiltros;
        private Label lblBuscarEstado;
        private Label lblBuscarPrioridad;
        private Label label2;
        private Label lblBuscarArea;
        private ComboBox cboEstado;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private ComboBox cboTarea;
		private System.Windows.Forms.Label lblBuscarResponsable;
		private System.Windows.Forms.Label lblBuscarTarea;
		private System.Windows.Forms.ComboBox cboResponsable;
		
	}
}
