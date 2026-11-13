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

namespace TaskFlow.Desktop.Forms
{
    public partial class FrmTarea : Form
    {
        private readonly HttpClient _httpClient;
        private readonly TareaDto? _tareaEditar;
        public FrmTarea()
        {
            InitializeComponent();

            ConfigurarDesplegables();

            // Configurar conexión con nuestra API
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7023/")
            };

            // Añadir el token JWT del administrador
            if (SesionUsuario.UsuarioActual != null)
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        SesionUsuario.UsuarioActual.Token);
            }
        }

        public FrmTarea(TareaDto tarea) : this()
        {
            _tareaEditar = tarea;

            // Adaptar el formulario al modo edición
            Text = "Editar tarea";
            lblNuevaTarea.Text = "Editar tarea";
            lblSubtitulo.Text = "Modifica los datos de la tarea seleccionada";
            btnGuardar.Text = "Guardar";
        }

        private void ConfigurarDesplegables()
        {
            // Prioridades permitidas en nuestra base de datos
            cboPrioridad.Items.AddRange(new object[]
            {
        "BAJA",
        "MEDIA",
        "ALTA"
            });

            cboPrioridad.SelectedItem = "MEDIA";

            // Estados permitidos en nuestra base de datos
            cboEstado.Items.AddRange(new object[]
            {
        "PENDIENTE",
        "EN PROGRESO",
        "COMPLETADA"
            });

            cboEstado.SelectedItem = "PENDIENTE";
        }

        private void CargarDatosTarea()
        {
            // Solo rellenamos los campos cuando estamos editando
            if (_tareaEditar == null)
                return;

            txtTitulo.Text = _tareaEditar.Titulo;
            txtDescripcion.Text = _tareaEditar.Descripcion ?? "";
            txtArea.Text = _tareaEditar.Area;

            cboPrioridad.SelectedItem = _tareaEditar.Prioridad;
            cboEstado.SelectedItem = _tareaEditar.Estado;

            // Fecha de inicio prevista
            if (_tareaEditar.FechaInicioPrevista.HasValue)
                dtpInicioPrevisto.Value = _tareaEditar.FechaInicioPrevista.Value;

            dtpInicioPrevisto.Checked = _tareaEditar.FechaInicioPrevista.HasValue;

            // Fecha límite
            if (_tareaEditar.FechaLimite.HasValue)
                dtpFechaLimite.Value = _tareaEditar.FechaLimite.Value;

            dtpFechaLimite.Checked = _tareaEditar.FechaLimite.HasValue;

            // Seleccionar el empleado asignado
            cboEmpleado.SelectedValue = _tareaEditar.IdAsignado ?? -1;
        }
        private async Task CargarEmpleadosAsync()
        {
            try
            {
                // Obtener usuarios desde la API
                var usuarios = await _httpClient
                    .GetFromJsonAsync<List<UsuarioDto>>("api/usuarios") ?? new();

                // Mostrar únicamente empleados activos
                var empleados = usuarios
                    .Where(u => u.Rol == "EMPLEADO" && u.Activo)
                    .OrderBy(u => u.Nombre)
                    .ThenBy(u => u.Apellidos)
                    .Select(u => new
                    {
                        u.IdUsuario,
                        NombreCompleto = $"{u.Nombre} {u.Apellidos}"
                    })
                    .ToList();

                // Configurar el desplegable
                cboEmpleado.DisplayMember = "NombreCompleto";
                cboEmpleado.ValueMember = "IdUsuario";
                cboEmpleado.DataSource = empleados;

                // No seleccionar automáticamente ningún empleado
                cboEmpleado.SelectedIndex = -1;
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    $"Error al cargar los empleados: {ex.Message}",
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            // Comprobar los campos obligatorios
            if (string.IsNullOrWhiteSpace(txtTitulo.Text) ||
                string.IsNullOrWhiteSpace(txtArea.Text))
            {
                MessageBox.Show(
                    "Debes introducir el título y el área de la tarea.",
                    "Campos obligatorios",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Comprobar que el administrador sigue autenticado
            if (SesionUsuario.UsuarioActual == null)
            {
                MessageBox.Show("La sesión ha caducado.");
                return;
            }

            // Obtener las fechas opcionales
            DateOnly? fechaInicio = dtpInicioPrevisto.Checked
                ? DateOnly.FromDateTime(dtpInicioPrevisto.Value)
                : null;

            DateOnly? fechaLimite = dtpFechaLimite.Checked
                ? DateOnly.FromDateTime(dtpFechaLimite.Value)
                : null;

            // Comprobar que las fechas son coherentes
            if (fechaInicio.HasValue && fechaLimite.HasValue &&
                fechaLimite.Value < fechaInicio.Value)
            {
                MessageBox.Show(
                    "La fecha límite no puede ser anterior al inicio previsto.",
                    "Fechas incorrectas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Crear una tarea nueva o actualizar una existente
            try
            {
                HttpResponseMessage respuesta;

                if (_tareaEditar == null)
                {
                    // MODO CREACIÓN: POST
                    var nuevaTarea = new CrearTareaDto
                    {
                        Titulo = txtTitulo.Text.Trim(),
                        Descripcion = txtDescripcion.Text.Trim(),
                        Estado = cboEstado.SelectedItem?.ToString() ?? "PENDIENTE",
                        Prioridad = cboPrioridad.SelectedItem?.ToString() ?? "MEDIA",
                        IdCreador = SesionUsuario.UsuarioActual.IdUsuario,
                        IdAsignado = cboEmpleado.SelectedValue is int id ? id : null,
                        Area = txtArea.Text.Trim(),
                        FechaInicioPrevista = fechaInicio,
                        FechaLimite = fechaLimite
                    };

                    respuesta = await _httpClient.PostAsJsonAsync(
                        "api/tareas", nuevaTarea);
                }
                else
                {
                    // MODO EDICIÓN: PUT
                    var tareaActualizada = new ActualizarTareaDto
                    {
                        Titulo = txtTitulo.Text.Trim(),
                        Descripcion = txtDescripcion.Text.Trim(),
                        Estado = cboEstado.SelectedItem?.ToString() ?? "PENDIENTE",
                        Prioridad = cboPrioridad.SelectedItem?.ToString() ?? "MEDIA",
                        IdAsignado = cboEmpleado.SelectedValue is int id ? id : null,
                        Area = txtArea.Text.Trim(),
                        FechaInicioPrevista = fechaInicio,
                        FechaLimite = fechaLimite
                    };

                    respuesta = await _httpClient.PutAsJsonAsync(
                        $"api/tareas/{_tareaEditar.IdTarea}", tareaActualizada);
                }

                if (respuesta.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        _tareaEditar == null
                            ? "Tarea creada correctamente."
                            : "Tarea actualizada correctamente.",
                        "TaskFlow",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    string detalle = await respuesta.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        $"No se pudo guardar la tarea.\n\n{detalle}",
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


        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Primero cargamos los empleados desde la API
            await CargarEmpleadosAsync();

            // Después rellenamos los campos si estamos editando
            CargarDatosTarea();
        }





    }


}
