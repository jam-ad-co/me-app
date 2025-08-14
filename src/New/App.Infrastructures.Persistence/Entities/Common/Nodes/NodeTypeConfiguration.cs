using App.Core.Domain.Common.Nodes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Common.Nodes
{
    public class NodeTypeConfiguration : IEntityTypeConfiguration<Node>
    {
        public void Configure(EntityTypeBuilder<Node> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.Nodes), Schemas.Common);

            builder.HasKey(a => a.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(a => a.Code)
                .IsRequired()
                .HasMaxLength(Node.CodeMaxLength);

            builder.Property(a => a.Title)
                .IsRequired()
                .HasMaxLength(Node.TitleMaxLength);

            builder.Property(a => a.Type)
                .IsRequired()
                .HasConversion<short>();

            builder.Property(a => a.IsActive)
                .IsRequired();

            builder.HasIndex(x => new { x.Type, x.Code })
                .IsUnique()
                .HasDatabaseName("UIX_Nodes_Type_Code");
        }
    }
}
