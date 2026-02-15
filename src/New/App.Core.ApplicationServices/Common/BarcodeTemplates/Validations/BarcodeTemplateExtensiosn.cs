using App.Core.Domain.Common.BarcodeTemplates;

namespace App.Core.ApplicationServices.Common.BarcodeTemplates.Validations
{
    public static class BarcodeTemplateExtensiosn
    {
        public static async Task EnsureMaskIsUnique(this IBarcodeTemplateRepository barcodeTemplateRepository,
            string mask, CancellationToken cancellationToken)
        {
            if (await barcodeTemplateRepository.MaskExistsAsync(mask, cancellationToken))
                throw BarcodeTemplateExceptions.BarcodeTemplateMaskConflictException();
        }

        public static bool MaskChanged(this BarcodeTemplate barcodeTemplate, string expectedMask) 
        {
            return barcodeTemplate.Mask != expectedMask;
        }
    }
}
