using App.Core.ApplicationServices.Common.BarcodeTemplates.Validations;
using App.Core.Domain.Common.BarcodeTemplates;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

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
        private readonly IBarcodeTemplateRepository barcodeTemplateRepository;

        public UpdateBarcodeTemplateCommandHandler(IBarcodeTemplateRepository barcodeTemplateRepository)
        {
            this.barcodeTemplateRepository = barcodeTemplateRepository;
        }

        public override async Task HandleAsync(UpdateBarcodeTemplateCommand command, CancellationToken cancellationToken = default)
        {
            var barcodeTemplate = await barcodeTemplateRepository.FindOrThrowAsync(command.Id, cancellationToken);

            barcodeTemplate.EnsureVersionUnchanged(command.Version);

            if (barcodeTemplate.MaskChanged(command.Mask))
                await barcodeTemplateRepository.EnsureMaskIsUnique(command.Mask, cancellationToken);

            barcodeTemplate.Update(command.Title, command.Mask, command.Type, command.IsActive, command.Description);
        }
    }
}
