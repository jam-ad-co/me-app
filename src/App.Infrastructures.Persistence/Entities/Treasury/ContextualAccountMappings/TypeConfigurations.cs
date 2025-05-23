//using App.Core.Domain.Treasury.ContextualAccountMappings;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;

//namespace App.Infrastructures.Persistence.Entities.Treasury.Receipts
//{
//    internal class ContextualAccountMappingTypeConfigiuration : IEntityTypeConfiguration<ContextualAccountMapping>
//    {
//        public void Configure(EntityTypeBuilder<ContextualAccountMapping> builder)
//        {
//            builder.ToTable(nameof(ApplicationDbContext.ContextualAccountMappings), Schemas.Treasury);

//            builder.HasKey(x => x.Id);

//            //builder.Property(x => x.Id)
//            //    .IsRequired()
//            //    .ValueGeneratedNever();
//        }
//    }
//}
