using App.Core.Domain.Common.CashDesks;
using App.Core.Domain.Common.Nodes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Common.CashDesks
{
    public class CashDeskTypeConfiguration : IEntityTypeConfiguration<CashDesk>
    {
        public void Configure(EntityTypeBuilder<CashDesk> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.CashDesks), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Code)
                .IsRequired()
                .IsUnicode(false)
                .HasMaxLength(CashDesk.CodeMaxLength);

            builder.Property(x => x.Title)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(CashDesk.TitleMaxLength);

            builder.HasOne<Node>()
                .WithMany()
                .HasForeignKey(x => x.Id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CashDesks_Nodes_Id");

            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("UIX_CashDesks_Code");

            builder.HasIndex(x => x.Title)
                .IsUnique()
                .HasDatabaseName("UIX_CashDesks_Title");
        }
    }
}
