namespace App.Presentation.Api.Area.Accounting.V1.Models.Accounts
{
    public class UpdateAccountRequest
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public bool CheckNormalBalance { get; set; }
        public int Version { get; set; }
    }

}
