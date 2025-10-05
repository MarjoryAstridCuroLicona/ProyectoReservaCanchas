namespace Core.Entities
{
    public class Reserva
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public string ClienteNombre { get; set; } = null!;
        public int CanchaId { get; set; }
        public Cancha? Cancha { get; set; }
    }
}
