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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relacion uno a muchos entre Capitulo e Historia, pero con la restriccion de que
            // no se puede borrar un capitulo si es el capitulo inicial de una historia
            modelBuilder.Entity<Historia>()
                .HasOne(h => h.CapituloInicial)
                .WithMany()
                .HasForeignKey("CapituloInicialId")
                .OnDelete(DeleteBehavior.Restrict);

            // Relacion muchos a muchos entre Historia y Categoria
            modelBuilder.Entity<Historia>()
                .HasMany(h => h.Categorias)
                .WithMany();

            // Capitulo inical y destino obligatorios para una opcion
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

            // La lectura tiene un capitulo actual obligatorio
            modelBuilder.Entity<Lectura>()
                .HasOne(l => l.CapituloActual)
                .WithMany()
                .HasForeignKey("CapituloActualId")
                .OnDelete(DeleteBehavior.Restrict);

            // La lectura tiene un final alcanzado opcional
            modelBuilder.Entity<Lectura>()
                .HasOne(l => l.FinalAlcanzado)
                .WithMany()
                .HasForeignKey("FinalAlcanzadoId")
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // La auditoria tiene un historia opcional, ya que puede ser una auditoria de cambios de capitulos
            modelBuilder.Entity<Auditoria>()
                .HasOne(a => a.Historia)
                .WithMany()
                .HasForeignKey("HistoriaId")
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
