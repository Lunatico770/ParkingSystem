namespace Parking.Client
{
    public static class Session
    {
        public static bool Logeado { get; set; } = false;
        public static string? Usuario { get; set; }
        public static string? Rol { get; set; }

        public static void Iniciar(string usuario, string rol)
        {
            Logeado = true;
            Usuario = usuario;
            Rol = rol;
        }

        public static void Cerrar()
        {
            Logeado = false;
            Usuario = null;
            Rol = null;
        }
    }
}
