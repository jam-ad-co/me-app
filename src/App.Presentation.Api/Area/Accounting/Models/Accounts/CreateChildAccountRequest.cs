namespace App.Presentation.Api.Area.Accounting.Models.Accounts
{
    public class CreateChildAccountRequest
    {
        public short ParentId { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public bool CheckNormalBalance { get; set; }
    }

}
