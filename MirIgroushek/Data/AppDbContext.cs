using System.Data.Entity;
using MirIgroushek.Models;

namespace MirIgroushek.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("name=MirIgroushekConnection")
        {
            Database.SetInitializer<AppDbContext>(null);
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<PickupPoint> PickupPoints { get; set; }
        public DbSet<OrderStatus> OrderStatuses { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>().ToTable("Roles");
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Category>().ToTable("Categories");
            modelBuilder.Entity<Supplier>().ToTable("Suppliers");
            modelBuilder.Entity<Manufacturer>().ToTable("Manufacturers");
            modelBuilder.Entity<Unit>().ToTable("Units");
            modelBuilder.Entity<Product>().ToTable("Products");
            modelBuilder.Entity<PickupPoint>().ToTable("PickupPoints");
            modelBuilder.Entity<OrderStatus>().ToTable("OrderStatuses");
            modelBuilder.Entity<Order>().ToTable("Orders");
            modelBuilder.Entity<OrderItem>().ToTable("OrderItems");

            modelBuilder.Entity<Role>().HasKey(role => role.RoleId);
            modelBuilder.Entity<Role>().Property(role => role.Name).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Role>().HasMany(role => role.Users).WithRequired(user => user.Role).HasForeignKey(user => user.RoleId).WillCascadeOnDelete(false);

            modelBuilder.Entity<User>().HasKey(user => user.UserId);
            modelBuilder.Entity<User>().Property(user => user.FullName).IsRequired().HasMaxLength(150);
            modelBuilder.Entity<User>().Property(user => user.Login).IsRequired().HasMaxLength(150);
            modelBuilder.Entity<User>().Property(user => user.Password).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<User>().HasMany(user => user.Orders).WithRequired(order => order.User).HasForeignKey(order => order.UserId).WillCascadeOnDelete(false);

            modelBuilder.Entity<Category>().HasKey(category => category.CategoryId);
            modelBuilder.Entity<Category>().Property(category => category.Name).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Category>().HasMany(category => category.Products).WithRequired(product => product.Category).HasForeignKey(product => product.CategoryId).WillCascadeOnDelete(false);

            modelBuilder.Entity<Supplier>().HasKey(supplier => supplier.SupplierId);
            modelBuilder.Entity<Supplier>().Property(supplier => supplier.Name).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Supplier>().HasMany(supplier => supplier.Products).WithRequired(product => product.Supplier).HasForeignKey(product => product.SupplierId).WillCascadeOnDelete(false);

            modelBuilder.Entity<Manufacturer>().HasKey(manufacturer => manufacturer.ManufacturerId);
            modelBuilder.Entity<Manufacturer>().Property(manufacturer => manufacturer.Name).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Manufacturer>().HasMany(manufacturer => manufacturer.Products).WithRequired(product => product.Manufacturer).HasForeignKey(product => product.ManufacturerId).WillCascadeOnDelete(false);

            modelBuilder.Entity<Unit>().HasKey(unit => unit.UnitId);
            modelBuilder.Entity<Unit>().Property(unit => unit.Name).IsRequired().HasMaxLength(30);
            modelBuilder.Entity<Unit>().HasMany(unit => unit.Products).WithRequired(product => product.Unit).HasForeignKey(product => product.UnitId).WillCascadeOnDelete(false);

            modelBuilder.Entity<Product>().HasKey(product => product.ProductId);
            modelBuilder.Entity<Product>().Property(product => product.Article).IsRequired().HasMaxLength(20);
            modelBuilder.Entity<Product>().Property(product => product.Name).IsRequired().HasMaxLength(250);
            modelBuilder.Entity<Product>().Property(product => product.Price).HasPrecision(10, 2);
            modelBuilder.Entity<Product>().Property(product => product.ImagePath).IsRequired().HasMaxLength(500);
            modelBuilder.Entity<Product>().Property(product => product.Description).IsOptional();
            modelBuilder.Entity<Product>().HasMany(product => product.OrderItems).WithRequired(item => item.Product).HasForeignKey(item => item.ProductId).WillCascadeOnDelete(false);

            modelBuilder.Entity<PickupPoint>().HasKey(point => point.PickupPointId);
            modelBuilder.Entity<PickupPoint>().Property(point => point.Address).IsRequired().HasMaxLength(250);
            modelBuilder.Entity<PickupPoint>().HasMany(point => point.Orders).WithRequired(order => order.PickupPoint).HasForeignKey(order => order.PickupPointId).WillCascadeOnDelete(false);

            modelBuilder.Entity<OrderStatus>().HasKey(status => status.StatusId);
            modelBuilder.Entity<OrderStatus>().Property(status => status.Name).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<OrderStatus>().HasMany(status => status.Orders).WithRequired(order => order.Status).HasForeignKey(order => order.StatusId).WillCascadeOnDelete(false);

            modelBuilder.Entity<Order>().HasKey(order => order.OrderId);
            modelBuilder.Entity<Order>().Property(order => order.PickupCode).IsRequired().HasMaxLength(30);
            modelBuilder.Entity<Order>().HasMany(order => order.Items).WithRequired(item => item.Order).HasForeignKey(item => item.OrderId).WillCascadeOnDelete(true);

            modelBuilder.Entity<OrderItem>().HasKey(item => new { item.OrderId, item.ProductId });
            modelBuilder.Entity<OrderItem>().Property(item => item.Quantity).IsRequired();

            base.OnModelCreating(modelBuilder);
        }
    }
}
