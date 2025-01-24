using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Banks.Update
{
    public class UpdateBankCommand : ICommand
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public int Version { get; set; }
    }
}
