
using System.Net.Http.Headers;
using System.Net.Http.Json;
using TaskFlow.Desktop.DTOs;
using TaskFlow.Desktop.Forms;

namespace TaskFlow.Desktop.UserControls
{
    public partial class UcTareas : UserControl
    {
        // ============================================================
        // 1. VARIABLES DE LA CLASE
        // ============================================================

        // Cliente HTTP utilizado para comunicarnos con la API REST.
        private readonly HttpClient _httpClient;

        // Listas que almacenan los datos obtenidos desde la API.
        private List<TareaDto> _tareas = new();
        private List<UsuarioDto> _empleados = new();

        // Evita ejecutar filtros mientras se configuran los ComboBox.
        private bool _configurandoFiltros = false;


        // ============================================================
        // 2. CONSTRUCTOR
        // ============================================================

        public UcTareas()
        {
            InitializeComponent();

            // Dirección de nuestra API REST.
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(ApiConfig.BaseUrl)
            };

            // Añadir el token JWT del usuario que ha iniciado sesión.
            if (SesionUsuario.UsuarioActual != null)
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        SesionUsuario.UsuarioActual.Token);
            }
        }


        // ============================================================
        // 3. CARGA INICIAL DEL USERCONTROL
        // ============================================================

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Cargar las tareas cuando se abre esta pantalla.
            await CargarTareasAsync();
        }


        // ============================================================
        // 4. OBTENER TAREAS Y EMPLEADOS DESDE LA API
        // ============================================================

        private async Task CargarTareasAsync()
        {
            try
            {
                // Obtener todas las tareas visibles para el administrador.
                _tareas = await _httpClient
                    .GetFromJsonAsync<List<TareaDto>>("api/tareas") ?? new();

                // Obtener los usuarios registrados.
                var usuarios = await _httpClient
                    .GetFromJsonAsync<List<UsuarioDto>>("api/usuarios") ?? new();

				// Obtener las incidencias para relacionarlas con las tareas.
				var incidencias = await _httpClient
					.GetFromJsonAsync<List<IncidenciaDto>>("api/incidencias") ?? new();

				// Nos quedamos con los usuarios que tienen rol EMPLEADO.
				// Los ordenamos alfabéticamente por nombre y apellidos.
				_empleados = usuarios
                    .Where(u => u.Rol == "EMPLEADO")
                    .OrderBy(u => u.Nombre)
                    .ThenBy(u => u.Apellidos)
                    .ToList();

                // Relacionar cada tarea con el nombre de su empleado.
                foreach (var tarea in _tareas)
                {
                    var empleado = _empleados.FirstOrDefault(
                        u => u.IdUsuario == tarea.IdAsignado);

                    if (empleado != null)
                    {
                        tarea.EmpleadoAsignado =
                            $"{empleado.Nombre} {empleado.Apellidos}";
                    }

					// Contar las incidencias vinculadas a esta tarea.
					tarea.NumeroIncidencias = incidencias.Count(
						i => i.IdTarea == tarea.IdTarea);
				}

                // Actualizar las tarjetas de estadísticas.
                lblTotalTareas.Text = _tareas.Count.ToString();

                lblPendientes.Text = _tareas.Count(
                    t => t.Estado == "PENDIENTE").ToString();

                // Preparar los filtros de búsqueda.
                ConfigurarFiltros();

                // Mostrar las tareas en el DataGridView.
                dgvTareas.DataSource = _tareas;

                // Aplicar la configuración visual de las columnas.
                ConfigurarColumnas();

                // Actualizar el contador del listado.
                lblContadorTareas.Text = $"{_tareas.Count} tareas";
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    $"Error al cargar las tareas: {ex.Message}",
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // ============================================================
        // 5. CONFIGURACIÓN DE LOS FILTROS
        // ============================================================

        private void ConfigurarFiltros()
        {
            // Evitar que los eventos de los ComboBox filtren
            // mientras estamos cargando sus opciones.
            _configurandoFiltros = true;

            // --------------------------------------------------------
            // FILTRO POR ESTADO
            // --------------------------------------------------------

            cboEstado.Items.Clear();

            cboEstado.Items.AddRange(new object[]
            {
                "Todos los estados",
                "PENDIENTE",
                "EN PROGRESO",
                "COMPLETADA"
            });

            cboEstado.SelectedIndex = 0;


            // --------------------------------------------------------
            // FILTRO POR PRIORIDAD
            // --------------------------------------------------------

            cboPrioridad.Items.Clear();

            cboPrioridad.Items.AddRange(new object[]
            {
                "Todas las prioridades",
                "BAJA",
                "MEDIA",
                "ALTA"
            });

            cboPrioridad.SelectedIndex = 0;


            // --------------------------------------------------------
            // FILTRO POR ÁREA
            // --------------------------------------------------------

            cboArea.Items.Clear();
            cboArea.Items.Add("Todas las áreas");

            // Obtener únicamente áreas que tengan un valor válido
            var areas = _tareas
                .Select(t => t.Area)
                .Where(a => !string.IsNullOrWhiteSpace(a))
                .Distinct()
                .OrderBy(a => a);

            foreach (string area in areas)
            {
                cboArea.Items.Add(area);
            }

            cboArea.SelectedIndex = 0;


            // --------------------------------------------------------
            // FILTRO POR EMPLEADO
            // --------------------------------------------------------

            cboEmpleado.DataSource = null;

            // Añadir la opción general y después los empleados.
            // IdUsuario = 0 significa que no filtramos por empleado.
            var opcionesEmpleados = new[]
            {
                new
                {
                    IdUsuario = 0,
                    NombreCompleto = "Todos los empleados"
                }
            }
            .Concat(_empleados.Select(u => new
            {
                u.IdUsuario,
                NombreCompleto = $"{u.Nombre} {u.Apellidos}"
            }))
            .ToList();

            // Texto visible en el desplegable.
            cboEmpleado.DisplayMember = "NombreCompleto";

            // Identificador utilizado para filtrar las tareas.
            cboEmpleado.ValueMember = "IdUsuario";

            cboEmpleado.DataSource = opcionesEmpleados;
            cboEmpleado.SelectedIndex = 0;

            // Ya podemos permitir que los filtros funcionen.
            _configurandoFiltros = false;
        }


        // ============================================================
        // 6. FILTRAR LAS TAREAS
        // ============================================================

        private void FiltrarTareas()
        {
            // No filtrar mientras se inicializan los ComboBox.
            if (_configurandoFiltros)
                return;

            // Obtener los valores seleccionados por el administrador.
            string texto = txtBuscar.Text.Trim();

            string estado =
                cboEstado.SelectedItem?.ToString() ?? "";

            string prioridad =
                cboPrioridad.SelectedItem?.ToString() ?? "";

            string area =
                cboArea.SelectedItem?.ToString() ?? "";

            int idEmpleado =
                cboEmpleado.SelectedValue is int id ? id : 0;


            // Aplicar todos los filtros simultáneamente.
            var tareasFiltradas = _tareas
                .Where(t =>

                    // Buscar por título, descripción o área.
                    (
                        t.Titulo.Contains(
                            texto, StringComparison.OrdinalIgnoreCase)

                        || (t.Descripcion?.Contains(
                            texto, StringComparison.OrdinalIgnoreCase) ?? false)

                        || t.Area.Contains(
                            texto, StringComparison.OrdinalIgnoreCase)
                    )

                    // Filtrar por estado.
                    && (estado == "" ||
                        estado == "Todos los estados" ||
                        t.Estado == estado)

                    // Filtrar por prioridad.
                    && (prioridad == "" ||
                        prioridad == "Todas las prioridades" ||
                        t.Prioridad == prioridad)

                    // Filtrar por área.
                    && (area == "" ||
                        area == "Todas las áreas" ||
                        t.Area == area)

                    // Filtrar por empleado asignado.
                    && (idEmpleado == 0 ||
                        t.IdAsignado == idEmpleado)
                )
                .ToList();


            // Actualizar la tabla con las tareas filtradas.
            dgvTareas.DataSource = null;
            dgvTareas.DataSource = tareasFiltradas;

            // Mantener la configuración de las columnas.
            ConfigurarColumnas();

            // Mostrar cuántas tareas cumplen los filtros.
            lblContadorTareas.Text =
                $"{tareasFiltradas.Count} tareas";
        }


        // ============================================================
        // 7. CONFIGURACIÓN VISUAL DEL DATAGRIDVIEW
        // ============================================================

        private void ConfigurarColumnas()
        {
            // Ocultar identificadores internos de la base de datos.
            dgvTareas.Columns[nameof(TareaDto.IdTarea)]!.Visible = false;
            dgvTareas.Columns[nameof(TareaDto.IdCreador)]!.Visible = false;
            dgvTareas.Columns[nameof(TareaDto.IdAsignado)]!.Visible = false;


            // Cambiar los encabezados por nombres más descriptivos.
            dgvTareas.Columns[nameof(TareaDto.Titulo)]!
                .HeaderText = "Título";

            dgvTareas.Columns[nameof(TareaDto.Descripcion)]!
                .HeaderText = "Descripción";

            dgvTareas.Columns[nameof(TareaDto.EmpleadoAsignado)]!
                .HeaderText = "Empleado asignado";

            dgvTareas.Columns[nameof(TareaDto.Estado)]!
                .HeaderText = "Estado";

            dgvTareas.Columns[nameof(TareaDto.Prioridad)]!
                .HeaderText = "Prioridad";

            dgvTareas.Columns[nameof(TareaDto.Area)]!
                .HeaderText = "Área";


            // Encabezados de las fechas.
            dgvTareas.Columns[nameof(TareaDto.FechaCreacion)]!
                .HeaderText = "Creación";

            dgvTareas.Columns[nameof(TareaDto.FechaInicioPrevista)]!
                .HeaderText = "Inicio previsto";

            dgvTareas.Columns[nameof(TareaDto.FechaLimite)]!
                .HeaderText = "Fecha límite";

            dgvTareas.Columns[nameof(TareaDto.FechaFinalizacion)]!
                .HeaderText = "Finalización";

			// Mostrar el número de incidencias asociadas.
			dgvTareas.Columns[nameof(TareaDto.NumeroIncidencias)]!
				.HeaderText = "Incidencias";


			// Mostrar todas las fechas en formato día/mes/año.
			foreach (string columna in new[]
            {
                nameof(TareaDto.FechaCreacion),
                nameof(TareaDto.FechaInicioPrevista),
                nameof(TareaDto.FechaLimite),
                nameof(TareaDto.FechaFinalizacion)
            })
            {
                dgvTareas.Columns[columna]!
                    .DefaultCellStyle.Format = "dd/MM/yyyy";
            }


            // Configuración general de la tabla.
            dgvTareas.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvTareas.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvTareas.MultiSelect = false;
            dgvTareas.ReadOnly = true;
            dgvTareas.AllowUserToAddRows = false;
        }


        // ============================================================
        // 8. EVENTOS DE BÚSQUEDA Y FILTRADO
        // ============================================================

        // Se ejecuta al escribir en el buscador.
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            FiltrarTareas();
        }

        // Se ejecuta al seleccionar un empleado.
        private void cboEmpleado_SelectedIndexChanged(object sender, EventArgs e)
        {
            FiltrarTareas();
        }

        // Se ejecuta al cambiar el estado.
        private void cboEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            FiltrarTareas();
        }

        // Se ejecuta al cambiar la prioridad.
        private void cboPrioridad_SelectedIndexChanged(object sender, EventArgs e)
        {
            FiltrarTareas();
        }

        // Se ejecuta al seleccionar un área.
        private void cboArea_SelectedIndexChanged(object sender, EventArgs e)
        {
            FiltrarTareas();
        }

        private async void btnNuevaTarea_Click(object sender, EventArgs e)
        {
            // Abrir el formulario para crear una tarea
            using var formulario = new FrmTarea();

            if (formulario.ShowDialog() == DialogResult.OK)
            {
                // Actualizar el listado al guardar correctamente
                await CargarTareasAsync();
            }
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        {

			// Comprobar que hay una tarea seleccionada
			if (dgvTareas.SelectedRows.Count == 0 ||
	        dgvTareas.SelectedRows[0].DataBoundItem is not TareaDto tarea)
			{
                MessageBox.Show(
                    "Selecciona una tarea para editar.",
                    "TaskFlow",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Abrir el formulario con los datos de la tarea
            using var formulario = new FrmTarea(tarea);

            if (formulario.ShowDialog() == DialogResult.OK)
            {
                // Actualizar el listado después de guardar
                await CargarTareasAsync();
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
			// Comprobar que hay una tarea seleccionada
			if (dgvTareas.SelectedRows.Count == 0 ||
	        dgvTareas.SelectedRows[0].DataBoundItem is not TareaDto tarea)
			{
                MessageBox.Show(
                    "Selecciona una tarea para eliminar.",
                    "TaskFlow",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Pedir confirmación antes de eliminar
            var confirmacion = MessageBox.Show(
                $"¿Estás seguro de que deseas eliminar la tarea '{tarea.Titulo}'?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmacion != DialogResult.Yes)
                return;

            try
            {
                // Solicitar la eliminación a nuestra API
                var respuesta = await _httpClient.DeleteAsync(
                    $"api/tareas/{tarea.IdTarea}");

                if (respuesta.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Tarea eliminada correctamente.",
                        "TaskFlow",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Actualizar el listado y los contadores
                    await CargarTareasAsync();
                }
                else
                {
                    string detalle = await respuesta.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        $"No se pudo eliminar la tarea.\n\n{detalle}",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    $"No se pudo conectar con la API: {ex.Message}",
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
