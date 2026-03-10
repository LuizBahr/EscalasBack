namespace EscalasLouvor.Models
{
    public class Culto
    {
        public int Id { get; set; }

        public string Nome { get; set; } = "";

        public DateTime Data { get; set; }

        public bool Especial { get; set; }

        public string? Rede { get; set; }
    }
}