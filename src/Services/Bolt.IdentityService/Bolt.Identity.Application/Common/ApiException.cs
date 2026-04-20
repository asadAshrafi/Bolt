using System.Net;

namespace Bolt.Identity.Application.Common
{
    public class ApiException : Exception
    {
        public int StatusCode { get; }
        public string ErrorCode { get; }
        public List<string>? Errors { get; }

        public ApiException(string message, string errorCode, int statusCode = (int)HttpStatusCode.UnprocessableEntity, List<string>? errors = null)
            : base(message)
        {
            StatusCode = statusCode;
            ErrorCode = errorCode;
            Errors = errors;
        }
    }
}
