using TaskFlow.Desktop.DTOs;

namespace TaskFlow.Desktop
{
    public static class SesionUsuario
    {
        public static LoginResponseDto? UsuarioActual { get; private set; }

        public static void Iniciar(LoginResponseDto usuario)
        {
            UsuarioActual = usuario;
        }

        public static void Cerrar()
        {
            UsuarioActual = null;
        }
    }
}