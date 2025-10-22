using Microsoft.EntityFrameworkCore;
using GestionArticles.Models;

namespace GestionArticles.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ✅ DbSet pour chaque table
        public DbSet<Article> Articles { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ✅ Configuration de la relation Order -> OrderItems
            modelBuilder.Entity<Order>()
                .HasMany(o => o.OrderItems)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade); // Supprime les OrderItems si Order est supprimé

            // ✅ Configuration des précisions décimales pour éviter les erreurs SQL
            modelBuilder.Entity<Article>()
                .Property(a => a.Prix)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.MontantTotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.PrixUnitaire)
                .HasPrecision(18, 2);

            // ✅ Index pour améliorer les performances
            modelBuilder.Entity<Order>()
                .HasIndex(o => o.NumeroCommande)
                .IsUnique(); // Numéro de commande unique

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.DateCommande);

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.Statut);
        }
    }
}