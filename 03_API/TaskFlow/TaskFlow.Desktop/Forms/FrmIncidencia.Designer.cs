namespace TaskFlow.Desktop.Forms
{
    partial class FrmIncidencia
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
            cboTareaRelacionada = new ComboBox();
            lblTareaRelacionada = new Label();
            cboResponsable = new ComboBox();
            lblResponsable = new Label();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            cboPrioridad = new ComboBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            lblPrioridad = new Label();
            lblEstado = new Label();
            lblTituloIncidencia = new Label();
            txtTitulo = new TextBox();
            lblSubtitulo = new Label();
            lblNuevaIncidencia = new Label();
            cbEstado = new ComboBox();
            lblDescripcionResolucion = new Label();
            txtResolucion = new TextBox();
            lblInstruccion = new Label();
            SuspendLayout();
            // 
            // cboTareaRelacionada
            // 
            cboTareaRelacionada.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTareaRelacionada.Font = new Font("Segoe UI", 10F);
            cboTareaRelacionada.FormattingEnabled = true;
            cboTareaRelacionada.Location = new Point(387, 495);
            cboTareaRelacionada.Name = "cboTareaRelacionada";
            cboTareaRelacionada.Size = new Size(311, 36);
            cboTareaRelacionada.TabIndex = 74;
            // 
            // lblTareaRelacionada
            // 
            lblTareaRelacionada.AutoSize = true;
            lblTareaRelacionada.Font = new Font("Segoe UI", 10F);
            lblTareaRelacionada.Location = new Point(387, 456);
            lblTareaRelacionada.Name = "lblTareaRelacionada";
            lblTareaRelacionada.Size = new Size(163, 28);
            lblTareaRelacionada.TabIndex = 73;
            lblTareaRelacionada.Text = "Tarea relacionada";
            // 
            // cboResponsable
            // 
            cboResponsable.DropDownStyle = ComboBoxStyle.DropDownList;
            cboResponsable.Font = new Font("Segoe UI", 10F);
            cboResponsable.FormattingEnabled = true;
            cboResponsable.Location = new Point(33, 495);
            cboResponsable.Name = "cboResponsable";
            cboResponsable.Size = new Size(311, 36);
            cboResponsable.TabIndex = 72;
            // 
            // lblResponsable
            // 
            lblResponsable.AutoSize = true;
            lblResponsable.Font = new Font("Segoe UI", 10F);
            lblResponsable.Location = new Point(33, 456);
            lblResponsable.Name = "lblResponsable";
            lblResponsable.Size = new Size(121, 28);
            lblResponsable.TabIndex = 71;
            lblResponsable.Text = "Responsable";
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 10F);
            lblDescripcion.Location = new Point(33, 207);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(127, 28);
            lblDescripcion.TabIndex = 70;
            lblDescripcion.Text = "Descripción *";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Font = new Font("Segoe UI", 10F);
            txtDescripcion.Location = new Point(33, 248);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.Size = new Size(665, 101);
            txtDescripcion.TabIndex = 69;
            // 
            // cboPrioridad
            // 
            cboPrioridad.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPrioridad.Font = new Font("Segoe UI", 10F);
            cboPrioridad.FormattingEnabled = true;
            cboPrioridad.Location = new Point(33, 407);
            cboPrioridad.Name = "cboPrioridad";
            cboPrioridad.Size = new Size(311, 36);
            cboPrioridad.TabIndex = 68;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = SystemColors.HotTrack;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = SystemColors.ControlLightLight;
            btnGuardar.Location = new Point(503, 713);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(195, 58);
            btnGuardar.TabIndex = 67;
            btnGuardar.Text = "Guardar Incidencia";
            btnGuardar.UseVisualStyleBackColor = true;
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
            btnCancelar.Location = new Point(380, 713);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(117, 58);
            btnCancelar.TabIndex = 66;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // lblPrioridad
            // 
            lblPrioridad.AutoSize = true;
            lblPrioridad.Font = new Font("Segoe UI", 10F);
            lblPrioridad.Location = new Point(33, 368);
            lblPrioridad.Name = "lblPrioridad";
            lblPrioridad.Size = new Size(106, 28);
            lblPrioridad.TabIndex = 65;
            lblPrioridad.Text = "Prioridad *";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 10F);
            lblEstado.Location = new Point(387, 368);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(71, 28);
            lblEstado.TabIndex = 64;
            lblEstado.Text = "Estado";
            // 
            // lblTituloIncidencia
            // 
            lblTituloIncidencia.AutoSize = true;
            lblTituloIncidencia.Font = new Font("Segoe UI", 10F);
            lblTituloIncidencia.Location = new Point(33, 119);
            lblTituloIncidencia.Name = "lblTituloIncidencia";
            lblTituloIncidencia.Size = new Size(214, 28);
            lblTituloIncidencia.TabIndex = 62;
            lblTituloIncidencia.Text = "Título de la incidencia *";
            // 
            // txtTitulo
            // 
            txtTitulo.Font = new Font("Segoe UI", 10F);
            txtTitulo.Location = new Point(33, 160);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(665, 34);
            txtTitulo.TabIndex = 61;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitulo.Location = new Point(21, 66);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(432, 28);
            lblSubtitulo.TabIndex = 60;
            lblSubtitulo.Text = "Registra y gestiona una incidencia de la empresa";
            // 
            // lblNuevaIncidencia
            // 
            lblNuevaIncidencia.AutoSize = true;
            lblNuevaIncidencia.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNuevaIncidencia.Location = new Point(21, 18);
            lblNuevaIncidencia.Name = "lblNuevaIncidencia";
            lblNuevaIncidencia.Size = new Size(233, 38);
            lblNuevaIncidencia.TabIndex = 59;
            lblNuevaIncidencia.Text = "Nueva Incidencia";
            // 
            // cbEstado
            // 
            cbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cbEstado.Font = new Font("Segoe UI", 10F);
            cbEstado.FormattingEnabled = true;
            cbEstado.Location = new Point(387, 407);
            cbEstado.Name = "cbEstado";
            cbEstado.Size = new Size(311, 36);
            cbEstado.TabIndex = 79;
            // 
            // lblDescripcionResolucion
            // 
            lblDescripcionResolucion.AutoSize = true;
            lblDescripcionResolucion.Font = new Font("Segoe UI", 10F);
            lblDescripcionResolucion.Location = new Point(33, 545);
            lblDescripcionResolucion.Name = "lblDescripcionResolucion";
            lblDescripcionResolucion.Size = new Size(256, 28);
            lblDescripcionResolucion.TabIndex = 81;
            lblDescripcionResolucion.Text = "Descripción de la resolución";
            // 
            // txtResolucion
            // 
            txtResolucion.Font = new Font("Segoe UI", 10F);
            txtResolucion.Location = new Point(33, 586);
            txtResolucion.Multiline = true;
            txtResolucion.Name = "txtResolucion";
            txtResolucion.ScrollBars = ScrollBars.Vertical;
            txtResolucion.Size = new Size(665, 101);
            txtResolucion.TabIndex = 80;
            // 
            // lblInstruccion
            // 
            lblInstruccion.AutoSize = true;
            lblInstruccion.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInstruccion.Location = new Point(33, 693);
            lblInstruccion.Name = "lblInstruccion";
            lblInstruccion.Size = new Size(313, 21);
            lblInstruccion.TabIndex = 82;
            lblInstruccion.Text = "Obligatoria cuando el estado sea RESUELTA.";
            // 
            // FrmIncidencia
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(748, 803);
            Controls.Add(lblInstruccion);
            Controls.Add(lblDescripcionResolucion);
            Controls.Add(txtResolucion);
            Controls.Add(cbEstado);
            Controls.Add(cboTareaRelacionada);
            Controls.Add(lblTareaRelacionada);
            Controls.Add(cboResponsable);
            Controls.Add(lblResponsable);
            Controls.Add(lblDescripcion);
            Controls.Add(txtDescripcion);
            Controls.Add(cboPrioridad);
            Controls.Add(btnGuardar);
            Controls.Add(btnCancelar);
            Controls.Add(lblPrioridad);
            Controls.Add(lblEstado);
            Controls.Add(lblTituloIncidencia);
            Controls.Add(txtTitulo);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblNuevaIncidencia);
            Name = "FrmIncidencia";
            Text = "FrmIncidencia";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox cboTareaRelacionada;
        private Label lblTareaRelacionada;
        private ComboBox cboResponsable;
        private Label lblResponsable;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private ComboBox cboPrioridad;
        private Button btnGuardar;
        private Button btnCancelar;
        private Label lblPrioridad;
        private Label lblEstado;
        private Label lblTituloIncidencia;
        private TextBox txtTitulo;
        private Label lblSubtitulo;
        private Label lblNuevaIncidencia;
        private ComboBox cbEstado;
        private Label lblDescripcionResolucion;
        private TextBox txtResolucion;
        private Label lblInstruccion;
    }
}