namespace EscalasLouvor.Models
{
    public class Instrumento
    {
        public int Id { get; set; }

        public string Nome { get; set; } = "";

        public List<VoluntarioInstrumento> Voluntarios { get; set; } = new();
    }
}