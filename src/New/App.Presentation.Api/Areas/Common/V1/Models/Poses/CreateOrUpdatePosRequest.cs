namespace App.Presentation.Api.Areas.Common.V1.Models.Poses
{
    public class CreateOrUpdatePosRequest
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public string TerminalNumber { get; set; }
        public bool IsActive { get; set; }
        public int BankAccountId { get; set; }
    }
}
