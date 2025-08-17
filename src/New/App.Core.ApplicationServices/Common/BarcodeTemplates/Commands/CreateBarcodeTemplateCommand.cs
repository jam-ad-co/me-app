using App.Core.Domain.Common.BarcodeTemplates;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.BarcodeTemplates.Commands
{
    public class CreateBarcodeTemplateCommand : ICommand<int>
    {
        public CreateBarcodeTemplateCommand(string title, string mask, BarcodeTemplateType type, bool isActive, string description)
        {
            Title = title;
            Mask = mask;
            Type = type;
            IsActive = isActive;
            Description = description;
        }

        public string Title { get; set; }
        public string Mask { get; set; }
        public BarcodeTemplateType Type { get; set; }
        public bool IsActive { get; set; }
        public string Description { get; set; }
    }

    public class CreateBarcodeTemplateCommandHandler : ApplicationCommandHandler<CreateBarcodeTemplateCommand, int> 
    {
        private readonly IBarcodeTemplatesRepository barcodeTemplatesRepository;

        public CreateBarcodeTemplateCommandHandler(IBarcodeTemplatesRepository barcodeTemplatesRepository)
        {
            this.barcodeTemplatesRepository = barcodeTemplatesRepository;
        }

        public override async Task<int> HandleAsync(CreateBarcodeTemplateCommand command, CancellationToken cancellationToken = default)
        {
            var maskIsDuplicate = await barcodeTemplatesRepository.MaskExistsAsync(command.Mask, cancellationToken);
            maskIsDuplicate.IfTrue().Throw(BarcodeTemplateExceptions.BarcodeTemplateMaskConflictException);

            var id = await barcodeTemplatesRepository.GenerateNextIdAsync(cancellationToken);

            var barcodeTemplate = new BarcodeTemplate(id, command.Title, command.Mask, command.Type, command.IsActive, command.Description);

            await barcodeTemplatesRepository.AddAsync(barcodeTemplate);

            return id;
        }
    }
}
