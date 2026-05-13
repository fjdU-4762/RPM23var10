using Microsoft.EntityFrameworkCore;

namespace RPM23.Models
{
    public class StoreDbContext : DbContext
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<ProductInWarehouse> ProductInWarehouses { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Явно указываем имена таблиц (единственное число)
            modelBuilder.Entity<User>().ToTable("User");
            modelBuilder.Entity<Role>().ToTable("Role");
            modelBuilder.Entity<Product>().ToTable("Product");
            modelBuilder.Entity<Warehouse>().ToTable("Warehouse");
            modelBuilder.Entity<ProductInWarehouse>().ToTable("ProductInWarehouse");

            // Product
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ProductGroup).HasMaxLength(100);
                entity.Property(e => e.Manufacturer).HasMaxLength(100);
            });

            // Warehouse
            modelBuilder.Entity<Warehouse>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Address).HasMaxLength(100);
                entity.Property(e => e.ManagerName).HasMaxLength(100);
            });

            // ProductInWarehouse (составной ключ)
            modelBuilder.Entity<ProductInWarehouse>(entity =>
            {
                entity.HasKey(e => new { e.WarehouseId, e.ProductId });

                entity.HasOne(e => e.Product)
                    .WithMany(p => p.ProductInWarehouses)
                    .HasForeignKey(e => e.ProductId);

                entity.HasOne(e => e.Warehouse)
                    .WithMany(w => w.ProductInWarehouses)
                    .HasForeignKey(e => e.WarehouseId);
            });

            // Role
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.RoleName).IsRequired().HasMaxLength(50);
            });

            // User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.UserLogin).IsUnique();
                entity.Property(e => e.UserLogin).IsRequired().HasMaxLength(50);
                entity.Property(e => e.UserPassword).IsRequired().HasMaxLength(100);
                entity.Property(e => e.UserSurname).IsRequired().HasMaxLength(50);
                entity.Property(e => e.UserName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.UserPatronymic).HasMaxLength(50);

                entity.HasOne(e => e.Role)
                    .WithMany(r => r.Users)
                    .HasForeignKey(e => e.RoleId);
            });
        }
    }
}