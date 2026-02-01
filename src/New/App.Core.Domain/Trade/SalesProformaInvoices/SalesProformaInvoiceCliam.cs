using App.Framework.Domain.Entities;

namespace App.Core.Domain.Trade.SalesProformaInvoices
{
    public class SalesProformaInvoiceCliam : Entity<long>
    {
        public const int KeyMaxLength = 64;
        public const int ValueMaxLenght = 4000;

        private SalesProformaInvoiceCliam()
        {
        }

        public SalesProformaInvoiceCliam(long salesProformaInvoiceId, string key, string value)
        {
            SalesProformaInvoiceId = salesProformaInvoiceId;
            Key = key;
            Value = value;
        }

        public long SalesProformaInvoiceId { get; private set; }
        public string Key { get; private set; }
        public string Value { get; private set; }

        public void Update(string key, string value)
        {
            Key = key;
            Value = value;
        }
    }
}
