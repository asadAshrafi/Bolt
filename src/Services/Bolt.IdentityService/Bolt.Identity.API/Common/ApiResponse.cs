namespace Bolt.Identity.API.Common
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public T? Data { get; set; }

        public List<string>? Errors { get; set; }

        public int StatusCode { get; set; }
        public string? ErrorCode { get; set; }

        public string? TraceId { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // SUCCESS
        public static ApiResponse<T> SuccessResponse(T data, string message = "Request successful")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                StatusCode = 200
            };
        }

        // FAILURE
        public static ApiResponse<T> FailureResponse(
            string message,
            List<string>? errors = null,
            int statusCode = 400,
            string errorCode = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Errors = errors,
                StatusCode = statusCode,
                ErrorCode = errorCode
            };
        }
    }
}
