namespace EscalasLouvor.Models
{
    public class VoluntarioInstrumento
    {
        public int VoluntarioId { get; set; }

        public Voluntario Voluntario { get; set; } = null!;

        public int InstrumentoId { get; set; }

        public Instrumento Instrumento { get; set; } = null!;
    }
}