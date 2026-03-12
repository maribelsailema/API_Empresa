using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Estudiante> Estudiantes => Set<Estudiante>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Estudiante>(e =>
            {
                e.ToTable("Estudiantes");

                e.HasKey(x => x.Id);

                e.Property(x => x.Cedula)
                    .HasMaxLength(10)
                    .IsRequired();

                e.Property(x => x.Nombres)
                    .HasMaxLength(100)
                    .IsRequired();

                e.Property(x => x.Apellidos)
                    .HasMaxLength(100)
                    .IsRequired();

                e.Property(x => x.LugarVive)
                    .HasMaxLength(150);

                e.Property(x => x.Edad)
                    .IsRequired();
            });
        }
    }
}
