using App.Core.Domain.Common.BarcodeTemplates;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.BarcodeTemplates.Commands
{
    public class UpdateBarcodeTemplateCommand : ICommand
    {
        public UpdateBarcodeTemplateCommand(int id, string title, string mask, BarcodeTemplateType type, bool isActive, 
            string description, int? version)
        {
            Id = id;
            Title = title;
            Mask = mask;
            Type = type;
            IsActive = isActive;
            Description = description;
            Version = version;
        }

        public int Id { get; set; }
        public string Title { get; set; }
        public string Mask { get; set; }
        public BarcodeTemplateType Type { get; set; }
        public bool IsActive { get; set; }
        public string Description { get; set; }
        public int? Version { get; set; }
    }

    public class UpdateBarcodeTemplateCommandHandler : ApplicationCommandHandler<UpdateBarcodeTemplateCommand>
    {
        private readonly IBarcodeTemplatesRepository barcodeTemplatesRepository;

        public UpdateBarcodeTemplateCommandHandler(IBarcodeTemplatesRepository barcodeTemplatesRepository)
        {
            this.barcodeTemplatesRepository = barcodeTemplatesRepository;
        }

        public override async Task HandleAsync(UpdateBarcodeTemplateCommand command, CancellationToken cancellationToken = default)
        {
            var barcodeTemplate = await barcodeTemplatesRepository.GetByIdAsync(command.Id, cancellationToken);

            barcodeTemplate.IfNull().Throw<NotFoundException>();

            barcodeTemplate.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            if (command.Mask != barcodeTemplate.Mask) 
            {
                var maskIsDuplicate = await barcodeTemplatesRepository.MaskExistsAsync(command.Mask, cancellationToken);
                maskIsDuplicate.IfTrue().Throw(BarcodeTemplateExceptions.BarcodeTemplateMaskConflictException);            
            }

            barcodeTemplate.Update(command.Title, command.Mask, command.Type, command.IsActive, command.Description);

            await barcodeTemplatesRepository.UpdateAsync(barcodeTemplate, cancellationToken);
        }
    }
}
