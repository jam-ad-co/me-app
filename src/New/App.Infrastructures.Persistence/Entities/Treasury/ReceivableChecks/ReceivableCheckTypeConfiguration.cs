using App.Core.Domain.Common.Banks;
using App.Core.Domain.Common.DetailAccounts;
using App.Core.Domain.Common.Parties;
using App.Core.Domain.Treasury.Receipts;
using App.Core.Domain.Treasury.ReceivableChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Treasury.ReceivableChecks
{
    public class ReceivableCheckTypeConfiguration : IEntityTypeConfiguration<ReceivableCheck>
    {
        public void Configure(EntityTypeBuilder<ReceivableCheck> builder)
        {
            builder.ToTable(nameof(WriteDbContext.ReceivableChecks), Schemas.Treasury);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.ReceiptId)
                .IsRequired();

            builder.Property(x => x.PartyId)
                .IsRequired();

            builder.Property(x => x.BankId)
                .IsRequired();

            builder.Property(x => x.Number)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(ReceivableCheck.NumberMaxLength);

            builder.Property(x => x.SecondaryNumber)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(ReceivableCheck.SecondaryMaxLength);

            builder.Property(x => x.Serial)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(ReceivableCheck.SerialMaxLength);

            builder.Property(x => x.BranchTitle)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(ReceivableCheck.BranchTitleMaxLength);

            builder.Property(x => x.BranchCode)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(ReceivableCheck.BranchCodeMaxLength);

            builder.Property(x => x.AccountNumber)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(ReceivableCheck.AccountOwnerMaxLength);

            builder.Property(x => x.AccountOwner)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(ReceivableCheck.AccountOwnerMaxLength);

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
                .HasMaxLength(ReceivableCheck.DescriptionMaxLength);

            builder.Property(x => x.State)
                .IsRequired()
                .HasConversion<short>();

            builder.Property(x => x.StateNodeId)
                .IsRequired();

            builder.Property(x => x.StateIssueDate)
                .IsRequired()
                .HasColumnType("date")
                .HasConversion(
                    date => date.ToDateTime(TimeOnly.MinValue),
                    dateTime => DateOnly.FromDateTime(dateTime));

            builder.HasOne<Receipt>()
                .WithMany()
                .HasForeignKey(x => x.ReceiptId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ReceivableChecks_Receipts_ReceiptId");

            builder.HasOne<Party>()
                .WithMany()
                .HasForeignKey(x => x.PartyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ReceivableChecks_Parties_PartyId");

            builder.HasOne<DetailAccount>()
                .WithMany()
                .HasForeignKey(x => x.StateNodeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ReceivableChecks_DetailAccounts_StateNodeId");

            builder.HasOne<Bank>()
                .WithMany()
                .HasForeignKey(x => x.BankId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ReceivableChecks_Banks_BankId");

            builder.HasIndex(x => x.Number)
                .HasDatabaseName("UIX_ReceivableChecks_Number");

            builder.HasIndex(x => x.ReceiptId)
                .HasDatabaseName("IX_ReceivableChecks_ReceiptId");

            builder.HasIndex(x => x.PartyId)
                .HasDatabaseName("IX_ReceivableChecks_PartyId");

            builder.HasIndex(x => x.StateNodeId)
                .HasDatabaseName("IX_ReceivableChecks_StateNodeId");

            builder.HasIndex(x => x.BankId)
                .HasDatabaseName("IX_ReceivableChecks_BankId");

            builder.OwnsMany(x => x.Histories, history =>
            {
                history.ToTable(nameof(WriteDbContext.ReceivableCheckHistories), Schemas.Treasury);

                history.WithOwner()
                    .HasForeignKey(x => x.ReceivableCheckId)
                    .HasConstraintName("FK_ReceivableCheckHistories_ReceivableChecks_ReceivableCheckId");

                history.HasKey(x => x.Id);

                history.Property(x => x.Id)
                    .IsRequired();

                history.Property(x => x.NodeId)
                    .IsRequired();

                history.Property(x => x.State)
                    .IsRequired()
                    .HasConversion<short>();

                history.Property(x => x.IssueDate)
                    .IsRequired()
                    .HasColumnType("date")
                    .HasConversion(
                        date => date.ToDateTime(TimeOnly.MinValue),
                        dateTime => DateOnly.FromDateTime(dateTime));

                history.Property(x => x.ReferenceType)
                    .IsRequired()
                    .HasConversion<short>();

                history.Property(x => x.ReferenceId)
                    .IsRequired();

                history.HasOne<DetailAccount>()
                    .WithMany()
                    .HasForeignKey(x => x.NodeId)
                    .HasConstraintName("FK_ReceivableCheckHistories_Nodes_Node");

                history.HasIndex(x => x.ReceivableCheckId)
                    .HasDatabaseName("IX_ReceivableCheckHistories_ReceivableCheckId");

                history.HasIndex(x => x.NodeId)
                    .HasDatabaseName("IX_ReceivableCheckHistories_NodeId");
            });
        }
    }
}
