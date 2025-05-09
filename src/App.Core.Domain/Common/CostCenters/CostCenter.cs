using App.Core.Domain.Entites;

namespace App.Core.Domain.Common.CostCenters
{
    public class CostCenter : AuditableVersionedApplicationAggregateRoot<CostCenter, short>
    {
        public const int CodeMaxLength = 32;
        public const int TitleMaxLength = 256;

        private CostCenter()
        {
        }

        public CostCenter(short id, string code, string title, bool isActive, int detailedAccountId)
        {
            Id = id;
            Code = code;
            Title = title;
            IsActive = isActive;
            DetailedAccountId = detailedAccountId;

            RaiseCreatedEvent();
        }

        public string Code { get; private set; }
        public string Title { get; private set; }
        public bool IsActive { get; private set; }
        public int DetailedAccountId { get; private set; }

        public void Update(string code, string title, bool isActive)
        {
            Code = code;
            Title = title;
            IsActive = isActive;

            RaiseUpdatedEvent();
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }
    }

    public interface ICostCentersRepository : IRepository<CostCenter, short>
    {
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
    }
}
