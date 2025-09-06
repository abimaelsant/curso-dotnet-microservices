using GeekShooping.ProductAPI.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeekShooping.ProductAPI.Data.Context
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext() {}
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) {}

        public DbSet<ProductEntity> ProductEntity { get; set; }
    }
}
