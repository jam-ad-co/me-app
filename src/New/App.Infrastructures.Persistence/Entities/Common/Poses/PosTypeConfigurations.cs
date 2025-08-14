using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.Nodes;
using App.Core.Domain.Common.Poses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Common.Poses
{
    internal class PosTypeConfigurations : IEntityTypeConfiguration<Pos>
    {
        public void Configure(EntityTypeBuilder<Pos> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.Poses), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Code)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(Pos.CodeMaxLength);

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(Pos.TitleMaxLength);

            builder.Property(x => x.TerminalNumber)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(Pos.TerminalNumberMaxLenght);

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.Property(x => x.BankAccountId)
                .IsRequired();

            builder.HasOne<Node>()
                .WithMany()
                .HasForeignKey(x => x.Id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Poses_Nodes_Id");

            builder.HasOne<BankAccount>()
                .WithMany()
                .HasForeignKey(x => x.BankAccountId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Poses_BankAccounts_BankAccountId");

            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("UIX_Poses_Code");

            builder.HasIndex(x => x.TerminalNumber)
                .IsUnique()
                .HasDatabaseName("UIX_Poses_TerminalNumber");

            builder.HasIndex(x => x.BankAccountId)
                .HasDatabaseName("IX_Poses_BankAccountId");
        }
    }
}
