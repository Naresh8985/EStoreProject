using EStoreModel.Models.Types;
using Microsoft.EntityFrameworkCore;

namespace EStoreRepository
{
    public class TypeRepository:DbContext
    {

        public TypeRepository(DbContextOptions<TypeRepository>options)
            :base(options)
        {
            
        }

        public DbSet<TypeModel> Types{get;set;}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //modelBuilder.Entity<TypeModel>().ToTable("Types");

            //modelBuilder.Entity<TypeModel>().HasKey(X=>X.Id);

            //modelBuilder.Entity<TypeModel>().Property(X=>X.Name).IsRequired().HasMaxLength(100);

            //modelBuilder.Entity<TypeModel>().HasData(
            //    new TypeModel()
            //    {
            //        Id=Guid.NewGuid(),
            //        Name="Mobile"
            //    },
            //    new TypeModel()
            //    {
            //        Id=Guid.NewGuid(),
            //        Name="Television"
            //    },
            //    new TypeModel()
            //    {
            //        Id=Guid.NewGuid(),
            //        Name="Laptop"
            //    }
            //    );


        }
    }
}
