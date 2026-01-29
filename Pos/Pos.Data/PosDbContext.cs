using Microsoft.EntityFrameworkCore;
using Pos.Domain;
using Pos.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;


using System.Text;
using System.Threading.Tasks;

namespace Pos.Data
{
    public sealed class PosDbContext : DbContext
    {
   
        public PosDbContext(DbContextOptions<PosDbContext> options) : base(options) { }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Payment> Payments => Set<Payment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PosDbContext).Assembly);

            // Category
            modelBuilder.Entity<Category>(e =>
            {
                e.ToTable("Categories");
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).HasMaxLength(120).IsRequired();
                e.HasIndex(x => x.Name).IsUnique(false);
            });

            // Product
            modelBuilder.Entity<Product>(e =>
            {
                e.ToTable("Products");
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).HasMaxLength(160).IsRequired();
                e.Property(x => x.Price).HasPrecision(18, 2);
                e.Property(x => x.VatRate).HasPrecision(5, 2);
                e.Property(x => x.Barcode).HasMaxLength(60);

                e.HasOne(x => x.Category)
                    .WithMany(x => x.Products)
                    .HasForeignKey(x => x.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Order
            modelBuilder.Entity<Order>(e =>
            {
                e.ToTable("Orders");
                e.HasKey(x => x.Id);
                e.Property(x => x.OrderNo).IsRequired();
                e.HasIndex(x => x.OrderNo).IsUnique(false);

                e.Property(x => x.SubTotal).HasPrecision(18, 2);
                e.Property(x => x.Total).HasPrecision(18, 2);

                e.Property(x => x.AreaName).HasMaxLength(60);
                e.Property(x => x.TableName).HasMaxLength(60);
                e.Property(x => x.Note).HasMaxLength(500);
            });

            // OrderItem
            modelBuilder.Entity<OrderItem>(e =>
            {
                e.ToTable("OrderItems");
                e.HasKey(x => x.Id);
                e.Property(x => x.UnitPrice).HasPrecision(18, 2);
                e.Property(x => x.Discount).HasPrecision(18, 2);
                e.Property(x => x.Note).HasMaxLength(250);

                e.HasOne(x => x.Order)
                    .WithMany(x => x.Items)
                    .HasForeignKey(x => x.OrderId);

                e.HasOne(x => x.Product)
                    .WithMany()
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Payment
            modelBuilder.Entity<Payment>(e =>
            {
                e.ToTable("Payments");
                e.HasKey(x => x.Id);
                e.Property(x => x.Amount).HasPrecision(18, 2);
                e.Property(x => x.RefNo).HasMaxLength(80);

                e.HasOne(x => x.Order)
                    .WithMany(x => x.Payments)
                    .HasForeignKey(x => x.OrderId);
            });
        }
    }

}
