using App.Shared.Domain.Entites;

namespace App.Core.Domain.Treasury.PayableChecks.Statuses
{
    public abstract class PayableCheckStatus : IEnum
    {
        public static PayableCheckStatus FromId(int id)
        {
            return id switch
            {
                1 => Issued.Instance,
                2 => Cleared.Instance,
                3 => Returned.Instance,
                _ => throw new InvalidOperationException($"شناسه {id} معتبر نیست.")
            };
        }

        public abstract int Id { get; }
        public abstract string Name { get; }
        public abstract string Title { get; }

        public virtual bool CanUpdate() => false;
        public virtual bool CanDelete() => false;
        public virtual bool CanClear() => false;
        public virtual bool CanReturn() => false;
    }
}
