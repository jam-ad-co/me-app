using App.Core.Domain.Common.Parties;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Common.Groups;
using App.Core.Domain.Common.Nodes;

namespace App.Infrastructures.Persistence.Entities.Common.Parties
{
    internal class PartyTypeConfiguration : IEntityTypeConfiguration<Party>
    {
        public void Configure(EntityTypeBuilder<Party> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.Parties), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.DisplayName)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(Party.DisplayNameMaxLength);

            builder.Property(x => x.Code)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(Party.CodeMaxLength);

            builder.Property(x => x.GroupId)
                .IsRequired(false);

            builder.Property(x => x.Type)
                .IsRequired()
                .HasConversion<byte>();

            builder.Property(x => x.NationalIdentityCode)
                .IsUnicode(false)
                .HasMaxLength(Party.NationalIdentityCodeMaxLength);

            builder.Property(x => x.EconomicCode)
                .IsUnicode(false)
                .HasMaxLength(Party.EconomicCodeMaxLength);

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.HasOne<Node>()
                .WithMany()
                .HasForeignKey(x => x.Id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Parties_Nodes_Id");

            builder.HasOne<Group>()
                .WithMany()
                .HasForeignKey(x => x.GroupId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Parties_Groups_GroupId");

            builder.HasIndex(x => x.GroupId)
                .HasDatabaseName("IX_Parties_GroupId");

            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("UIX_Parties_Code");

        }
    }
}