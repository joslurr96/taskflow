namespace TaskFlow.Desktop.UserControls
{
    partial class UcInicio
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
            lblBienvenida = new Label();
            lblTitulo = new Label();
            pnlPendientes = new Panel();
            lblTareasEnProceso = new Label();
            lblEnProceso = new Label();
            pnlUsuarios = new Panel();
            lblTotalUsuarios = new Label();
            lblUsuariosActivos = new Label();
            pnlIncidencias = new Panel();
            lblIncidenciasAbiertas = new Label();
            lblIncidenciasTitulo = new Label();
            pnlEnProceso = new Panel();
            lblTareasPendientes = new Label();
            lblPendientes = new Label();
            pnlPendientes.SuspendLayout();
            pnlUsuarios.SuspendLayout();
            pnlIncidencias.SuspendLayout();
            pnlEnProceso.SuspendLayout();
            SuspendLayout();
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.BackColor = Color.Transparent;
            lblBienvenida.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBienvenida.ForeColor = Color.FromArgb(110, 120, 135);
            lblBienvenida.Location = new Point(65, 104);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(230, 30);
            lblBienvenida.TabIndex = 35;
            lblBienvenida.Text = "Bienvenido a TaskFlow";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.FromArgb(45, 55, 72);
            lblTitulo.Location = new Point(65, 39);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(287, 54);
            lblTitulo.TabIndex = 34;
            lblTitulo.Text = "Panel principal";
            // 
            // pnlPendientes
            // 
            pnlPendientes.BackColor = Color.White;
            pnlPendientes.BorderStyle = BorderStyle.FixedSingle;
            pnlPendientes.Controls.Add(lblTareasEnProceso);
            pnlPendientes.Controls.Add(lblEnProceso);
            pnlPendientes.Location = new Point(451, 170);
            pnlPendientes.Name = "pnlPendientes";
            pnlPendientes.Size = new Size(376, 107);
            pnlPendientes.TabIndex = 39;
            // 
            // lblTareasEnProceso
            // 
            lblTareasEnProceso.AutoSize = true;
            lblTareasEnProceso.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTareasEnProceso.ForeColor = Color.MidnightBlue;
            lblTareasEnProceso.Location = new Point(14, 46);
            lblTareasEnProceso.Name = "lblTareasEnProceso";
            lblTareasEnProceso.Size = new Size(40, 48);
            lblTareasEnProceso.TabIndex = 18;
            lblTareasEnProceso.Text = "0";
            // 
            // lblEnProceso
            // 
            lblEnProceso.AutoSize = true;
            lblEnProceso.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEnProceso.ForeColor = Color.SlateGray;
            lblEnProceso.Location = new Point(14, 16);
            lblEnProceso.Name = "lblEnProceso";
            lblEnProceso.Size = new Size(156, 30);
            lblEnProceso.TabIndex = 17;
            lblEnProceso.Text = "Tareas abiertas";
            // 
            // pnlUsuarios
            // 
            pnlUsuarios.BackColor = Color.White;
            pnlUsuarios.BorderStyle = BorderStyle.FixedSingle;
            pnlUsuarios.Controls.Add(lblTotalUsuarios);
            pnlUsuarios.Controls.Add(lblUsuariosActivos);
            pnlUsuarios.Location = new Point(65, 170);
            pnlUsuarios.Name = "pnlUsuarios";
            pnlUsuarios.Size = new Size(376, 107);
            pnlUsuarios.TabIndex = 38;
            // 
            // lblTotalUsuarios
            // 
            lblTotalUsuarios.AutoSize = true;
            lblTotalUsuarios.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalUsuarios.ForeColor = Color.MidnightBlue;
            lblTotalUsuarios.Location = new Point(14, 46);
            lblTotalUsuarios.Name = "lblTotalUsuarios";
            lblTotalUsuarios.Size = new Size(40, 48);
            lblTotalUsuarios.TabIndex = 18;
            lblTotalUsuarios.Text = "0";
            // 
            // lblUsuariosActivos
            // 
            lblUsuariosActivos.AutoSize = true;
            lblUsuariosActivos.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsuariosActivos.ForeColor = Color.SlateGray;
            lblUsuariosActivos.Location = new Point(14, 16);
            lblUsuariosActivos.Name = "lblUsuariosActivos";
            lblUsuariosActivos.Size = new Size(167, 30);
            lblUsuariosActivos.TabIndex = 17;
            lblUsuariosActivos.Text = "Usuarios activos";
            // 
            // pnlIncidencias
            // 
            pnlIncidencias.BackColor = Color.White;
            pnlIncidencias.BorderStyle = BorderStyle.FixedSingle;
            pnlIncidencias.Controls.Add(lblIncidenciasAbiertas);
            pnlIncidencias.Controls.Add(lblIncidenciasTitulo);
            pnlIncidencias.Location = new Point(451, 305);
            pnlIncidencias.Name = "pnlIncidencias";
            pnlIncidencias.Size = new Size(376, 107);
            pnlIncidencias.TabIndex = 41;
            // 
            // lblIncidenciasAbiertas
            // 
            lblIncidenciasAbiertas.AutoSize = true;
            lblIncidenciasAbiertas.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIncidenciasAbiertas.ForeColor = Color.MidnightBlue;
            lblIncidenciasAbiertas.Location = new Point(14, 46);
            lblIncidenciasAbiertas.Name = "lblIncidenciasAbiertas";
            lblIncidenciasAbiertas.Size = new Size(40, 48);
            lblIncidenciasAbiertas.TabIndex = 18;
            lblIncidenciasAbiertas.Text = "0";
            // 
            // lblIncidenciasTitulo
            // 
            lblIncidenciasTitulo.AutoSize = true;
            lblIncidenciasTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIncidenciasTitulo.ForeColor = Color.SlateGray;
            lblIncidenciasTitulo.Location = new Point(14, 16);
            lblIncidenciasTitulo.Name = "lblIncidenciasTitulo";
            lblIncidenciasTitulo.Size = new Size(200, 30);
            lblIncidenciasTitulo.TabIndex = 17;
            lblIncidenciasTitulo.Text = "Incidencias abiertas";
            // 
            // pnlEnProceso
            // 
            pnlEnProceso.BackColor = Color.White;
            pnlEnProceso.BorderStyle = BorderStyle.FixedSingle;
            pnlEnProceso.Controls.Add(lblTareasPendientes);
            pnlEnProceso.Controls.Add(lblPendientes);
            pnlEnProceso.Location = new Point(65, 305);
            pnlEnProceso.Name = "pnlEnProceso";
            pnlEnProceso.Size = new Size(376, 107);
            pnlEnProceso.TabIndex = 40;
            // 
            // lblTareasPendientes
            // 
            lblTareasPendientes.AutoSize = true;
            lblTareasPendientes.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTareasPendientes.ForeColor = Color.MidnightBlue;
            lblTareasPendientes.Location = new Point(14, 46);
            lblTareasPendientes.Name = "lblTareasPendientes";
            lblTareasPendientes.Size = new Size(40, 48);
            lblTareasPendientes.TabIndex = 18;
            lblTareasPendientes.Text = "0";
            // 
            // lblPendientes
            // 
            lblPendientes.AutoSize = true;
            lblPendientes.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPendientes.ForeColor = Color.SlateGray;
            lblPendientes.Location = new Point(14, 16);
            lblPendientes.Name = "lblPendientes";
            lblPendientes.Size = new Size(187, 30);
            lblPendientes.TabIndex = 17;
            lblPendientes.Text = "Tareas pendientes";
            // 
            // UcInicio
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlIncidencias);
            Controls.Add(pnlPendientes);
            Controls.Add(pnlEnProceso);
            Controls.Add(pnlUsuarios);
            Controls.Add(lblBienvenida);
            Controls.Add(lblTitulo);
            Name = "UcInicio";
            Size = new Size(900, 1100);
            pnlPendientes.ResumeLayout(false);
            pnlPendientes.PerformLayout();
            pnlUsuarios.ResumeLayout(false);
            pnlUsuarios.PerformLayout();
            pnlIncidencias.ResumeLayout(false);
            pnlIncidencias.PerformLayout();
            pnlEnProceso.ResumeLayout(false);
            pnlEnProceso.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBienvenida;
        private Label lblTitulo;
        private Panel pnlPendientes;
        private Label lblTareasEnProceso;
        private Label lblEnProceso;
        private Panel pnlUsuarios;
        private Label lblTotalUsuarios;
        private Label lblUsuariosActivos;
        private Panel pnlIncidencias;
        private Label lblIncidenciasAbiertas;
        private Label lblIncidenciasTitulo;
        private Panel pnlEnProceso;
        private Label lblTareasPendientes;
        private Label lblPendientes;
    }
}
