using RandomAPI.Models;
using Microsoft.EntityFrameworkCore;


namespace RandomAPI.Repository
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
        {
        }
        // Define DbSets for your models here, e.g.:
        public DbSet<MyTableTestModel> MyTableTest { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("dbo");
            modelBuilder.Entity<MyTableTestModel>().ToTable("MyTableTest");
            base.OnModelCreating(modelBuilder);
            // Configure your model relationships and properties here
        }
    }
}
