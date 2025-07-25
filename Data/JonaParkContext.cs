using Microsoft.EntityFrameworkCore;
using JonaPark.Models;

namespace JonaPark.Data
{
    public class JonaParkContext : DbContext
    {
        public JonaParkContext(DbContextOptions<JonaParkContext> options) : base(options) { }

        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Calendario> Calendarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Cliente)
                .WithMany()
                .HasForeignKey("ClienteId")
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
