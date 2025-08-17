using App.Framework.Exceptions;

namespace App.Core.Domain.Common.BarcodeTemplates
{
    public static class BarcodeTemplateExceptions 
    {
        public static ConflictException BarcodeTemplateMaskConflictException()
            => ConflictException.Create("الگوی بارکد تکراری است.");
    }
}
