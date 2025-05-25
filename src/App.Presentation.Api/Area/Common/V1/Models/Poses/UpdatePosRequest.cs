namespace App.Presentation.Api.Area.Common.V1.Models.Poses
{
    public class UpdatePosRequest
    {
        public string Code { get; set; }
        public string TerminalNumber { get; set; }
        public bool IsActive { get; set; }
        public short BankAccountId { get; set; }
        public int Version { get; set; }
    }
}
