using App.Core.Domain.Common.Banks;
using App.Core.Domain.Common.Parties;
using App.Core.Domain.Treasury.ReceivableCheques;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Treasury.ReceivableCheques
{
    public class ReceivableChequeTypeConfiguration : IEntityTypeConfiguration<ReceivableCheque>
    {
        public void Configure(EntityTypeBuilder<ReceivableCheque> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.ReceivableCheques), Schemas.Treasury);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.PartyId)
                .IsRequired();

            builder.Property(x => x.BankId)
                .IsRequired();

            builder.Property(x => x.Number)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(ReceivableCheque.NumberMaxLength);

            builder.Property(x => x.SecondaryNumber)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(ReceivableCheque.SecondaryMaxLength);

            builder.Property(x => x.Serial)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(ReceivableCheque.SerialMaxLength);

            builder.Property(x => x.BranchTitle)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(ReceivableCheque.BranchTitleMaxLength);

            builder.Property(x => x.BranchCode)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(ReceivableCheque.BranchCodeMaxLength);

            builder.Property(x => x.AccountNumber)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(ReceivableCheque.AccountOwnerMaxLength);

            builder.Property(x => x.AccountOwner)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(ReceivableCheque.AccountOwnerMaxLength);

            builder.Property(x => x.DueDate)
                .IsRequired()
                .HasColumnType("date")
                .HasConversion(
                    date => date.ToDateTime(TimeOnly.MinValue),
                    dateTime => DateOnly.FromDateTime(dateTime));

            builder.Property(x => x.Amount)
                .IsRequired()
                .HasColumnType(ColumnTypes.Money);

            builder.Property(x => x.Description)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(ReceivableCheque.DescriptionMaxLength);

            builder.HasOne<Party>()
                .WithMany()
                .HasForeignKey(x => x.PartyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ReceivableCheques_Parties_PartyId");

            builder.HasOne<Bank>()
                .WithMany()
                .HasForeignKey(x => x.BankId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ReceivableCheques_Banks_BankId");

            builder.HasIndex(x => x.PartyId)
                .HasDatabaseName("IX_ReceivableCheque_PartyId");

            builder.HasIndex(x => x.BankId)
                .HasDatabaseName("IX_ReceivableCheque_BankId");
        }
    }
}
