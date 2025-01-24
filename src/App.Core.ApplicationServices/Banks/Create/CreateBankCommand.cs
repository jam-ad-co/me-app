using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Banks.Create
{
    public class CreateBankCommand : ICommand<long>
    {
        public string Title { get; set; }
    }
}
