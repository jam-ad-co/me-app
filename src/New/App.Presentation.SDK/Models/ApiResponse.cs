namespace App.Presentation.SDK.Models
{

    public class VoidType 
    {
    }

    public class ApiResponse<T>
    {
        private const string SuccessStatus = "success";
        public string Status { get; set; }
        public string Message { get; set; }
        public string ErrorCode { get; set; }
        public object Errors { get; set; }
        public bool IsSuccess => Status == SuccessStatus;
        public T Data { get; set; }

        public static ApiResponse<T> Unknown() 
        {
            return new ApiResponse<T>()
            {
                Status = "ex",
                Message = "خطا در برقراری ارتباط با سرور",
                ErrorCode = "Unknown",
                Errors = null,
                Data = default,
            };
        }
    }
}
