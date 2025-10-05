namespace Core.Entities
{
    public class Cancha
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Tipo { get; set; } = null!;
        public string Ubicacion { get; set; } = null!;
    }
}
