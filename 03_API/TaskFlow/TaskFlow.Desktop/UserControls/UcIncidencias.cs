using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using TaskFlow.Desktop.DTOs;
using TaskFlow.Desktop.Forms;

namespace TaskFlow.Desktop.UserControls
{
    public partial class UcIncidencias : UserControl
    {

        // Cliente para comunicarnos con la API REST
        private readonly HttpClient _httpClient;

        // Listas de incidencias y usuarios obtenidos de la API
        private List<IncidenciaDto> _incidencias = new();
        private List<UsuarioDto> _usuarios = new();
        public UcIncidencias()
        {
            InitializeComponent();

            // Dirección de nuestra API REST
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7023/")
            };

            // Añadir el token JWT del usuario autenticado
            if (SesionUsuario.UsuarioActual != null)
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        SesionUsuario.UsuarioActual.Token);
            }
        }


        private async Task CargarIncidenciasAsync()
        {
            try
            {
                // Obtener las incidencias desde nuestra API REST
                _incidencias = await _httpClient
                    .GetFromJsonAsync<List<IncidenciaDto>>("api/incidencias") ?? new();

                // Obtener los usuarios para mostrar sus nombres
                _usuarios = await _httpClient
                    .GetFromJsonAsync<List<UsuarioDto>>("api/usuarios") ?? new();

                ConfigurarFiltros();

                // Relacionar cada incidencia con su creador y responsable
                foreach (var incidencia in _incidencias)
                {
                    var creador = _usuarios.FirstOrDefault(
                        u => u.IdUsuario == incidencia.IdCreador);

                    if (creador != null)
                    {
                        incidencia.Creador =
                            $"{creador.Nombre} {creador.Apellidos}";
                    }

                    var responsable = _usuarios.FirstOrDefault(
                        u => u.IdUsuario == incidencia.IdResponsable);

                    incidencia.Responsable = responsable != null
                        ? $"{responsable.Nombre} {responsable.Apellidos}"
                        : "Sin asignar";
                }

                // Actualizar las estadísticas
                lblTotalIncidencias.Text = _incidencias.Count.ToString();

                lblAbiertas.Text = _incidencias.Count(
                    i => i.Estado == "ABIERTA").ToString();

                // Mostrar las incidencias en el DataGridView
                dgvIncidencias.DataSource = null;
                dgvIncidencias.DataSource = _incidencias;

                ConfigurarTabla();

                // Actualizar el contador del listado
                lblContadorIncidencias.Text = $"{_incidencias.Count} incidencias";
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    $"Error al cargar las incidencias: {ex.Message}",
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Cargar las incidencias al abrir esta pantalla
            await CargarIncidenciasAsync();
        }

        private void lblBuscarEmpleado_Click(object sender, EventArgs e)
        {

        }


        private void ConfigurarTabla()
        {
            dgvIncidencias.AutoGenerateColumns = true;
            dgvIncidencias.ReadOnly = true;
            dgvIncidencias.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvIncidencias.MultiSelect = false;
            dgvIncidencias.AllowUserToAddRows = false;

            dgvIncidencias.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Ocultar campos técnicos
            string[] columnasOcultas =
            {
                "IdIncidencia",
                "IdCreador",
                "IdResponsable",
                "IdTarea",
                "DescripcionResolucion",
                "FechaResolucion",
                "RutaFotografia"
            };

            foreach (string nombre in columnasOcultas)
            {
                if (dgvIncidencias.Columns.Contains(nombre))
                    dgvIncidencias.Columns[nombre].Visible = false;
            }

            // Encabezados más legibles
            dgvIncidencias.Columns["Titulo"].HeaderText = "Título";
            dgvIncidencias.Columns["Descripcion"].HeaderText = "Descripción";
            dgvIncidencias.Columns["Prioridad"].HeaderText = "Prioridad";
            dgvIncidencias.Columns["Estado"].HeaderText = "Estado";
            dgvIncidencias.Columns["FechaCreacion"].HeaderText = "Creación";
            dgvIncidencias.Columns["Creador"].HeaderText = "Creado por";
            dgvIncidencias.Columns["Responsable"].HeaderText = "Responsable";

            dgvIncidencias.Columns["FechaCreacion"]
                .DefaultCellStyle.Format = "dd/MM/yyyy";
        }


        private void ConfigurarFiltros()
        {
            // Filtro de estado
            cboEstado.Items.Clear();
            cboEstado.Items.AddRange(new string[]
            {
        "Todos los estados",
        "ABIERTA",
        "EN PROCESO",
        "RESUELTA"
            });
            cboEstado.SelectedIndex = 0;
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;

            // Filtro de prioridad
            cboPrioridad.Items.Clear();
            cboPrioridad.Items.AddRange(new string[]
            {
        "Todas las prioridades",
        "BAJA",
        "MEDIA",
        "ALTA"
            });
            cboPrioridad.SelectedIndex = 0;
            cboPrioridad.DropDownStyle = ComboBoxStyle.DropDownList;

            // Filtro de responsable
            cboResponsable.Items.Clear();
            cboResponsable.Items.Add("Todos los responsables");

            foreach (var usuario in _usuarios
                .Where(u => u.Activo)
                .OrderBy(u => u.Nombre))
            {
                cboResponsable.Items.Add(
                    $"{usuario.Nombre} {usuario.Apellidos}");
            }

            cboResponsable.SelectedIndex = 0;
            cboResponsable.DropDownStyle = ComboBoxStyle.DropDownList;
        }


        private void AplicarFiltros()
        {
            IEnumerable<IncidenciaDto> resultado = _incidencias;

            // Buscar por título o descripción
            string busqueda = txtBuscar.Text.Trim();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                resultado = resultado.Where(i =>
                    i.Titulo.Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                    i.Descripcion.Contains(busqueda, StringComparison.OrdinalIgnoreCase));
            }

            // Filtrar por estado
            if (cboEstado.SelectedIndex > 0)
            {
                string estado = cboEstado.SelectedItem!.ToString()!;

                resultado = resultado.Where(i => i.Estado == estado);
            }

            // Filtrar por prioridad
            if (cboPrioridad.SelectedIndex > 0)
            {
                string prioridad = cboPrioridad.SelectedItem!.ToString()!;

                resultado = resultado.Where(i => i.Prioridad == prioridad);
            }

            // Filtrar por responsable
            if (cboResponsable.SelectedIndex > 0)
            {
                string responsable = cboResponsable.SelectedItem!.ToString()!;

                resultado = resultado.Where(i => i.Responsable == responsable);
            }

            // Mostrar las incidencias filtradas
            var incidenciasFiltradas = resultado.ToList();

            dgvIncidencias.DataSource = null;
            dgvIncidencias.DataSource = incidenciasFiltradas;

            ConfigurarTabla();

            lblContadorIncidencias.Text =
                $"{incidenciasFiltradas.Count} incidencias";
        }


        private void Filtros_Changed(object? sender, EventArgs e)
        {
            AplicarFiltros();
        }


        private async void btnNuevaIncidencia_Click(object sender, EventArgs e)
        {
            using var formulario = new FrmIncidencia();

            if (formulario.ShowDialog(this) == DialogResult.OK)
            {
                // Actualizar el listado después de guardar
                await CargarIncidenciasAsync();
            }
        }


        private async void btnEditar_Click(object sender, EventArgs e)
        {
            // Comprobar que hay una incidencia seleccionada
            if (dgvIncidencias.CurrentRow?.DataBoundItem
                is not IncidenciaDto incidencia)
            {
                MessageBox.Show(
                    "Selecciona una incidencia para editar.",
                    "TaskFlow",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            // Abrir el formulario con los datos de la incidencia
            using var formulario = new FrmIncidencia(incidencia);

            if (formulario.ShowDialog(this) == DialogResult.OK)
            {
                // Actualizar el listado después de guardar
                await CargarIncidenciasAsync();
            }
        }


        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            // Comprobar que hay una incidencia seleccionada
            if (dgvIncidencias.CurrentRow?.DataBoundItem
                is not IncidenciaDto incidencia)
            {
                MessageBox.Show(
                    "Selecciona una incidencia para eliminar.",
                    "TaskFlow",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // Solicitar confirmación
            var confirmacion = MessageBox.Show(
                $"¿Seguro que deseas eliminar la incidencia?\n\n" +
                $"{incidencia.Titulo}\n\n" +
                "Esta acción no se puede deshacer.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirmacion != DialogResult.Yes)
                return;

            btnEliminar.Enabled = false;

            try
            {
                // Eliminar la incidencia mediante la API REST
                var respuesta = await _httpClient.DeleteAsync(
                    $"api/incidencias/{incidencia.IdIncidencia}");

                if (respuesta.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Incidencia eliminada correctamente.",
                        "TaskFlow",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Actualizar listado y estadísticas
                    await CargarIncidenciasAsync();
                }
                else
                {
                    string detalle =
                        await respuesta.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        $"No se pudo eliminar la incidencia.\n\n{detalle}",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    $"Error de conexión con la API:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnEliminar.Enabled = true;
            }
        }

    }
}
