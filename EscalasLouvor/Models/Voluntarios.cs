using System.ComponentModel.DataAnnotations;

namespace EscalasLouvor.Models
{
    public class Voluntario
    {
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; } = "";

        public DateTime? DataNascimento { get; set; }

        public string? Email { get; set; }

        public string? Rede { get; set; }

        public string? GC { get; set; }

        public string? Discipulador { get; set; }

        public bool Ministro { get; set; }

        public bool Diretor { get; set; }

        public List<VoluntarioInstrumento> Instrumentos { get; set; } = new();
    }
}