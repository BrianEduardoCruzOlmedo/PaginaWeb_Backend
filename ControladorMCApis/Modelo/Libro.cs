namespace PaginaWeb_Backend.Modelo
{
    public class Libro
    {
        public long Id { get; set; }
        public string Nombre { get; set; }
        public string ISBN { get; set; }
        public string Autor {  get; set; }
        public string Editorial { get; set; }
        public byte estado { get; set; } = 0;

        public long Id_Categoria { get; set; }


    }
}
