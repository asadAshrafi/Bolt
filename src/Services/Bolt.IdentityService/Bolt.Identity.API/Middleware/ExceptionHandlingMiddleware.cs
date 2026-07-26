using System.Net;
using Bolt.Identity.API.Common;
using Bolt.Identity.Application.Common;
using FluentValidation;

namespace Bolt.Identity.API.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ValidationException ex)
            {
                await HandleValidationException(context, ex);
            }
            catch (ApiException ex) // ✅ Custom exception handling
            {
                await HandleApiException(context, ex);
            }
            catch (Exception ex)
            {
                await HandleException(context, ex);
            }
        }

        private async Task HandleValidationException(HttpContext context, ValidationException ex)
        {
            var errors = ex.Errors.Select(e => e.ErrorMessage).ToList();

            var response = ApiResponse<object>.FailureResponse(
                ErrorCodes.ValidationError.Message,
                errors,
                (int)HttpStatusCode.BadRequest
            );

            response.ErrorCode = ErrorCodes.ValidationError.Code;
            response.TraceId = context.TraceIdentifier;

            _logger.LogWarning(ex,
                "Validation error occurred. TraceId: {TraceId}",
                context.TraceIdentifier);

            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(response);
        }

        private async Task HandleApiException(HttpContext context, ApiException ex)
        {
            var response = ApiResponse<object>.FailureResponse(
                ex.Message,
                ex.Errors ?? new List<string>(),
                ex.StatusCode
            );

            response.ErrorCode = ex.ErrorCode;
            response.TraceId = context.TraceIdentifier;

            // ✅ Structured logging for custom API exception
            _logger.LogWarning(ex,
                "API exception occurred. TraceId: {TraceId}, ErrorCode: {ErrorCode}",
                context.TraceIdentifier,
                ex.ErrorCode);

            context.Response.StatusCode = ex.StatusCode;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(response);
        }

        private async Task HandleException(HttpContext context, Exception ex)
        {
            var response = ApiResponse<object>.FailureResponse(
                ErrorCodes.InternalServerError.Message,
                new List<string> { ex.Message },
                (int)HttpStatusCode.InternalServerError
            );

            response.ErrorCode = ErrorCodes.InternalServerError.Code;
            response.TraceId = context.TraceIdentifier;

            _logger.LogError(ex,
                "Unhandled exception occurred. TraceId: {TraceId}",
                context.TraceIdentifier);

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}
