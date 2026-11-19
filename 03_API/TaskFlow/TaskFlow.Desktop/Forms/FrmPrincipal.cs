using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TaskFlow.Desktop.UserControls;

namespace TaskFlow.Desktop
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();

            if (SesionUsuario.UsuarioActual != null)
            {
                lblBienvenida.Text =
                    $"Bienvenido, {SesionUsuario.UsuarioActual.Nombre} {SesionUsuario.UsuarioActual.Apellidos}";
            }

            // Mostrar automáticamente la pantalla Inicio.
            Shown += (sender, e) => btnInicio_Click(sender, e);
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            // Ocultar el encabezado del formulario principal
            lblTitulo.Visible = false;
            lblBienvenida.Visible = false;

            // Limpiar el contenido anterior
            pnlVista.Controls.Clear();

            // Mostrar la gestión de usuarios
            UcUsuarios usuarios = new UcUsuarios();
            usuarios.Dock = DockStyle.Fill;

            pnlVista.Controls.Add(usuarios);
        }

        private void btnTareas_Click(object sender, EventArgs e)
        {
            lblTitulo.Visible = true;
            lblTitulo.Text = "Gestión de tareas";

            lblBienvenida.Visible = false;

            pnlVista.Controls.Clear();

            UcTareas tareas = new UcTareas();
            tareas.Dock = DockStyle.Fill;

            pnlVista.Controls.Add(tareas);
        }

        private void btnIncidencias_Click(object sender, EventArgs e)
        {
            // Limpiar la vista actual
            pnlVista.Controls.Clear();

            // Crear el control de gestión de incidencias
            var ucIncidencias = new UcIncidencias();

            // Ocupar todo el espacio disponible
            ucIncidencias.Dock = DockStyle.Fill;

            // Mostrar la pantalla
            pnlVista.Controls.Add(ucIncidencias);

            // Ocultar el título general porque el UserControl tiene el suyo
            lblTitulo.Visible = false;
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            lblTitulo.Visible = false;
            lblBienvenida.Visible = false;

            pnlVista.Controls.Clear();

            UcInicio inicio = new UcInicio();
            inicio.Dock = DockStyle.Fill;

            pnlVista.Controls.Add(inicio);
        }
    }
}