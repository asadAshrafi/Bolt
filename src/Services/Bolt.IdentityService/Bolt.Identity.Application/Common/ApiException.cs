using System.Net;

namespace Bolt.Identity.Application.Common
{
    public class ApiException : Exception
    {
        public int StatusCode { get; }
        public string ErrorCode { get; }
        public List<string>? Errors { get; }

        public ApiException(Error error, int statusCode = (int)HttpStatusCode.UnprocessableEntity, List<string>? errors = null)
            : base(error.Message)
        {
            StatusCode = statusCode;
            ErrorCode = error.Code;
            Errors = errors;
        }
    }
}
