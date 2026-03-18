using Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.DBContext
{
    public class InventarioContext : DbContext
    {
        public InventarioContext() : base("DefaultConnection")
        {
        }

        public DbSet<Categoria> Categoria { get; set; }
        public DbSet<Producto> Producto { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Producto>().ToTable("Producto")
               .HasRequired(p => p.Categoria)
               .WithMany(c => c.Productos)
               .HasForeignKey(p => p.IdCategoria);

            modelBuilder.Entity<Categoria>().ToTable("Categoria")
                .HasMany(c => c.Productos)
                .WithRequired(p => p.Categoria)
                .HasForeignKey(p => p.IdCategoria);
        }
    }
}
