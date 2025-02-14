namespace App.Presentation.Api.Controllers.Accounting.Models.Accounts
{
    public class CreateChildAccountRequest
    {
        public long ParentId { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public bool CheckNormalBalance { get; set; }
    }

}
