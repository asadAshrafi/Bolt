namespace Bolt.Catalog.Application.Common
{
    public class ApiException : Exception
    {
        public int StatusCode { get; }
        public string ErrorCode { get; }
        public List<string>? Errors { get; }

        public ApiException(string message, int statusCode, string errorCode, List<string>? errors = null)
            : base(message)
        {
            StatusCode = statusCode;
            ErrorCode = errorCode;
            Errors = errors;
        }
    }
}
