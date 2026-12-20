using CurrencyAggregator.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace CurrencyAggregator.Persistence
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Currency> Currencies => Set<Currency>();
        public DbSet<User> Users => Set<User>();
        public DbSet<UserFavoriteCurrency> UserFavoriteCurrencies => Set<UserFavoriteCurrency>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Currency>(entity =>
            {
                entity.ToTable("currency");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
                entity.Property(e => e.Rate).HasColumnName("rate").HasPrecision(18, 4).IsRequired();

                entity.HasIndex(e => e.Name).IsUnique();
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
                entity.Property(e => e.Password).HasColumnName("password").HasMaxLength(255).IsRequired();

                entity.HasIndex(e => e.Name).IsUnique();
            });

            modelBuilder.Entity<UserFavoriteCurrency>(entity =>
            {
                entity.ToTable("user_favorite_currencies");
                entity.HasKey(e => new { e.UserId, e.CurrencyId });
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.CurrencyId).HasColumnName("currency_id");

                entity.HasOne(e => e.User)
                    .WithMany(u => u.Favorites)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Currency)
                    .WithMany(c => c.UserFavorites)
                    .HasForeignKey(e => e.CurrencyId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}