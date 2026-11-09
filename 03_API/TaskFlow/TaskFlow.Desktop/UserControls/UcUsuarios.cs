using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Windows.Forms;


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
    }
}
