using FoodY.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace FoodY.Data
{
    public class ApplicationDbContext: IdentityDbContext<IdentityUser>

    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<ProductImage> ProductImages { get; set; } = null!;
        public DbSet<Contact> ContactUs { get; set; } = null!;

        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartDetail> CartDetails { get; set; }

        public DbSet<Order> Orders { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //// Configure Cart entity
            modelBuilder.Entity<Cart>(entity =>
            {
                entity.HasKey(c => c.Id);  // Define primary key

                // Configure relationship: One Cart has many CartDetails
                entity.HasMany(c => c.CartDetails)
                      .WithOne(cd => cd.Cart)
                      .HasForeignKey(cd => cd.CartId)
                      .OnDelete(DeleteBehavior.Cascade);  // Cascade delete if Cart is deleted

                // UserId is a plain string (the Identity user id), not a navigation property,
                // so it must be persisted rather than ignored.
                entity.Property(c => c.UserId)
                      .HasMaxLength(450);

                // Field configurations
                entity.Property(c => c.Name)
                      .IsRequired()
                      .HasMaxLength(100);  // Set maximum length for Name

                entity.Property(c => c.PaymentType)
                      .IsRequired()
                      .HasMaxLength(50);  // Set maximum length for PaymentType

                entity.Property(c => c.CreatedDate)
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");  // SQLite compatible default

                entity.Property(c => c.Status)
                      .HasMaxLength(50);  // Optional, set maximum length for Status
            });

            // Configure CartDetail entity
            modelBuilder.Entity<CartDetail>(entity =>
            {
                entity.HasKey(cd => cd.Id);  // Define primary key

                // Configure relationship: CartDetail belongs to one Cart
                entity.HasOne(cd => cd.Cart)
                      .WithMany(c => c.CartDetails)
                      .HasForeignKey(cd => cd.CartId)
                      .OnDelete(DeleteBehavior.Cascade);  // Cascade delete if Cart is deleted

                // Configure relationship: CartDetail belongs to one Product
                entity.HasOne(cd => cd.Product)
                      .WithMany()
                      .HasForeignKey(cd => cd.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);  // Cascade delete if Product is deleted

                // UserId is a plain string (the Identity user id), not a navigation property,
                // so it must be persisted rather than ignored.
                entity.Property(cd => cd.UserId)
                      .HasMaxLength(450);

                // Field configurations
                entity.Property(cd => cd.Quantity)
                      .IsRequired();

                entity.Property(cd => cd.Price)
                      .HasColumnType("decimal(18,2)");  // Define precision for Price

                entity.Property(cd => cd.CreatedDate)
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");  // SQLite compatible default
            });

            // Configure Order entity
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(o => o.Id);

                entity.Property(o => o.UserId)
                      .IsRequired()
                      .HasMaxLength(450);

                entity.Property(o => o.PaymentStatus)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(o => o.PaymentType)
                      .HasMaxLength(50);

                entity.Property(o => o.Amount)
                      .HasColumnType("decimal(18,2)");

                entity.Property(o => o.CustomerName)
                      .HasMaxLength(200);

                entity.Property(o => o.Phone)
                      .HasMaxLength(50);

                entity.Property(o => o.DeliveryAddress)
                      .HasMaxLength(500);

                entity.Property(o => o.Notes)
                      .HasMaxLength(1000);

                entity.HasOne(o => o.Cart)
                      .WithMany()
                      .HasForeignKey(o => o.CartId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(o => o.UserId);
            });

            // Configure Product
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products");
                entity.Property(i => i.Name).IsRequired();
                entity.Property(i => i.Price)
                    .HasColumnType("decimal(18,2)");  // Add this line to specify decimal precision
                entity.HasOne(i => i.Category)
                    .WithMany(c => c.Products)
                    .HasForeignKey(i => i.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure ProductImage
            modelBuilder.Entity<ProductImage>(entity =>
            {
                entity.ToTable("ProductImages");
                entity.Property(ii => ii.FileName).IsRequired();
                entity.HasOne(ii => ii.Product)
                    .WithMany(i => i.Images)
                    .HasForeignKey(ii => ii.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Category
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Categories");
                entity.Property(c => c.Name).IsRequired();
            });

            // Configure Contact
            modelBuilder.Entity<Contact>(entity =>
            {
                entity.ToTable("ContactUs");
                entity.Property(c => c.Name).IsRequired();
            });

        }

    }
}