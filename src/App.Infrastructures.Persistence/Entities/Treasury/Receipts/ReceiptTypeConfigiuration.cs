using App.Core.Domain.Accounting.Accounts;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.Banks;
using App.Core.Domain.Common.CashBoxes;
using App.Core.Domain.Common.FinancialPeriods;
using App.Core.Domain.Common.Poses;
using App.Core.Domain.Treasury.Operations;
using App.Core.Domain.Treasury.Reasons;
using App.Core.Domain.Treasury.Receipts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Treasury.Receipts
{
    internal class ReceiptTypeConfigiuration : IEntityTypeConfiguration<Receipt>
    {
        public void Configure(EntityTypeBuilder<Receipt> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.Receipts), Schemas.Treasury);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Number)
                .IsRequired();

            builder.Property(x => x.SecondaryNumber)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(Receipt.SecondaryNumberMaxLength);

            builder.Property(x => x.Date)
                .IsRequired()
                .HasColumnType("date")
                .HasConversion(
                    date => date.ToDateTime(TimeOnly.MinValue),
                    dateTime => DateOnly.FromDateTime(dateTime));

            builder.Property(x => x.FinancialPeriodId)
                .IsRequired();

            builder.Property(x => x.TotalAmount)
                .IsRequired()
                .HasColumnType(ColumnTypes.Money);

            builder.Property(x => x.ReasonId)
                .IsRequired();

            builder.Property(x => x.SubsidiaryAccountId)
                .IsRequired();

            builder.Property(x => x.DetailedAccountId)
                .IsRequired();

            builder.Property(x => x.Description)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(Receipt.DescriptionMaxLength);

            builder.HasOne<FinancialPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FinancialPeriodId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Receipts_FinancialPeriodId");

            builder.HasOne<Reason>()
                .WithMany()
                .HasForeignKey(x => x.ReasonId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Receipts_ReasonId");

            builder.HasOne<Account>()
                .WithMany()
                .HasForeignKey(x => x.SubsidiaryAccountId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Receipts_SubsidiaryAccountId");

            builder.HasOne<DetailedAccount>()
                .WithMany()
                .HasForeignKey(x => x.DetailedAccountId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Receipts_DetailedAccountId");

            builder.HasIndex(x => new { x.FinancialPeriodId, x.Number })
                .IsUnique()
                .HasDatabaseName("UIX_Receipts_FinancialPeriodId_Number");

            builder.HasIndex(x => new { x.FinancialPeriodId, x.DetailedAccountId })
                .IsUnique()
                .HasDatabaseName("UIX_Receipts_FinancialPeriodId_DetailedAccountId");

            builder.HasIndex(x => new { x.FinancialPeriodId, x.Date })
                .HasDatabaseName("IX_Receipts_FinancialPeriodId_Date");

            builder.HasIndex(x => new { x.FinancialPeriodId, x.SecondaryNumber })
                .HasDatabaseName("IX_Receipts_FinancialPeriodId_SecondaryNumber");


            builder.OwnsMany(x => x.Cashes, cash =>
            {
                cash.ToTable(nameof(ApplicationDbContext.ReceiptCashes), Schemas.Treasury);

                cash.WithOwner()
                    .HasForeignKey(x => x.ReceiptId)
                    .HasConstraintName("FK_ReceiptCashes_ReceiptId");

                cash.HasKey(x => x.Id);

                cash.Property(x => x.OperationId)
                    .IsRequired();

                cash.Property(x => x.SubsidiaryAccountId)
                    .IsRequired();

                cash.Property(x => x.CashBoxId)
                    .IsRequired();

                cash.Property(x => x.Amount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                cash.Property(x => x.Description)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptCash.DescriptionMaxLength);

                cash.HasOne<Operation>()
                    .WithMany()
                    .HasForeignKey(x => x.OperationId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptCashes_OperationId");

                cash.HasOne<Account>()
                    .WithMany()
                    .HasForeignKey(x => x.SubsidiaryAccountId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptCashes_SubsidiaryAccountId");

                cash.HasOne<CashBox>()
                    .WithMany()
                    .HasForeignKey(x => x.CashBoxId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptCashes_CashBoxId");
            });


            builder.OwnsMany(x => x.Banks, bank =>
            {
                bank.ToTable(nameof(ApplicationDbContext.ReceiptBanks), Schemas.Treasury);

                bank.WithOwner()
                    .HasForeignKey(x => x.ReceiptId)
                    .HasConstraintName("FK_ReceiptBanks_ReceiptId");

                bank.HasKey(x => x.Id);

                bank.Property(x => x.OperationId)
                    .IsRequired();

                bank.Property(x => x.SubsidiaryAccountId)
                    .IsRequired();

                bank.Property(x => x.BankAccountId)
                    .IsRequired();

                bank.Property(x => x.Date)
                    .IsRequired()
                    .HasColumnType("date")
                    .HasConversion(
                        date => date.ToDateTime(TimeOnly.MinValue),
                        dateTime => DateOnly.FromDateTime(dateTime));

                bank.Property(x => x.Description)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptBank.ReferenceNumberMaxLength);

                bank.Property(x => x.Amount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                bank.Property(x => x.Description)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptBank.DescriptionMaxLength);

                bank.HasOne<Operation>()
                    .WithMany()
                    .HasForeignKey(x => x.OperationId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptBanks_OperationId");

                bank.HasOne<Account>()
                    .WithMany()
                    .HasForeignKey(x => x.SubsidiaryAccountId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptBanks_SubsidiaryAccountId");

                bank.HasOne<BankAccount>()
                    .WithMany()
                    .HasForeignKey(x => x.BankAccountId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptBanks_BankAccountId");
            });
            

            builder.OwnsMany(x => x.Poses, pos =>
            {
                pos.ToTable(nameof(ApplicationDbContext.ReceiptPoses), Schemas.Treasury);

                pos.WithOwner()
                    .HasForeignKey(x => x.ReceiptId)
                    .HasConstraintName("FK_ReceiptPoses_ReceiptId");

                pos.HasKey(x => x.Id);

                pos.Property(x => x.OperationId)
                    .IsRequired();

                pos.Property(x => x.SubsidiaryAccountId)
                    .IsRequired();

                pos.Property(x => x.PosId)
                    .IsRequired();

                pos.Property(x => x.Date)
                    .IsRequired()
                    .HasColumnType("date")
                    .HasConversion(
                        date => date.ToDateTime(TimeOnly.MinValue),
                        dateTime => DateOnly.FromDateTime(dateTime));

                pos.Property(x => x.Description)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptPos.ReferenceNumberMaxLength);

                pos.Property(x => x.Amount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                pos.Property(x => x.Description)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptPos.DescriptionMaxLength);

                pos.HasOne<Operation>()
                    .WithMany()
                    .HasForeignKey(x => x.OperationId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptPoses_OperationId");

                pos.HasOne<Account>()
                    .WithMany()
                    .HasForeignKey(x => x.SubsidiaryAccountId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptPoses_SubsidiaryAccountId");

                pos.HasOne<Pos>()
                    .WithMany()
                    .HasForeignKey(x => x.PosId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptPoses_PosId");
            });


            builder.OwnsMany(x => x.Cheques, cheque =>
            {
                cheque.ToTable(nameof(ApplicationDbContext.ReceiptCheques), Schemas.Treasury);

                cheque.WithOwner()
                    .HasForeignKey(x => x.ReceiptId)
                    .HasConstraintName("FK_ReceiptCheques_ReceiptId");

                cheque.HasKey(x => x.Id);

                cheque.Property(x => x.ReceivableChequeId)
                    .IsRequired();

                cheque.Property(x => x.OperationId)
                    .IsRequired();

                cheque.Property(x => x.SubsidiaryAccountId)
                    .IsRequired();

                cheque.Property(x => x.CashBoxId)
                    .IsRequired();

                cheque.Property(x => x.BankId)
                    .IsRequired();

                cheque.Property(x => x.Number)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptCheque.NumberMaxLength);

                cheque.Property(x => x.SecondaryNumber)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptCheque.SecondaryMaxLength);

                cheque.Property(x => x.Serial)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptCheque.SerialMaxLength);

                cheque.Property(x => x.BranchTitle)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptCheque.BranchTitleMaxLength);

                cheque.Property(x => x.BranchCode)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptCheque.BranchCodeMaxLength);

                cheque.Property(x => x.AccountNumber)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptCheque.AccountOwnerMaxLength);

                cheque.Property(x => x.AccountOwner)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptCheque.AccountOwnerMaxLength);

                cheque.Property(x => x.DueDate)
                    .IsRequired()
                    .HasColumnType("date")
                    .HasConversion(
                        date => date.ToDateTime(TimeOnly.MinValue),
                        dateTime => DateOnly.FromDateTime(dateTime));

                cheque.Property(x => x.Amount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                cheque.Property(x => x.Description)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptCheque.DescriptionMaxLength);

                cheque.HasOne<Operation>()
                    .WithMany()
                    .HasForeignKey(x => x.OperationId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptCheques_OperationId");

                cheque.HasOne<Account>()
                    .WithMany()
                    .HasForeignKey(x => x.SubsidiaryAccountId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptCheques_SubsidiaryAccountId");

                cheque.HasOne<CashBox>()
                    .WithMany()
                    .HasForeignKey(x => x.CashBoxId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptCheques_CashBoxId");

                cheque.HasOne<Bank>()
                    .WithMany()
                    .HasForeignKey(x => x.BankId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptCheques_BankId");
            });
        }
    }
}
