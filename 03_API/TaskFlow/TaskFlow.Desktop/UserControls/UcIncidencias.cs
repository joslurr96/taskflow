using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Net;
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

		// Listas de incidencias, usuarios y tareas obtenidos de la API
		private List<IncidenciaDto> _incidencias = new();
		private List<UsuarioDto> _usuarios = new();
		private List<TareaDto> _tareas = new();

		// Evitar aplicar filtros mientras se configuran los ComboBox
		private bool _configurandoFiltros = false;

		// Botón creado por código para no modificar el diseñador.
		private readonly Button _btnVerFotografia = new Button();
		private bool _cargandoFotografia = false;


		public UcIncidencias()
		{
			InitializeComponent();

			// Dirección de nuestra API REST
			_httpClient = new HttpClient
			{
				BaseAddress = new Uri(ApiConfig.BaseUrl)
			};

			// Añadir el token JWT del usuario autenticado
			if (SesionUsuario.UsuarioActual != null)
			{
				_httpClient.DefaultRequestHeaders.Authorization =
					new AuthenticationHeaderValue(
						"Bearer",
						SesionUsuario.UsuarioActual.Token);
			}

			// Asociar los filtros a sus eventos
			cboEstado.SelectedIndexChanged += Filtros_Changed;
			comboBox1.SelectedIndexChanged += Filtros_Changed;
			cboResponsable.SelectedIndexChanged += Filtros_Changed;
			cboTarea.SelectedIndexChanged += Filtros_Changed;

			// Aplicar filtros al escribir en el buscador
			txtBuscar.TextChanged += Filtros_Changed;

			ConfigurarBotonFotografia();
			dgvIncidencias.SelectionChanged += (_, _) => ActualizarBotonFotografia();
			dgvIncidencias.DataBindingComplete += (_, _) => ActualizarBotonFotografia();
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

				// Obtener las tareas para el filtro de incidencias
				_tareas = await _httpClient
					.GetFromJsonAsync<List<TareaDto>>("api/tareas") ?? new();

				// Configurar todos los filtros disponibles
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
				ActualizarBotonFotografia();

				// Actualizar el contador del listado
				lblContadorIncidencias.Text =
					$"{_incidencias.Count} incidencias";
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
					dgvIncidencias.Columns[nombre]!.Visible = false;
			}

			// Encabezados más legibles
			dgvIncidencias.Columns["Titulo"]!.HeaderText = "Título";
			dgvIncidencias.Columns["Descripcion"]!.HeaderText = "Descripción";
			dgvIncidencias.Columns["Prioridad"]!.HeaderText = "Prioridad";
			dgvIncidencias.Columns["Estado"]!.HeaderText = "Estado";
			dgvIncidencias.Columns["FechaCreacion"]!.HeaderText = "Creación";
			dgvIncidencias.Columns["Creador"]!.HeaderText = "Creado por";
			dgvIncidencias.Columns["Responsable"]!.HeaderText = "Responsable";

			dgvIncidencias.Columns["FechaCreacion"]!
				.DefaultCellStyle.Format = "dd/MM/yyyy";
		}


		private void ConfigurarFiltros()
		{
			// Evitar ejecutar eventos mientras se rellenan los filtros
			_configurandoFiltros = true;

			try
			{
				// ============================================================
				// FILTRO POR ESTADO
				// ============================================================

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


				// ============================================================
				// FILTRO POR PRIORIDAD
				// ============================================================

				comboBox1.Items.Clear();

				comboBox1.Items.AddRange(new string[]
				{
					"Todas las prioridades",
					"BAJA",
					"MEDIA",
					"ALTA"
				});

				comboBox1.SelectedIndex = 0;
				comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;


				// ============================================================
				// FILTRO POR RESPONSABLE
				// ============================================================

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


				// ============================================================
				// FILTRO POR TAREA ASOCIADA
				// ============================================================

				// Limpiar el origen de datos anterior
				cboTarea.DataSource = null;

				// Crear las opciones generales del filtro
				var opcionesTareas = new List<TareaDto>
				{
					new TareaDto
					{
						IdTarea = 0,
						Titulo = "Todas las tareas"
					},
					new TareaDto
					{
						IdTarea = -1,
						Titulo = "Sin tarea asociada"
					}
				};

				// Añadir las tareas existentes ordenadas alfabéticamente
				opcionesTareas.AddRange(
					_tareas.OrderBy(t => t.Titulo)
				);

				// Mostrar el título de la tarea en el ComboBox
				cboTarea.DisplayMember = nameof(TareaDto.Titulo);

				// Utilizar el identificador para aplicar el filtro
				cboTarea.ValueMember = nameof(TareaDto.IdTarea);

				// Asignar las opciones al ComboBox
				cboTarea.DataSource = opcionesTareas;

				// Seleccionar por defecto todas las tareas
				cboTarea.SelectedIndex = 0;
				cboTarea.DropDownStyle = ComboBoxStyle.DropDownList;
			}
			finally
			{
				// Permitir nuevamente los eventos de filtrado
				_configurandoFiltros = false;
			}
		}


		private void AplicarFiltros()
		{
			// Partir de todas las incidencias obtenidas desde la API
			IEnumerable<IncidenciaDto> resultado = _incidencias;


			// ============================================================
			// BUSCAR POR TÍTULO O DESCRIPCIÓN
			// ============================================================

			string busqueda = txtBuscar.Text.Trim();

			if (!string.IsNullOrWhiteSpace(busqueda))
			{
				resultado = resultado.Where(i =>
					i.Titulo.Contains(
						busqueda,
						StringComparison.OrdinalIgnoreCase) ||
					i.Descripcion.Contains(
						busqueda,
						StringComparison.OrdinalIgnoreCase));
			}


			// ============================================================
			// FILTRAR POR ESTADO
			// ============================================================

			if (cboEstado.SelectedIndex > 0)
			{
				string estado = cboEstado.SelectedItem!.ToString()!;

				resultado = resultado.Where(i => i.Estado == estado);
			}


			// ============================================================
			// FILTRAR POR PRIORIDAD
			// ============================================================

			if (comboBox1.SelectedIndex > 0)
			{
				string prioridad = comboBox1.SelectedItem!.ToString()!;

				resultado = resultado.Where(i => i.Prioridad == prioridad);
			}


			// ============================================================
			// FILTRAR POR RESPONSABLE
			// ============================================================

			if (cboResponsable.SelectedIndex > 0)
			{
				string responsable =
					cboResponsable.SelectedItem!.ToString()!;

				resultado = resultado.Where(
					i => i.Responsable == responsable);
			}


			// ============================================================
			// FILTRAR POR TAREA ASOCIADA
			// ============================================================

			// Obtener el identificador de la tarea seleccionada
			int idTarea = cboTarea.SelectedValue is int id ? id : 0;

			if (idTarea == -1)
			{
				// Mostrar únicamente incidencias sin tarea asociada
				resultado = resultado.Where(i => i.IdTarea == null);
			}
			else if (idTarea > 0)
			{
				// Mostrar únicamente incidencias de la tarea seleccionada
				resultado = resultado.Where(i => i.IdTarea == idTarea);
			}

			// Si idTarea es 0, no se aplica ningún filtro por tarea


			// ============================================================
			// ACTUALIZAR EL LISTADO
			// ============================================================

			// Mostrar las incidencias filtradas
			var incidenciasFiltradas = resultado.ToList();

			dgvIncidencias.DataSource = null;
			dgvIncidencias.DataSource = incidenciasFiltradas;

			ConfigurarTabla();
			ActualizarBotonFotografia();

			// Actualizar el contador del listado
			lblContadorIncidencias.Text =
				$"{incidenciasFiltradas.Count} incidencias";
		}


		private void Filtros_Changed(object? sender, EventArgs e)
		{
			// No aplicar filtros durante la configuración inicial
			if (_configurandoFiltros)
				return;

			// Aplicar todos los filtros seleccionados
			AplicarFiltros();
		}



		// VISUALIZACIÓN DE FOTOGRAFÍAS

		private void ConfigurarBotonFotografia()
		{
			// Compartir contenedor y anclaje con el botón Editar.
			var contenedor = btnEditar.Parent ?? this;
			_btnVerFotografia.Text = "Ver fotografía";
			_btnVerFotografia.Size = new Size(155, btnEditar.Height);
			_btnVerFotografia.AutoSize = false;
			_btnVerFotografia.Font = new Font(btnEditar.Font.FontFamily, btnEditar.Font.Size, FontStyle.Bold);
			_btnVerFotografia.Anchor = btnEditar.Anchor;
			_btnVerFotografia.BackColor = Color.FromArgb(229, 237, 248); // Azul claro
			_btnVerFotografia.ForeColor = Color.FromArgb(36, 74, 143); // Azul oscuro para buen contraste
			_btnVerFotografia.FlatStyle = FlatStyle.Flat;
			_btnVerFotografia.FlatAppearance.BorderSize = 0;
			_btnVerFotografia.UseVisualStyleBackColor = false;
			_btnVerFotografia.Enabled = false;
			_btnVerFotografia.Click += BtnVerFotografia_Click;
			contenedor.Controls.Add(_btnVerFotografia);
			_btnVerFotografia.BringToFront();
			ColocarBotonFotografia();
			btnEditar.LocationChanged += (_, _) => ColocarBotonFotografia();
		}

		private void ColocarBotonFotografia()
		{
			_btnVerFotografia.Location = new Point(
				btnEditar.Left - _btnVerFotografia.Width - 12,
				btnEditar.Top);
		}

		private IncidenciaDto? ObtenerIncidenciaSeleccionada()
		{
			return dgvIncidencias.SelectedRows.Count > 0
				? dgvIncidencias.SelectedRows[0].DataBoundItem as IncidenciaDto
				: null;
		}

		private void ActualizarBotonFotografia()
		{
			var incidencia = ObtenerIncidenciaSeleccionada();
			bool disponible = !_cargandoFotografia && incidencia != null &&
				!string.IsNullOrWhiteSpace(incidencia.RutaFotografia);

			_btnVerFotografia.Enabled = disponible;
			// Colores explícitos para que se distinga claramente el estado deshabilitado.
			_btnVerFotografia.BackColor = disponible
				? Color.FromArgb(229, 237, 248)  // Azul claro
				: Color.FromArgb(230, 232, 235); // Gris claro
			_btnVerFotografia.ForeColor = disponible
				? Color.FromArgb(36, 74, 143)   // Azul oscuro
				: Color.FromArgb(140, 145, 153); // Gris de texto
		}

		private async void BtnVerFotografia_Click(object? sender, EventArgs e)
		{
			var incidencia = ObtenerIncidenciaSeleccionada();
			if (incidencia == null || string.IsNullOrWhiteSpace(incidencia.RutaFotografia))
				return;

			_cargandoFotografia = true;
			ActualizarBotonFotografia();
			try
			{
				// La API exige el JWT, que ya está configurado en _httpClient.
				using var respuesta = await _httpClient.GetAsync(
					$"api/incidencias/{incidencia.IdIncidencia}/fotografia");
				if (!respuesta.IsSuccessStatusCode)
				{
					string mensaje = respuesta.StatusCode switch
					{
						HttpStatusCode.NotFound => "No se ha encontrado la fotografía.",
						HttpStatusCode.Unauthorized => "Tu sesión ha caducado.",
						HttpStatusCode.Forbidden => "No tienes permiso para ver esta fotografía.",
						_ => $"No se pudo descargar la fotografía ({(int)respuesta.StatusCode})."
					};
					MessageBox.Show(mensaje, "TaskFlow", MessageBoxButtons.OK,
						MessageBoxIcon.Information);
					return;
				}

				byte[] bytes = await respuesta.Content.ReadAsByteArrayAsync();
				using var memoria = new MemoryStream(bytes);
				using var imagenOriginal = Image.FromStream(memoria);
				// Copiar la imagen para que no dependa del stream ya cerrado.
				var imagen = new Bitmap(imagenOriginal);
				MostrarFotografia(imagen, incidencia.Titulo, bytes,
					respuesta.Content.Headers.ContentType?.MediaType);
			}
			catch (HttpRequestException ex)
			{
				MessageBox.Show($"No se pudo conectar con la API: {ex.Message}",
					"TaskFlow", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			catch (Exception ex)
			{
				MessageBox.Show($"No se pudo abrir la fotografía: {ex.Message}",
					"TaskFlow", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			finally
			{
				_cargandoFotografia = false;
				ActualizarBotonFotografia();
			}
		}

		private void MostrarFotografia(Image imagen, string tituloIncidencia,
			byte[] bytesOriginales, string? tipoContenido)
		{
			var visor = new Form
			{
				Text = $"TaskFlow - Fotografía: {tituloIncidencia}",
				StartPosition = FormStartPosition.CenterParent,
				Size = new Size(900, 650),
				MinimumSize = new Size(440, 330),
				BackColor = Color.FromArgb(243, 246, 251)
			};

			var barra = new Panel
			{
				Dock = DockStyle.Top,
				Height = 60,
				BackColor = Color.White,
				Padding = new Padding(12)
			};

			var btnDescargar = new Button
			{
				Text = "Descargar fotografía",
				Width = 190,
				Height = 36,
				Dock = DockStyle.Right,
				BackColor = Color.FromArgb(36, 74, 143), // Azul corporativo
				ForeColor = Color.White,
				FlatStyle = FlatStyle.Flat,
				Font = new Font("Segoe UI", 10, FontStyle.Bold),
				UseVisualStyleBackColor = false
			};
			btnDescargar.FlatAppearance.BorderSize = 0;

			btnDescargar.Click += (_, _) =>
			{
				// Guardar los bytes originales: no se pierde calidad al descargar.
				string extension = tipoContenido?.ToLowerInvariant() switch
				{
					"image/png" => "png",
					"image/webp" => "webp",
					"image/jpeg" => "jpg",
					_ => "jpg"
				};

				string filtro = extension switch
				{
					"png" => "Imagen PNG (*.png)|*.png",
					"webp" => "Imagen WebP (*.webp)|*.webp",
					_ => "Imagen JPEG (*.jpg)|*.jpg"
				};

				using var guardar = new SaveFileDialog
				{
					Title = "Guardar fotografía de incidencia",
					Filter = filtro,
					DefaultExt = extension,
					AddExtension = true,
					FileName = $"Incidencia_{DateTime.Now:yyyyMMdd_HHmmss}.{extension}"
				};

				if (guardar.ShowDialog(visor) != DialogResult.OK)
					return;

				try
				{
					File.WriteAllBytes(guardar.FileName, bytesOriginales);
					MessageBox.Show(visor, "Fotografía descargada correctamente.",
						"TaskFlow", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				catch (Exception ex)
				{
					MessageBox.Show(visor, $"No se pudo guardar la fotografía: {ex.Message}",
						"TaskFlow", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			};

			barra.Controls.Add(btnDescargar);

			var foto = new PictureBox
			{
				Dock = DockStyle.Fill,
				SizeMode = PictureBoxSizeMode.Zoom,
				Image = imagen,
				BackColor = Color.FromArgb(243, 246, 251)
			};

			visor.Controls.Add(foto);
			visor.Controls.Add(barra);
			visor.FormClosed += (_, _) => imagen.Dispose();
			visor.Show(this);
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
			if (dgvIncidencias.SelectedRows.Count == 0 ||
				dgvIncidencias.SelectedRows[0].DataBoundItem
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
			if (dgvIncidencias.SelectedRows.Count == 0 ||
				dgvIncidencias.SelectedRows[0].DataBoundItem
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
