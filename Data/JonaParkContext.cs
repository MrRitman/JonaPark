using Microsoft.EntityFrameworkCore;
using JonaPark.Models;

namespace JonaPark.Data
{
    public class JonaParkContext : DbContext
    {
        public JonaParkContext(DbContextOptions<JonaParkContext> options) : base(options) { }

        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Cliente> Clientes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cliente>(e =>
            {
                e.HasIndex(c => c.Dni).IsUnique();
                e.Property(c => c.Dni).HasMaxLength(9).IsFixedLength();
                e.Property(c => c.Nombre).HasMaxLength(50);
                e.Property(c => c.Apellido).HasMaxLength(50);
                e.Property(c => c.Email).HasMaxLength(255);
                e.Property(c => c.Telefono).HasMaxLength(9);
            });

            modelBuilder.Entity<Reserva>(e =>
            {
                // 1 cliente -> N reservas. Restrict: no se borra un cliente que tenga reservas.
                e.HasOne(r => r.Cliente)
                 .WithMany(c => c.Reservas)
                 .HasForeignKey(r => r.ClienteId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.Property(r => r.Turno).HasMaxLength(10);
                e.Property(r => r.Estado).HasConversion<string>().HasMaxLength(20);

                // Un solo evento por día y turno. Las canceladas liberan el hueco.
                e.HasIndex(r => new { r.Fecha, r.Turno })
                 .IsUnique()
                 .HasFilter("[Estado] <> 'Cancelada'");
            });
        }
    }
}