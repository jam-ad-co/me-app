using App.Core.Domain.Common.BarcodeTemplates;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Common.BarcodeTemplates.Commands
{
    public class DeleteBarcodeTemplateCommand : ICommand
    {
        public DeleteBarcodeTemplateCommand(int id, int? version)
        {
            Id = id;
            Version = version;
        }

        public int Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteBarcodeTemplateCommandHandler : ApplicationCommandHandler<DeleteBarcodeTemplateCommand>
    {
        private readonly IBarcodeTemplateRepository barcodeTemplateRepository;

        public DeleteBarcodeTemplateCommandHandler(IBarcodeTemplateRepository barcodeTemplateRepository)
        {
            this.barcodeTemplateRepository = barcodeTemplateRepository;
        }

        public override async Task HandleAsync(DeleteBarcodeTemplateCommand command, CancellationToken cancellationToken = default)
        {
            var barcodeTemplate = await barcodeTemplateRepository.FindOrThrowAsync(command.Id, cancellationToken);

            barcodeTemplate.EnsureVersionUnchanged(command.Version);

            barcodeTemplate.Delete();

            await barcodeTemplateRepository.RemoveAsync(barcodeTemplate, cancellationToken);
        }
    }
}
