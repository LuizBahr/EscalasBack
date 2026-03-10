namespace EscalasLouvor.Models
{
    public class Ausencia
    {
        public int Id { get; set; }

        public int VoluntarioId { get; set; }

        public Voluntario Voluntario { get; set; } = null!;

        public DateTime Data { get; set; }
    }
}