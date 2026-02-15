using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Common.Expenses;
using App.Core.Domain.Common.DetailAccounts;

namespace App.Infrastructures.Persistence.Entities.Common.Expenses
{
    internal class ExpenseTypeConfiguration : IEntityTypeConfiguration<Expense>
    {
        public void Configure(EntityTypeBuilder<Expense> builder)
        {
            builder.ToTable(nameof(WriteDbContext.Expenses), Schemas.Common);

            //builder.HasKey(x => x.Id);

            //builder.Property(x => x.Id)
            //    .IsRequired()
            //    .ValueGeneratedNever();

            builder.HasOne<DetailAccount>()
                .WithMany()
                .HasForeignKey(x => x.Id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Expenses_DetailAccounts_Id");

            //builder.Property(x => x.Code)
            //    .IsRequired()
            //    .HasMaxLength(Expense.CodeMaxLength);

            //builder.Property(x => x.Title)
            //    .IsRequired()
            //    .HasMaxLength(Expense.TitleMaxLength);

            //builder.Property(x => x.IsActive)
            //    .IsRequired();

            //builder.HasIndex(x => x.Code)
            //    .IsUnique()
            //    .HasDatabaseName("UIX_Expenses_Code");

            //builder.HasIndex(x => x.Title)
            //    .IsUnique()
            //    .HasDatabaseName("UIX_Expenses_Title");
        }
    }
}
