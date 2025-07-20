using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Dapper;
using App.Framework.EntityFrameworkCore.Extensions;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using App.Infrastructures.Persistence.Extensions;
using App.Core.Domain.Core.Identity;
using App.Core.Domain.Core.Sequences;

namespace App.Infrastructures.Persistence
{
    public class ApplicationDbContext : IdentityDbContext<User, Role, int, UserClaim, UserRole, UserLogin, RoleClaim, UserToken>
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        #region Core

        public DbSet<Sequence> Sequences { get; set; }
        public DbSet<UserRefreshToken> UserRefreshTokens { get; set; }

        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyNumberVersionedEntitiesConfiguration();
            modelBuilder.ApplyAuditableEntitiesConfiguration();
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public async Task<long> GenerateNextSequenceAsync<TEntity>(CancellationToken cancellationToken = default)
            where TEntity : class
        {
            var entityType = Model.FindEntityType(typeof(TEntity));
            var schema = entityType.GetSchema();
            var tableName = entityType.GetTableName();

            var query = @"
IF NOT EXISTS (SELECT 1 FROM Core.Sequences WHERE Name = @Name)
BEGIN
    INSERT INTO Core.Sequences (Name, CurrentValue)
    VALUES (@Name, 0)
END;

UPDATE Core.Sequences
    SET CurrentValue = CurrentValue + 1
    OUTPUT INSERTED.CurrentValue
    WHERE Name = @Name;
";

            var param = new
            {
                Name = $"{schema}.{tableName}"
            };

            using var connection = new SqlConnection(Database.GetConnectionString());
            var id = await connection.ExecuteScalarAsync<long>(query, param);
            return id; 
        }
    }
}
