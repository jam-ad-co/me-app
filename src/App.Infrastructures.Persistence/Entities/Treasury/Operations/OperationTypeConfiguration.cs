using App.Core.Domain.Accounting.Accounts;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Treasury.Operations;

namespace App.Infrastructures.Persistence.Entities.Treasury.Operations
{
    internal class OperationTypeConfiguration : IEntityTypeConfiguration<Operation>
    {
        public void Configure(EntityTypeBuilder<Operation> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.Operations), Schemas.Treasury);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Title)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(Operation.TitleMaxLenght);

            builder.Property(x => x.SubsidiaryAccountId)
                .IsRequired();

            builder.Property(x => x.Type)
                .IsRequired()
                .HasConversion<short>();

            builder.Property(x => x.DetailedAccountType)
                .IsRequired()
                .HasConversion<short>();

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.HasOne<Account>()
                .WithMany()
                .HasForeignKey(x => x.SubsidiaryAccountId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Operations_SubsidiaryAccountId");
        }
    }
}
