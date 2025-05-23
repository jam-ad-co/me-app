//using App.Core.Domain.Treasury.PredefinedAccountMappings;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;

//namespace App.Infrastructures.Persistence.Entities.Treasury.Receipts
//{
//    internal class PredefinedAccountMappingTypeConfigiuration : IEntityTypeConfiguration<PredefinedAccountMapping>
//    {
//        public void Configure(EntityTypeBuilder<PredefinedAccountMapping> builder)
//        {
//            builder.ToTable(nameof(ApplicationDbContext.PredefinedAccountMappings), Schemas.Treasury);

//            builder.HasKey(x => x.Id);

//            //builder.Property(x => x.Id)
//            //    .IsRequired()
//            //    .ValueGeneratedNever();
//        }
//    }
//}
