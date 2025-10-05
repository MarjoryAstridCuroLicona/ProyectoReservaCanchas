namespace Core.DTOs
{
    public class ReservaCreateDTO
    {
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public string ClienteNombre { get; set; } = null!;
        public int CanchaId { get; set; }
    }
}
