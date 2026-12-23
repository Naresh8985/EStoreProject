using EStoreModel.Models.Products;
using Microsoft.EntityFrameworkCore;
using System;

namespace EStoreRepository
{
    public class ProductRepository:DbContext
    {
        public ProductRepository(DbContextOptions<ProductRepository> options) :
            base(options)
        {

        }

        public DbSet<ProductModel> Prodcuts { get;set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProductModel>().ToTable("Products");

            modelBuilder.Entity<ProductModel>(entity =>
            {
                entity.HasKey(e=>e.Id);
                entity.Property(e=>e.ProductName).IsRequired().HasMaxLength(100);
                entity.Property(e=>e.ProductDescription).HasMaxLength(500);
                entity.Property(e=>e.BrandId).IsRequired();
                entity.Property(e=>e.TypeId).IsRequired();
                entity.Property(e=>e.ProductCost).IsRequired();
                entity.Property(e=>e.GST).IsRequired();
                entity.Property(e=>e.TotalProductCost).IsRequired();

            });

        }
    }
}
