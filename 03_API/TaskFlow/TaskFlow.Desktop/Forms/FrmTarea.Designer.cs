namespace TaskFlow.Desktop.Forms
{
    partial class FrmTarea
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
            lblSubtitulo = new Label();
            lblNuevaTarea = new Label();
            cboEmpleado = new ComboBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            lblEmpleadoAsignado = new Label();
            lblTituloTarea = new Label();
            txtTitulo = new TextBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            lblArea = new Label();
            txtArea = new TextBox();
            cboPrioridad = new ComboBox();
            lblPrioridad = new Label();
            cboEstado = new ComboBox();
            lblEstado = new Label();
            dtpInicioPrevisto = new DateTimePicker();
            lblInicioPrevisto = new Label();
            lblFechaLimite = new Label();
            dtpFechaLimite = new DateTimePicker();
            SuspendLayout();
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitulo.Location = new Point(21, 66);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(442, 28);
            lblSubtitulo.TabIndex = 4;
            lblSubtitulo.Text = "Completa los datos para crear y asignar una tarea";
            // 
            // lblNuevaTarea
            // 
            lblNuevaTarea.AutoSize = true;
            lblNuevaTarea.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNuevaTarea.Location = new Point(21, 18);
            lblNuevaTarea.Name = "lblNuevaTarea";
            lblNuevaTarea.Size = new Size(173, 38);
            lblNuevaTarea.TabIndex = 3;
            lblNuevaTarea.Text = "Nueva Tarea";
            // 
            // cboEmpleado
            // 
            cboEmpleado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEmpleado.Font = new Font("Segoe UI", 10F);
            cboEmpleado.FormattingEnabled = true;
            cboEmpleado.Location = new Point(33, 407);
            cboEmpleado.Name = "cboEmpleado";
            cboEmpleado.Size = new Size(311, 36);
            cboEmpleado.TabIndex = 43;
            // 
            // btnGuardar
            // 
            btnGuardar.AutoEllipsis = true;
            btnGuardar.BackColor = SystemColors.HotTrack;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = SystemColors.ControlLightLight;
            btnGuardar.Location = new Point(529, 713);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(169, 58);
            btnGuardar.TabIndex = 42;
            btnGuardar.Text = "Guardar tarea";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.AutoEllipsis = true;
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.FlatAppearance.BorderColor = SystemColors.HotTrack;
            btnCancelar.FlatAppearance.BorderSize = 2;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(402, 713);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(117, 58);
            btnCancelar.TabIndex = 41;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // lblEmpleadoAsignado
            // 
            lblEmpleadoAsignado.AutoSize = true;
            lblEmpleadoAsignado.Font = new Font("Segoe UI", 10F);
            lblEmpleadoAsignado.Location = new Point(33, 368);
            lblEmpleadoAsignado.Name = "lblEmpleadoAsignado";
            lblEmpleadoAsignado.Size = new Size(188, 28);
            lblEmpleadoAsignado.TabIndex = 40;
            lblEmpleadoAsignado.Text = "Empleado Asignado";
            // 
            // lblTituloTarea
            // 
            lblTituloTarea.AutoSize = true;
            lblTituloTarea.Font = new Font("Segoe UI", 10F);
            lblTituloTarea.Location = new Point(33, 119);
            lblTituloTarea.Name = "lblTituloTarea";
            lblTituloTarea.Size = new Size(171, 28);
            lblTituloTarea.TabIndex = 27;
            lblTituloTarea.Text = "Título de la tarea *";
            // 
            // txtTitulo
            // 
            txtTitulo.Font = new Font("Segoe UI", 10F);
            txtTitulo.Location = new Point(33, 160);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(665, 34);
            txtTitulo.TabIndex = 24;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 10F);
            lblDescripcion.Location = new Point(33, 207);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(114, 28);
            lblDescripcion.TabIndex = 47;
            lblDescripcion.Text = "Descripción";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Font = new Font("Segoe UI", 10F);
            txtDescripcion.Location = new Point(33, 248);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.Size = new Size(665, 101);
            txtDescripcion.TabIndex = 46;
            // 
            // lblArea
            // 
            lblArea.AutoSize = true;
            lblArea.Font = new Font("Segoe UI", 10F);
            lblArea.Location = new Point(387, 368);
            lblArea.Name = "lblArea";
            lblArea.Size = new Size(65, 28);
            lblArea.TabIndex = 37;
            lblArea.Text = "Área *";
            // 
            // txtArea
            // 
            txtArea.Font = new Font("Segoe UI", 10F);
            txtArea.Location = new Point(387, 407);
            txtArea.Name = "txtArea";
            txtArea.Size = new Size(311, 34);
            txtArea.TabIndex = 36;
            // 
            // cboPrioridad
            // 
            cboPrioridad.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPrioridad.Font = new Font("Segoe UI", 10F);
            cboPrioridad.FormattingEnabled = true;
            cboPrioridad.Location = new Point(33, 495);
            cboPrioridad.Name = "cboPrioridad";
            cboPrioridad.Size = new Size(311, 36);
            cboPrioridad.TabIndex = 51;
            // 
            // lblPrioridad
            // 
            lblPrioridad.AutoSize = true;
            lblPrioridad.Font = new Font("Segoe UI", 10F);
            lblPrioridad.Location = new Point(33, 456);
            lblPrioridad.Name = "lblPrioridad";
            lblPrioridad.Size = new Size(93, 28);
            lblPrioridad.TabIndex = 50;
            lblPrioridad.Text = "Prioridad";
            // 
            // cboEstado
            // 
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.Font = new Font("Segoe UI", 10F);
            cboEstado.FormattingEnabled = true;
            cboEstado.Location = new Point(387, 495);
            cboEstado.Name = "cboEstado";
            cboEstado.Size = new Size(311, 36);
            cboEstado.TabIndex = 53;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 10F);
            lblEstado.Location = new Point(387, 456);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(71, 28);
            lblEstado.TabIndex = 52;
            lblEstado.Text = "Estado";
            // 
            // dtpInicioPrevisto
            // 
            dtpInicioPrevisto.Checked = false;
            dtpInicioPrevisto.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpInicioPrevisto.Format = DateTimePickerFormat.Short;
            dtpInicioPrevisto.Location = new Point(33, 585);
            dtpInicioPrevisto.Name = "dtpInicioPrevisto";
            dtpInicioPrevisto.ShowCheckBox = true;
            dtpInicioPrevisto.Size = new Size(300, 34);
            dtpInicioPrevisto.TabIndex = 54;
            // 
            // lblInicioPrevisto
            // 
            lblInicioPrevisto.AutoSize = true;
            lblInicioPrevisto.Font = new Font("Segoe UI", 10F);
            lblInicioPrevisto.Location = new Point(33, 543);
            lblInicioPrevisto.Name = "lblInicioPrevisto";
            lblInicioPrevisto.Size = new Size(134, 28);
            lblInicioPrevisto.TabIndex = 55;
            lblInicioPrevisto.Text = "Inicio Previsto";
            // 
            // lblFechaLimite
            // 
            lblFechaLimite.AutoSize = true;
            lblFechaLimite.Font = new Font("Segoe UI", 10F);
            lblFechaLimite.Location = new Point(387, 543);
            lblFechaLimite.Name = "lblFechaLimite";
            lblFechaLimite.Size = new Size(120, 28);
            lblFechaLimite.TabIndex = 57;
            lblFechaLimite.Text = "Fecha Límite";
            // 
            // dtpFechaLimite
            // 
            dtpFechaLimite.Checked = false;
            dtpFechaLimite.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFechaLimite.Format = DateTimePickerFormat.Short;
            dtpFechaLimite.Location = new Point(387, 585);
            dtpFechaLimite.Name = "dtpFechaLimite";
            dtpFechaLimite.ShowCheckBox = true;
            dtpFechaLimite.Size = new Size(300, 34);
            dtpFechaLimite.TabIndex = 58;
            // 
            // FrmTarea
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(748, 803);
            Controls.Add(dtpFechaLimite);
            Controls.Add(lblFechaLimite);
            Controls.Add(lblInicioPrevisto);
            Controls.Add(dtpInicioPrevisto);
            Controls.Add(cboEstado);
            Controls.Add(lblEstado);
            Controls.Add(cboPrioridad);
            Controls.Add(lblPrioridad);
            Controls.Add(lblDescripcion);
            Controls.Add(txtDescripcion);
            Controls.Add(cboEmpleado);
            Controls.Add(btnGuardar);
            Controls.Add(btnCancelar);
            Controls.Add(lblEmpleadoAsignado);
            Controls.Add(lblArea);
            Controls.Add(txtArea);
            Controls.Add(lblTituloTarea);
            Controls.Add(txtTitulo);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblNuevaTarea);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "FrmTarea";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FrmTarea";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSubtitulo;
        private Label lblNuevaTarea;
        private ComboBox cboEmpleado;
        private Button btnGuardar;
        private Button btnCancelar;
        private Label lblEmpleadoAsignado;
        private Label lblTituloTarea;
        private TextBox txtTitulo;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private Label lblArea;
        private TextBox txtArea;
        private ComboBox cboPrioridad;
        private Label lblPrioridad;
        private ComboBox cboEstado;
        private Label lblEstado;
        private DateTimePicker dtpInicioPrevisto;
        private Label lblInicioPrevisto;
        private Label lblFechaLimite;
        private DateTimePicker dtpFechaLimite;
    }
}