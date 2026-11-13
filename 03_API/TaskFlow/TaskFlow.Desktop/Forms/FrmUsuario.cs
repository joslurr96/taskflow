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

namespace TaskFlow.Desktop
{
    public partial class FrmUsuario : Form
    {

        private int? _idUsuario = null;
        private bool _activo = true;
        public FrmUsuario(int? idUsuario = null)
        {
            InitializeComponent();

            _idUsuario = idUsuario;

            if (_idUsuario == null)
            {
                cmbRol.SelectedItem = "EMPLEADO";
            }
            else
            {
                Text = "TaskFlow - Editar usuario";
            }
        }

        public FrmUsuario(UsuarioDto usuario) : this(usuario.IdUsuario)
        {
            txtNombre.Text = usuario.Nombre;
            txtApellidos.Text = usuario.Apellidos;
            txtCorreo.Text = usuario.Correo;
            txtTelefono.Text = usuario.Telefono;
            txtDepartamento.Text = usuario.Departamento;
            txtPuesto.Text = usuario.Puesto;

            cmbRol.SelectedItem = usuario.Rol;

            // Ocultar las contraseñas en modo edición
            txtPassword.Visible = false;
            txtRepetirPassword.Visible = false;
            lblPassword.Visible = false;
            lblRepPassword.Visible = false;

            // Conservar el estado actual del usuario
            _activo = usuario.Activo;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            // Comprobar campos obligatorios
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtCorreo.Text) ||
                cmbRol.SelectedItem == null)
            {
                MessageBox.Show(
                    "Debes completar todos los campos obligatorios.",
                    "Campos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // Validaciones de contraseña solo al crear un usuario
            if (_idUsuario == null)
            {
                // Comprobar que se ha introducido una contraseña
                if (string.IsNullOrWhiteSpace(txtPassword.Text) ||
                    string.IsNullOrWhiteSpace(txtRepetirPassword.Text))
                {
                    MessageBox.Show(
                        "Debes introducir y repetir la contraseña.",
                        "Campos incompletos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // Comprobar que las contraseñas coinciden
                if (txtPassword.Text != txtRepetirPassword.Text)
                {
                    MessageBox.Show(
                        "Las contraseñas no coinciden.",
                        "Contraseña incorrecta",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // Comprobar longitud mínima
                if (txtPassword.Text.Length < 8)
                {
                    MessageBox.Show(
                        "La contraseña debe tener al menos 8 caracteres.",
                        "Contraseña demasiado corta",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }
            }

            // Comprobar formato básico del correo
            if (!System.Net.Mail.MailAddress.TryCreate(
                    txtCorreo.Text.Trim(), out var correo) ||
                correo.Address != txtCorreo.Text.Trim() ||
                !correo.Host.Contains('.'))
            {
                MessageBox.Show(
                    "Introduce un correo electrónico válido.",
                    "Correo incorrecto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                using HttpClient cliente = new HttpClient();
                cliente.BaseAddress = new Uri("https://localhost:7023/");

                // Añadir el token del administrador
                cliente.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        SesionUsuario.UsuarioActual!.Token
                    );

                HttpResponseMessage respuesta;

                if (_idUsuario == null)
                {
                    // CREAR USUARIO (POST)

                    // Crear el objeto con los datos del formulario
                    CrearUsuarioDto nuevoUsuario = new CrearUsuarioDto
                    {
                        Nombre = txtNombre.Text.Trim(),
                        Apellidos = txtApellidos.Text.Trim(),
                        Correo = txtCorreo.Text.Trim(),
                        Password = txtPassword.Text,
                        Telefono = txtTelefono.Text.Trim(),
                        Departamento = txtDepartamento.Text.Trim(),
                        Puesto = txtPuesto.Text.Trim(),
                        Rol = cmbRol.SelectedItem!.ToString()!
                    };

                    // Enviar los datos a la API
                    respuesta = await cliente.PostAsJsonAsync(
                        "api/usuarios", nuevoUsuario);
                }
                else
                {
                    // EDITAR USUARIO (PUT)

                    // Crear el objeto con los datos modificados
                    ActualizarUsuarioDto usuarioActualizado = new ActualizarUsuarioDto
                    {
                        Nombre = txtNombre.Text.Trim(),
                        Apellidos = txtApellidos.Text.Trim(),
                        Correo = txtCorreo.Text.Trim(),
                        Telefono = txtTelefono.Text.Trim(),
                        Departamento = txtDepartamento.Text.Trim(),
                        Puesto = txtPuesto.Text.Trim(),
                        Rol = cmbRol.SelectedItem!.ToString()!,
                        Activo = _activo
                    };

                    // Enviar los cambios a la API
                    respuesta = await cliente.PutAsJsonAsync(
                        $"api/usuarios/{_idUsuario}", usuarioActualizado);
                }

                // Comprobar la respuesta de la API
                if (respuesta.IsSuccessStatusCode)
                {
                    string mensaje = _idUsuario == null
                        ? "Usuario creado correctamente."
                        : "Usuario actualizado correctamente.";

                    MessageBox.Show(
                        mensaje,
                        "TaskFlow",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    DialogResult = DialogResult.OK;
                    Close();
                }
                else if (respuesta.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    MessageBox.Show(
                        "Ya existe otro usuario con ese correo electrónico.",
                        "Correo duplicado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
                else
                {
                    MessageBox.Show(
                        $"No se pudo guardar el usuario. Error HTTP: {(int)respuesta.StatusCode}",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    $"Error de conexión con la API: {ex.Message}",
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

        }
    }
}
