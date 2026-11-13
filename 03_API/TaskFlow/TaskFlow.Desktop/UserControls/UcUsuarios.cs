using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Windows.Forms;
using TaskFlow.Desktop.DTOs;


namespace TaskFlow.Desktop
{
    public partial class UcUsuarios : UserControl
    {
        private readonly HttpClient _httpClient;

        private List<DTOs.UsuarioDto> _usuarios = new();


        public UcUsuarios()
        {
            InitializeComponent();

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7023/")
            };

            if (SesionUsuario.UsuarioActual != null)
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        SesionUsuario.UsuarioActual.Token
                    );
            }

        }
        private async Task CargarUsuariosAsync()
        {
            try
            {
                _usuarios = await _httpClient.GetFromJsonAsync<List<DTOs.UsuarioDto>>(
                "api/usuarios"
                ) ?? new();

                dgvUsuarios.DataSource = _usuarios;
                dgvUsuarios.Columns["IdUsuario"]!.Visible = false;
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    $"Error al cargar los usuarios: {ex.Message}",
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            ActualizarContador();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            await CargarUsuariosAsync();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string busqueda = txtBuscar.Text.Trim();

            var filtrados = _usuarios
                .Where(u =>
                    u.Nombre.Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                    u.Apellidos.Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                    u.Correo.Contains(busqueda, StringComparison.OrdinalIgnoreCase))
                .ToList();

            dgvUsuarios.DataSource = filtrados;
            ActualizarContador();
        }

        private async void btnNuevoUsuario_Click(object sender, EventArgs e)
        {
            using (FrmUsuario formulario = new FrmUsuario())
            {
                if (formulario.ShowDialog(this) == DialogResult.OK)
                {
                    await CargarUsuariosAsync();
                }
            }
        }

        private async void dgvUsuarios_CellDoubleClick(
            object sender, DataGridViewCellEventArgs e)
        {
            // Evitar que se abra al pulsar sobre la cabecera
            if (e.RowIndex < 0)
                return;

            // Seleccionar la fila sobre la que se hizo doble clic
            dgvUsuarios.ClearSelection();
            dgvUsuarios.Rows[e.RowIndex].Selected = true;

            // Abrir el formulario de edición
            await EditarUsuarioAsync();
        }

        private void ActualizarContador()
        {
            int total = dgvUsuarios.Rows.Count;
            int seleccionados = dgvUsuarios.SelectedRows.Count;

            string textoSeleccionados = seleccionados == 1
                ? "seleccionado"
                : "seleccionados";

            lblContadorUsuarios.Text =
                $"{total} usuarios · {seleccionados} {textoSeleccionados}";
        }

        private void dgvUsuarios_SelectionChanged(object sender, EventArgs e)
        {
            ActualizarContador();

            bool haySeleccion = dgvUsuarios.SelectedRows.Count == 1;

            btnEditarUsuario.Enabled = haySeleccion;
            btnCambiarEstado.Enabled = haySeleccion;

            if (!haySeleccion)
                return;

            UsuarioDto usuario = (UsuarioDto)dgvUsuarios.SelectedRows[0].DataBoundItem;

            if (usuario.Activo)
            {
                btnCambiarEstado.Text = "Desactivar";
                btnCambiarEstado.BackColor = Color.Firebrick;
            }
            else
            {
                btnCambiarEstado.Text = "Activar";
                btnCambiarEstado.BackColor = Color.ForestGreen;
            }
        }

        private async Task EditarUsuarioAsync()
        {
            // Comprobar que hay un usuario seleccionado
            if (dgvUsuarios.SelectedRows.Count == 0)
                return;

            // Obtener el usuario seleccionado
            UsuarioDto usuario =
                (UsuarioDto)dgvUsuarios.SelectedRows[0].DataBoundItem;

            // Abrir el formulario en modo edición
            using (FrmUsuario formulario = new FrmUsuario(usuario))
            {
                if (formulario.ShowDialog(this) == DialogResult.OK)
                {
                    // Actualizar el listado después de guardar
                    await CargarUsuariosAsync();
                }
            }
        }

        private async void btnEditarUsuario_Click(object sender, EventArgs e)
        {
            await EditarUsuarioAsync();
        }


        private async void btnCambiarEstado_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.SelectedRows.Count != 1)
                return;

            UsuarioDto usuario = (UsuarioDto)dgvUsuarios.SelectedRows[0].DataBoundItem;

            string accion = usuario.Activo ? "desactivar" : "activar";

            DialogResult respuesta = MessageBox.Show(
                $"¿Seguro que deseas {accion} a {usuario.Nombre} {usuario.Apellidos}?",
                "Confirmar cambio de estado",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            ActualizarUsuarioDto datos = new ActualizarUsuarioDto
            {
                Nombre = usuario.Nombre,
                Apellidos = usuario.Apellidos,
                Correo = usuario.Correo,
                Telefono = usuario.Telefono,
                Departamento = usuario.Departamento,
                Puesto = usuario.Puesto,
                Rol = usuario.Rol,
                Activo = !usuario.Activo
            };

            try
            {
                HttpResponseMessage respuestaApi =
                    await _httpClient.PutAsJsonAsync($"api/usuarios/{usuario.IdUsuario}", datos);

                if (respuestaApi.IsSuccessStatusCode)
                {
                    await CargarUsuariosAsync();
                }
                else
                {
                    MessageBox.Show(
                        "No se pudo cambiar el estado del usuario.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    $"Error de conexión: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
