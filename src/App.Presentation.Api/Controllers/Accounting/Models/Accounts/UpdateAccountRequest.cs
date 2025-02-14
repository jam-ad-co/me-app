namespace App.Presentation.Api.Controllers.Accounting.Models.Accounts
{
    public class UpdateAccountRequest
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public int Version { get; set; }
        public bool CheckNormalBalance { get; set; }
    }
    
}
