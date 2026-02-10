using App.Core.Domain.Common.BarcodeTemplates;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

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
        private readonly IBarcodeTemplatesRepository barcodeTemplatesRepository;

        public DeleteBarcodeTemplateCommandHandler(IBarcodeTemplatesRepository barcodeTemplatesRepository)
        {
            this.barcodeTemplatesRepository = barcodeTemplatesRepository;
        }

        public override async Task HandleAsync(DeleteBarcodeTemplateCommand command, CancellationToken cancellationToken = default)
        {
            var barcodeTemplate = await barcodeTemplatesRepository.GetByIdAsync(command.Id, cancellationToken);

            barcodeTemplate.IfNull().Throw<NotFoundException>();

            barcodeTemplate.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            barcodeTemplate.Delete();

            await barcodeTemplatesRepository.RemoveAsync(barcodeTemplate, cancellationToken);
        }
    }
}
