using App.Framework.Sample.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace App.Framework.Sample
{
    public class SampleDbContext : DbContext
    {
        public SampleDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Todo> Todos { get; set; }
        public DbSet<Log> Logs { get; set; }
    }
}
