using System.Net.Mail;
using System.Net.Http;
using System.Net.Http.Json;
using TaskFlow.Desktop.DTOs;
namespace TaskFlow.Desktop
{
    public partial class FrmLogin : Form
    {
        private readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7023/")
        };

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void lblTaskFlow_Click(object sender, EventArgs e)
        {

        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }

        private async void btnAcceder_Click(object sender, EventArgs e)
        {
            string correo = txtCorreo.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(correo))
            {
                MessageBox.Show(
                    "Introduce tu correo electrónico.",
                    "Campo obligatorio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtCorreo.Focus();
                return;
            }

            // Validar el formato del correo electrónico
            try
            {
                var email = new MailAddress(correo);

                if (email.Address != correo)
                    throw new FormatException();
            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "Introduce un correo electrónico válido.",
                    "Correo incorrecto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtCorreo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Introduce tu contraseña.",
                    "Campo obligatorio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPassword.Focus();
                return;
            }

            var datosLogin = new
            {
                Correo = correo,
                Password = password
            };

            btnAcceder.Enabled = false;

            try
            {
                HttpResponseMessage respuesta = await _httpClient.PostAsJsonAsync(
                    "api/auth/login",
                    datosLogin
                );

                if (respuesta.IsSuccessStatusCode)
                {
                    // Convertir el JSON recibido en un objeto C#
                    LoginResponseDto? usuario =
                        await respuesta.Content.ReadFromJsonAsync<LoginResponseDto>();

                    // Comprobar que la respuesta contiene los datos necesarios
                    if (usuario == null || string.IsNullOrWhiteSpace(usuario.Token))
                    {
                        MessageBox.Show(
                            "La respuesta del servidor no es válida.",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        return;
                    }

                    // Comprobar que el usuario es administrador
                    if (usuario.Rol != "ADMINISTRADOR")
                    {
                        MessageBox.Show(
                            "No tienes permisos para acceder a esta aplicación.",
                            "Acceso denegado",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    // Guardar los datos del administrador y su token JWT
                    SesionUsuario.Iniciar(usuario);

                    // Abrir la ventana principal
                    FrmPrincipal principal = new FrmPrincipal();

                    principal.FormClosed += (s, e) => this.Close();

                    principal.Show();
                    this.Hide();
                }
                else if (respuesta.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    MessageBox.Show(
                        "Correo o contraseña incorrectos.",
                        "Acceso denegado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        $"Error del servidor: {(int)respuesta.StatusCode}",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (HttpRequestException)
            {
                MessageBox.Show(
                    "No se ha podido conectar con el servidor de TaskFlow.",
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnAcceder.Enabled = true;
            }
        }
    }
}
