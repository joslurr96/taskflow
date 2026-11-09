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
        public FrmUsuario()
        {
            InitializeComponent();

            cmbRol.SelectedItem = "EMPLEADO";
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
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtRepetirPassword.Text) ||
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

            // Comprobar longitud mínima de contraseña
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

                // Enviar los datos a la API
                HttpResponseMessage respuesta =
                    await cliente.PostAsJsonAsync("api/usuarios", nuevoUsuario);

                if (respuesta.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Usuario creado correctamente.",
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
                        "Ya existe un usuario con ese correo electrónico.",
                        "Correo duplicado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
                else
                {
                    MessageBox.Show(
                        $"No se pudo crear el usuario. Error HTTP: {(int)respuesta.StatusCode}",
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
