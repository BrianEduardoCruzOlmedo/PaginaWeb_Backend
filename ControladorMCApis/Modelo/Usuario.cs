namespace ControladorMCApis.Modelo
{
    public class Usuario
    {
        public long Id { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }

        public bool EstaActivo { get; set; } = true;
    }
}
