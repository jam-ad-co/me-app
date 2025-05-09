namespace App.Presentation.Api.Area.Accounting.V1.Models.Accounts
{
    public class CreateChildAccountRequest
    {
        public short ParentId { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public bool CheckNormalBalance { get; set; }
    }

}
