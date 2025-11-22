using App.Shared.ApplicationsServices.ReadModels;

namespace App.Core.ApplicationServices.Common.Banks.DTOs
{
    public class BankReadModel : VersionableAuditableReadModel<short>
    {
        public string Title { get; set; }
    }
}
