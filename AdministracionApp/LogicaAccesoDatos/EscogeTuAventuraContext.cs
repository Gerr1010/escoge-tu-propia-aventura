using LogicaNegocio.EntidadesNegocio;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAccesoDatos
{
    public class EscogeTuAventuraContext : DbContext
    {
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Historia> Historias { get; set; }
        public DbSet<Capitulo> Capitulos { get; set; }
        public DbSet<Opcion> Opciones { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Lectura> Lecturas { get; set; }
        public DbSet<Auditoria> Auditorias { get; set; }

        public EscogeTuAventuraContext(DbContextOptions<EscogeTuAventuraContext> options) : base(options)
        {
        }

        // Configuración de las relaciones entre entidades hecha por IA ya que daba error al crear la base de datos
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Historia (1) --- (*) Capitulo
            modelBuilder.Entity<Capitulo>()
                .HasOne(c => c.Historia)
                .WithMany(h => h.Capitulos)
                .HasForeignKey("HistoriaId")
                .OnDelete(DeleteBehavior.Cascade);

            // Historia (1) --- (1) Capitulo inicial
            modelBuilder.Entity<Historia>()
                .HasOne(h => h.CapituloInicial)
                .WithMany()
                .HasForeignKey("CapituloInicialId")
                .OnDelete(DeleteBehavior.Restrict);

            // Historia (*) --- (*) Categoria
            modelBuilder.Entity<Historia>()
                .HasMany(h => h.Categorias)
                .WithMany();

            // Opcion -> Capitulo origen y destino (Restrict para evitar cascada múltiple)
            modelBuilder.Entity<Opcion>()
                .HasOne(o => o.CapituloOrigen)
                .WithMany(ci => ci.Opciones)
                .HasForeignKey("CapituloOrigenId")
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Opcion>()
                .HasOne(o => o.CapituloDestino)
                .WithMany()
                .HasForeignKey("CapituloDestinoId")
                .OnDelete(DeleteBehavior.Restrict);

            // Lectura -> Capitulo actual
            modelBuilder.Entity<Lectura>()
                .HasOne(l => l.CapituloActual)
                .WithMany()
                .HasForeignKey("CapituloActualId")
                .OnDelete(DeleteBehavior.Restrict);

            // Lectura -> Final alcanzado (OPCIONAL)
            modelBuilder.Entity<Lectura>()
                .HasOne(l => l.FinalAlcanzado)
                .WithMany()
                .HasForeignKey("FinalAlcanzadoId")
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
