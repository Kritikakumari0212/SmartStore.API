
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

        // POS Billing DbSets
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Bill> Bills { get; set; }
        public DbSet<BillItem> BillItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Table Names
            modelBuilder.Entity<Role>().ToTable("Kritika_Roles");
            modelBuilder.Entity<User>().ToTable("Kritika_Users");
            modelBuilder.Entity<Store>().ToTable("Kritika_Stores");
            modelBuilder.Entity<StoreManager>().ToTable("Kritika_StoreManagers");
            modelBuilder.Entity<Product>().ToTable("Kritika_Products");
            modelBuilder.Entity<Inventory>().ToTable("Kritika_Inventory");

            // StoreManager Composite Primary Key
            modelBuilder.Entity<StoreManager>()
                .HasKey(sm => new { sm.UserId, sm.StoreId });

            // User - Role
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId);

            // User - StoreManager
            modelBuilder.Entity<StoreManager>()
                .HasOne(sm => sm.User)
                .WithMany(u => u.AssignedStores)
                .HasForeignKey(sm => sm.UserId);

            // Store - StoreManager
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

            // Product
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            // Inventory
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

            // =================================
            // POS BILLING CONFIGURATION
            // =================================

            // Table Names
            modelBuilder.Entity<Cart>().ToTable("Kritika_Carts");
            modelBuilder.Entity<CartItem>().ToTable("Kritika_CartItems");
            modelBuilder.Entity<Bill>().ToTable("Kritika_Bills");
            modelBuilder.Entity<BillItem>().ToTable("Kritika_BillItems");

            // Cart - Store
            modelBuilder.Entity<Cart>()
                .HasOne(c => c.Store)
                .WithMany()
                .HasForeignKey(c => c.StoreId);

            // Cart - User
            modelBuilder.Entity<Cart>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId);

            // Cart - CartItems
            modelBuilder.Entity<Cart>()
                .HasMany(c => c.CartItems)
                .WithOne(ci => ci.Cart)
                .HasForeignKey(ci => ci.CartId);

            // CartItem - Product
            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Product)
                .WithMany()
                .HasForeignKey(ci => ci.ProductId);

            // One active cart per user per store
            modelBuilder.Entity<Cart>()
                .HasIndex(c => new { c.StoreId, c.UserId })
                .IsUnique()
                .HasFilter("[Status] = 'Active'");

            // CartItem unique product per cart
            modelBuilder.Entity<CartItem>()
                .HasIndex(ci => new { ci.CartId, ci.ProductId })
                .IsUnique();

            // CartItem decimal precision
            modelBuilder.Entity<CartItem>()
                .Property(ci => ci.UnitPrice)
                .HasPrecision(18, 2);

            // Bill - Store
            modelBuilder.Entity<Bill>()
                .HasOne(b => b.Store)
                .WithMany()
                .HasForeignKey(b => b.StoreId);

            // Bill - User
            modelBuilder.Entity<Bill>()
                .HasOne(b => b.User)
                .WithMany()
                .HasForeignKey(b => b.UserId);

            // Bill - BillItems
            modelBuilder.Entity<Bill>()
                .HasMany(b => b.BillItems)
                .WithOne(bi => bi.Bill)
                .HasForeignKey(bi => bi.BillId);

            // BillItem - Product
            modelBuilder.Entity<BillItem>()
                .HasOne(bi => bi.Product)
                .WithMany()
                .HasForeignKey(bi => bi.ProductId);

            // Bill Invoice Number Unique
            modelBuilder.Entity<Bill>()
                .HasIndex(b => b.InvoiceNumber)
                .IsUnique();

            // Bill Decimal Precision
            modelBuilder.Entity<Bill>()
                .Property(b => b.SubTotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Bill>()
                .Property(b => b.TaxAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Bill>()
                .Property(b => b.DiscountAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Bill>()
                .Property(b => b.GrandTotal)
                .HasPrecision(18, 2);

            // BillItem Decimal Precision
            modelBuilder.Entity<BillItem>()
                .Property(bi => bi.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<BillItem>()
                .Property(bi => bi.TotalPrice)
                .HasPrecision(18, 2);
        }
    }
}
