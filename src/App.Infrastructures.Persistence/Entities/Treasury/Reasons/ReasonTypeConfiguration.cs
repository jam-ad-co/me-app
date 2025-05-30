using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Treasury.Reasons;
using App.Core.Domain.Accounting.Accounts;

namespace App.Infrastructures.Persistence.Entities.Treasury.Reasons
{
    internal class ReasonTypeConfiguration : IEntityTypeConfiguration<Reason>
    {
        public void Configure(EntityTypeBuilder<Reason> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.Reasons), Schemas.Treasury);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Title)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(Reason.TitleMaxLenght);

            builder.Property(x => x.SubsidiaryAccountId)
                .IsRequired();

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.HasOne<Account>()
                .WithMany()
                .HasForeignKey(x => x.SubsidiaryAccountId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Reasons_SubsidiaryAccountId");
        }
    }
}
