using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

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
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            lblTitulo.Text = "Gestión de usuarios";
            lblBienvenida.Visible = false;

            pnlVista.Controls.Clear();

            UcUsuarios usuarios = new UcUsuarios();
            usuarios.Dock = DockStyle.Fill;

            pnlVista.Controls.Add(usuarios);
        }

        private void btnTareas_Click(object sender, EventArgs e)
        {
            lblTitulo.Text = "Gestión de tareas";

            lblBienvenida.Visible = false;

            pnlVista.Controls.Clear();
        }

        private void btnIncidencias_Click(object sender, EventArgs e)
        {
            lblTitulo.Text = "Gestión de incidencias";

            lblBienvenida.Visible = false;

            pnlVista.Controls.Clear();
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            lblTitulo.Text = "Panel principal";

            pnlVista.Controls.Clear();

            lblBienvenida.Visible = true;
        }
    }
}
