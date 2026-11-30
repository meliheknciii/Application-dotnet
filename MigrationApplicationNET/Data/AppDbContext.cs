using Microsoft.EntityFrameworkCore;
using MigrationApplicationNET.Models;

namespace MigrationApplicationNET.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Elektronik" },
                new Category { Id = 2, Name = "Giyim" },
                new Category { Id = 3, Name = "Ev Eşyaları" }
                
            );
            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(50);
            });
            modelBuilder.Entity<Product>(entity => {
                entity.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

                entity.Property(c=>c.Price)
                .HasPrecision(18,2);



            });
            modelBuilder.Entity<Product>().HasData(
                
                new Product { Id = 1, Name = "Laptop", Price = 5000, CategoryId = 1 , Stock = 2},
                new Product { Id = 2, Name = "Akıllı Telefon", Price = 3000, CategoryId = 1, Stock = 4 },
                new Product { Id = 3, Name = "Tişört", Price = 100, CategoryId = 2, Stock = 7 },
                new Product { Id = 4, Name = "Pantolon", Price = 200, CategoryId = 2, Stock = 4 },
                new Product { Id = 5, Name = "Masa", Price = 400, CategoryId = 3, Stock = 1 },
                new Product { Id = 6, Name = "Sandalye", Price = 150, CategoryId = 3 , Stock = 0 }
            );

        }

    }
}
