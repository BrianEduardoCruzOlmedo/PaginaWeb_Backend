namespace ControladorMCApis.Modelo
{
    public class Prestamo
    {
        public long Id { get; set; }

        // Relaciones (Foreign Keys)
        public long Id_Libro { get; set; }
        public long Id_Usuario { get; set; }

        public DateTime FechaSalida { get; set; } = DateTime.Now;
        public DateTime FechaEntregaEsperada { get; set; }
        public DateTime? FechaEntregaReal { get; set; }

        public string Observaciones { get; set; }
    }
}
