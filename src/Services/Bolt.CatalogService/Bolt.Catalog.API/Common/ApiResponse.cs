namespace Bolt.Catalog.API.Common
{
    using Bolt.Catalog.Application.Common;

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

        // FAILURE (Using the new centralized Error class)
        public static ApiResponse<T> FailureResponse(
            Error error,
            int statusCode = 400,
            List<string>? errors = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = error.Message,     // Automatically pulls centralized message
                ErrorCode = error.Code,       // Automatically pulls centralized code
                StatusCode = statusCode,
                Errors = errors
            };
        }

        // Kept for backward compatibility or highly specific ad-hoc errors
        public static ApiResponse<T> FailureResponse(
            string message,
            List<string>? errors = null,
            int statusCode = 400,
            string? errorCode = null)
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
