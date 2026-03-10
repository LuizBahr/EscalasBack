using Microsoft.EntityFrameworkCore;
using EscalasLouvor.Models;

namespace EscalasLouvor.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Voluntario> Voluntarios { get; set; }

        public DbSet<Instrumento> Instrumentos { get; set; }

        public DbSet<VoluntarioInstrumento> VoluntarioInstrumentos { get; set; }

        public DbSet<Culto> Cultos { get; set; }

        public DbSet<Ausencia> Ausencias { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<VoluntarioInstrumento>()
                .HasKey(x => new { x.VoluntarioId, x.InstrumentoId });
        }
    }
}