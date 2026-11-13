using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Net.Http.Headers;
using TaskFlow.Desktop.DTOs;
using System.Net.Http.Json;

namespace TaskFlow.Desktop.Forms
{
    public partial class FrmIncidencia : Form
    {

        private readonly HttpClient _httpClient;
        private readonly IncidenciaDto? _incidenciaEditar;

        public FrmIncidencia()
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
                        SesionUsuario.UsuarioActual.Token);
            }

            ConfigurarDesplegables();

            cbEstado.SelectedIndexChanged += (sender, e) =>
            {
                ActualizarVisibilidadResolucion();
            };
        }

        public FrmIncidencia(IncidenciaDto incidencia) : this()
        {
            _incidenciaEditar = incidencia;
        }


        private void ConfigurarDesplegables()
        {
            // Prioridades
            cboPrioridad.Items.Clear();
            cboPrioridad.Items.AddRange(new string[]
            {
        "BAJA",
        "MEDIA",
        "ALTA"
            });

            cboPrioridad.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPrioridad.SelectedItem = "MEDIA";

            // Estados
            cbEstado.Items.Clear();
            cbEstado.Items.AddRange(new string[]
            {
        "ABIERTA",
        "EN PROCESO",
        "RESUELTA"
            });

            cbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cbEstado.SelectedItem = "ABIERTA";

            // Una incidencia nueva siempre comienza ABIERTA
            cbEstado.Enabled = false;

            // Ocultar los controles de resolución al crear
            lblDescripcionResolucion.Visible = false;
            txtResolucion.Visible = false;
            lblInstruccion.Visible = false;

            // Texto inicial del formulario
            lblNuevaIncidencia.Text = "Nueva incidencia";
            btnGuardar.Text = "Guardar incidencia";
        }


        private async Task CargarResponsablesYTareasAsync()
        {
            try
            {
                // Obtener usuarios desde la API
                var usuarios = await _httpClient
                    .GetFromJsonAsync<List<UsuarioDto>>("api/usuarios") ?? new();

                // Preparar el desplegable de responsables
                var responsables = usuarios
                    .Where(u => u.Activo)
                    .OrderBy(u => u.Nombre)
                    .Select(u => new
                    {
                        Id = (int?)u.IdUsuario,
                        Nombre = $"{u.Nombre} {u.Apellidos}"
                    })
                    .ToList();

                // Opción para dejar una incidencia sin responsable
                responsables.Insert(0, new
                {
                    Id = (int?)null,
                    Nombre = "Sin asignar"
                });

                cboResponsable.DataSource = responsables;
                cboResponsable.DisplayMember = "Nombre";
                cboResponsable.ValueMember = "Id";
                cboResponsable.DropDownStyle = ComboBoxStyle.DropDownList;

                // Obtener tareas desde la API
                var tareas = await _httpClient
                    .GetFromJsonAsync<List<TareaDto>>("api/tareas") ?? new();

                var tareasDisponibles = tareas
                    .OrderBy(t => t.Titulo)
                    .Select(t => new
                    {
                        Id = (int?)t.IdTarea,
                        Nombre = t.Titulo
                    })
                    .ToList();

                // Opción para no vincular ninguna tarea
                tareasDisponibles.Insert(0, new
                {
                    Id = (int?)null,
                    Nombre = "Ninguna"
                });

                cboTareaRelacionada.DataSource = tareasDisponibles;
                cboTareaRelacionada.DisplayMember = "Nombre";
                cboTareaRelacionada.ValueMember = "Id";
                cboTareaRelacionada.DropDownStyle = ComboBoxStyle.DropDownList;

                // Valores iniciales
                cboResponsable.SelectedIndex = 0;
                cboTareaRelacionada.SelectedIndex = 0;
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    $"No se pudieron cargar los responsables o las tareas:\n{ex.Message}",
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }



        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Primero cargar las opciones disponibles
            await CargarResponsablesYTareasAsync();

            // Después seleccionar los datos de la incidencia
            if (_incidenciaEditar != null)
            {
                CargarDatosIncidencia();
            }
        }


        private void CargarDatosIncidencia()
        {
            if (_incidenciaEditar == null)
                return;

            // Cambiar el título y el botón
            lblNuevaIncidencia.Text = "Editar incidencia";
            btnGuardar.Text = "Guardar cambios";
            this.Text = "Editar incidencia";

            // Rellenar los campos
            txtTitulo.Text = _incidenciaEditar.Titulo;
            txtDescripcion.Text = _incidenciaEditar.Descripcion;

            cboPrioridad.SelectedItem = _incidenciaEditar.Prioridad;
            cbEstado.SelectedItem = _incidenciaEditar.Estado;

            // En edición sí permitimos modificar el estado
            cbEstado.Enabled = true;


            if (_incidenciaEditar.IdResponsable.HasValue)
            {
                cboResponsable.SelectedValue =
                    _incidenciaEditar.IdResponsable.Value;
            }
            else
            {
                cboResponsable.SelectedIndex = 0;
            }

            if (_incidenciaEditar.IdTarea.HasValue)
            {
                cboTareaRelacionada.SelectedValue =
                    _incidenciaEditar.IdTarea.Value;
            }
            else
            {
                cboTareaRelacionada.SelectedIndex = 0;
            }


            // Cargar la resolución, si existe
            txtResolucion.Text =
                _incidenciaEditar.DescripcionResolucion ?? "";

            ActualizarVisibilidadResolucion();
        }


        private void ActualizarVisibilidadResolucion()
        {
            bool mostrarResolucion =
                _incidenciaEditar != null &&
                cbEstado.SelectedItem?.ToString() == "RESUELTA";

            lblDescripcionResolucion.Visible = mostrarResolucion;
            txtResolucion.Visible = mostrarResolucion;
            lblInstruccion.Visible = mostrarResolucion;
        }


        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validar los campos obligatorios
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                MessageBox.Show("Debes introducir un título.");
                txtTitulo.Focus();
                return;
            }

            if (txtTitulo.Text.Trim().Length > 200)
            {
                MessageBox.Show("El título no puede superar los 200 caracteres.");
                txtTitulo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("Debes introducir una descripción.");
                txtDescripcion.Focus();
                return;
            }

            // Validar la resolución cuando corresponda
            if (_incidenciaEditar != null &&
                cbEstado.SelectedItem?.ToString() == "RESUELTA" &&
                string.IsNullOrWhiteSpace(txtResolucion.Text))
            {
                MessageBox.Show(
                    "Debes indicar cómo se ha resuelto la incidencia.");

                txtResolucion.Focus();
                return;
            }

            // Obtener los identificadores seleccionados
            int? idResponsable = cboResponsable.SelectedValue is int responsable
                ? responsable
                : null;

            int? idTarea = cboTareaRelacionada.SelectedValue is int tarea
                ? tarea
                : null;

            btnGuardar.Enabled = false;

            try
            {
                HttpResponseMessage respuesta;

                if (_incidenciaEditar == null)
                {
                    // CREAR INCIDENCIA (POST)
                    var dto = new CrearIncidenciaDto
                    {
                        Titulo = txtTitulo.Text.Trim(),
                        Descripcion = txtDescripcion.Text.Trim(),
                        Prioridad = cboPrioridad.SelectedItem!.ToString()!,
                        IdResponsable = idResponsable,
                        IdTarea = idTarea
                    };

                    respuesta = await _httpClient.PostAsJsonAsync(
                        "api/incidencias", dto);
                }
                else
                {
                    // ACTUALIZAR INCIDENCIA (PUT)
                    var dto = new ActualizarIncidenciaDto
                    {
                        Titulo = txtTitulo.Text.Trim(),
                        Descripcion = txtDescripcion.Text.Trim(),
                        Prioridad = cboPrioridad.SelectedItem!.ToString()!,
                        Estado = cbEstado.SelectedItem!.ToString()!,
                        IdResponsable = idResponsable,
                        IdTarea = idTarea,
                        DescripcionResolucion =
                            cbEstado.SelectedItem?.ToString() == "RESUELTA"
                                ? txtResolucion.Text.Trim()
                                : null,
                        RutaFotografia = _incidenciaEditar.RutaFotografia
                    };

                    respuesta = await _httpClient.PutAsJsonAsync(
                        $"api/incidencias/{_incidenciaEditar.IdIncidencia}",
                        dto);
                }

                if (respuesta.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        _incidenciaEditar == null
                            ? "Incidencia creada correctamente."
                            : "Incidencia actualizada correctamente.",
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
                        $"No se pudo guardar la incidencia.\n\n{detalle}",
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
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Se produjo un error:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnGuardar.Enabled = true;
            }
        }

    }
}
