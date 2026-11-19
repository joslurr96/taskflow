
using System.Net.Http.Headers;
using System.Net.Http.Json;
using TaskFlow.Desktop.DTOs;

namespace TaskFlow.Desktop.UserControls
{
    public partial class UcInicio : UserControl
    {
        private readonly HttpClient _httpClient;

        public UcInicio()
        {
            InitializeComponent();

            // Configurar la conexión con nuestra API REST.
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7023/")
            };

            // Añadir el token JWT del usuario autenticado.
            if (SesionUsuario.UsuarioActual != null)
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        SesionUsuario.UsuarioActual.Token);
                lblBienvenida.Text =
                        $"Bienvenido, {SesionUsuario.UsuarioActual.Nombre} {SesionUsuario.UsuarioActual.Apellidos}";
            }
        }

        // Cargar las estadísticas al abrir la pantalla.
        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            await CargarEstadisticasAsync();
        }

        private async Task CargarEstadisticasAsync()
        {
            try
            {
                // Obtener usuarios, tareas e incidencias desde la API.
                var usuarios = await _httpClient
                    .GetFromJsonAsync<List<UsuarioDto>>("api/usuarios")
                    ?? new();

                var tareas = await _httpClient
                    .GetFromJsonAsync<List<TareaDto>>("api/tareas")
                    ?? new();

                // Utilizamos la respuesta JSON para consultar
                // el estado de las incidencias.
                var incidencias = await _httpClient
                    .GetFromJsonAsync<List<System.Text.Json.JsonElement>>(
                        "api/incidencias")
                    ?? new();

                // Usuarios activos.
                lblTotalUsuarios.Text = usuarios
                    .Count(u => u.Activo)
                    .ToString();

                // Tareas pendientes.
                lblTareasPendientes.Text = tareas
                    .Count(t => t.Estado == "PENDIENTE")
                    .ToString();

                // Tareas en proceso.
                lblTareasEnProceso.Text = tareas
                    .Count(t => t.Estado == "EN PROCESO")
                    .ToString();

                // Incidencias abiertas.
                lblIncidenciasAbiertas.Text = incidencias
                    .Count(i =>
                        i.TryGetProperty("estado", out var estado) &&
                        estado.GetString() == "ABIERTA")
                    .ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"No se pudieron cargar las estadísticas.\n\n{ex.Message}",
                    "TaskFlow",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

      
    }
}
