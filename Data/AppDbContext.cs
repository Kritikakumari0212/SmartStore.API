using Microsoft.EntityFrameworkCore;

using SmartStore.API.Models.Entities;

namespace SmartStore.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<Store> Stores { get; set; }

        public DbSet<StoreManager> StoreManagers { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<Inventory> Inventories { get; set; }

        public DbSet<InventoryPagedResult> InventoryPagedResults { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Table Names
            modelBuilder.Entity<Role>().ToTable("Kritika_Roles");
            modelBuilder.Entity<User>().ToTable("Kritika_Users");
            modelBuilder.Entity<Store>().ToTable("Kritika_Stores");
            modelBuilder.Entity<StoreManager>().ToTable("Kritika_StoreManagers");

            // Composite Primary Key
            modelBuilder.Entity<StoreManager>()
                .HasKey(sm => new { sm.UserId, sm.StoreId });

            // User - Role Relationship
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId);

            // User - StoreManager Relationship
            modelBuilder.Entity<StoreManager>()
                .HasOne(sm => sm.User)
                .WithMany(u => u.AssignedStores)
                .HasForeignKey(sm => sm.UserId);

            // Store - StoreManager Relationship
            modelBuilder.Entity<StoreManager>()
                .HasOne(sm => sm.Store)
                .WithMany(s => s.StoreManagers)
                .HasForeignKey(sm => sm.StoreId);

            // Unique Email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Unique Role Name
            modelBuilder.Entity<Role>()
                .HasIndex(r => r.RoleName)
                .IsUnique();

            // Seed Roles
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Admin" },
                new Role { RoleId = 2, RoleName = "Store Manager" },
                new Role { RoleId = 3, RoleName = "Customer" }
            );
            modelBuilder.Entity<Product>().ToTable("Kritika_Products");

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Inventory>().ToTable("Kritika_Inventory");

            modelBuilder.Entity<Inventory>()
                .HasKey(i => i.InventoryId);

            modelBuilder.Entity<Inventory>()
                .HasIndex(i => new { i.StoreId, i.ProductId })
                .IsUnique();
            modelBuilder.Entity<Inventory>()
                .HasOne<Store>()
                .WithMany()
                .HasForeignKey(i => i.StoreId);

            modelBuilder.Entity<Inventory>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(i => i.ProductId);
            modelBuilder.Entity<InventoryPagedResult>().HasNoKey();
        }

    }
}