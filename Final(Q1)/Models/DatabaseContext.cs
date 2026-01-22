
using Microsoft.EntityFrameworkCore;
using Final_Q1_;
namespace Final_Q1_.Models
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {
        }
        
        public DbSet<Entities.Customer> Customers { get; set; }
        public DbSet<Entities.Order> Orders { get; set; }
        public DbSet<Entities.OrderItem> OrderItems { get; set; }
        public DbSet<Entities.Shipment> Shipments { get; set; }
        public DbSet<Entities.Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure one-to-many relationship between Customer and Order
            modelBuilder.Entity<Entities.Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId);
            // Configure one-to-many relationship between Order and OrderItem
            modelBuilder.Entity<Entities.OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId);
            // Configure one-to-one relationship between Order and Shipment
            modelBuilder.Entity<Entities.Order>()
                .HasOne(o => o.Shipment)
                .WithOne(s => s.Order)
                .HasForeignKey<Entities.Shipment>(s => s.OrderId);
            // configure one product to many order items

            modelBuilder.Entity<Entities.Order>()
                .HasMany(o => o.OrderItems)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId);



        }
    }
}
