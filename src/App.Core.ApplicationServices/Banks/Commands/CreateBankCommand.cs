using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Banks.Commands
{
    public class CreateBankCommand : ICommand<long>
    {
        public CreateBankCommand(string title)
        {
            Title = title;
        }

        public string Title { get; set; }
    }
}
