using Bolt.Catalog.API.Common;
using Bolt.Catalog.Application.Common;
using System.Text.Json;

namespace Bolt.Catalog.API.Middleware
{
    public class DuplicateKeyMiddleware
    {
        private readonly RequestDelegate _next;

        public DuplicateKeyMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            context.Request.EnableBuffering();

            using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
            var body = await reader.ReadToEndAsync();

            context.Request.Body.Position = 0;

            if (!string.IsNullOrWhiteSpace(body))
            {
                if (HasDuplicateKeys(body))
                {
                    var response = new ApiResponse<object>
                    {
                        Success = false,
                        Message = ErrorCodes.ValidationError.Message,
                        Errors = new List<string> { "Duplicate JSON keys are not allowed" },
                        StatusCode = StatusCodes.Status400BadRequest,
                        ErrorCode = ErrorCodes.ValidationError.Code,
                        TraceId = context.TraceIdentifier
                    };

                    context.Response.StatusCode = 400;
                    context.Response.ContentType = "application/json";

                    await context.Response.WriteAsJsonAsync(response);
                    return;
                }
            }

            await _next(context);
        }

        private bool HasDuplicateKeys(string json)
        {
            using var document = JsonDocument.Parse(json);

            return CheckDuplicates(document.RootElement);
        }

        private bool CheckDuplicates(JsonElement element)
        {
            if (element.ValueKind == JsonValueKind.Object)
            {
                var keys = new HashSet<string>();

                foreach (var prop in element.EnumerateObject())
                {
                    if (!keys.Add(prop.Name))
                        return true;

                    if (CheckDuplicates(prop.Value))
                        return true;
                }
            }

            if (element.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in element.EnumerateArray())
                {
                    if (CheckDuplicates(item))
                        return true;
                }
            }

            return false;
        }
    }
}
