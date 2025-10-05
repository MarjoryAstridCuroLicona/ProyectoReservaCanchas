namespace Core.DTOs
{
    public class ReservaDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public string ClienteNombre { get; set; } = null!;
        public int CanchaId { get; set; }
        public string? CanchaNombre { get; set; }
        public string? CanchaTipo { get; set; }
        public string? CanchaUbicacion { get; set; }
    }
}
