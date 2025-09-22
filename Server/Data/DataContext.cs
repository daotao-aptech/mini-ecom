using Microsoft.EntityFrameworkCore;
using mini_ecom.Shared;
using System;

namespace mini_ecom.Server.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electronics", Description = "Electronic devices and accessories" },
                new Category { Id = 2, Name = "Books", Description = "Books and magazines" },
                new Category { Id = 3, Name = "Clothing", Description = "Apparel and accessories" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Laptop",
                    Description = "A high-performance laptop",
                    Price = 1200.00m,
                    Stock = 50,
                    CategoryId = 1,
                    CreatedAt = new DateTime(2023, 1, 1)
                },
                new Product
                {
                    Id = 2,
                    Name = "Smartphone",
                    Description = "A latest model smartphone",
                    Price = 800.00m,
                    Stock = 100,
                    CategoryId = 1,
                    CreatedAt = new DateTime(2023, 1, 1)
                },
                new Product
                {
                    Id = 3,
                    Name = "The Hitchhiker's Guide to the Galaxy",
                    Description = "A science fiction comedy series by Douglas Adams",
                    Price = 15.00m,
                    Stock = 200,
                    CategoryId = 2,
                    CreatedAt = new DateTime(2023, 1, 1)
                }
            );
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<ProductAttribute> ProductAttributes { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
    }
}