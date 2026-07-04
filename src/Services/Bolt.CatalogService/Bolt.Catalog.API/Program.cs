using Bolt.Catalog.API.Common;
using Bolt.Catalog.API.DependencyInjection;
using Bolt.Catalog.API.Middleware;
using Bolt.Catalog.Application.Common;
using Bolt.Catalog.Application.DependencyInjection;
using Bolt.Catalog.Infrastructure.DependencyInjection;
using Bolt.Identity.API.Middleware;
using Microsoft.AspNetCore.Mvc;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

#region 🔥 Serilog Configuration

Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithThreadId()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

#endregion

#region 🔥 Controllers + Validation Handling

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var allErrors = context.ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .SelectMany(x => x.Value!.Errors)
                .ToList();

            var hasJsonError = allErrors.Any(e =>
                e.ErrorMessage.Contains("could not be converted", StringComparison.OrdinalIgnoreCase) ||
                e.Exception is System.Text.Json.JsonException
            );

            List<string> errors;

            if (hasJsonError)
            {
                errors = new List<string> { "Invalid JSON" };
            }
            else
            {
                errors = allErrors
                    .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                        ? "Invalid request"
                        : e.ErrorMessage)
                    .Distinct()
                    .ToList();
            }

            var response = new ApiResponse<object>
            {
                Success = false,
                Message = ErrorCodes.ValidationError.Message,
                Errors = errors,
                StatusCode = StatusCodes.Status400BadRequest,
                ErrorCode = ErrorCodes.ValidationError.Code,
                TraceId = context.HttpContext.TraceIdentifier
            };

            return new BadRequestObjectResult(response);
        };
    });

#endregion

#region 🔥 Swagger

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#endregion
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
#region 🔥 DI

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);
#endregion

var app = builder.Build();
app.UseCors("AllowAll");
#region 🔥 Middleware Pipeline (ORDER MATTERS)

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ✅ Add TraceId to ALL logs FIRST
app.Use(async (context, next) =>
{
    using (Serilog.Context.LogContext.PushProperty("TraceId", context.TraceIdentifier))
    {
        await next();
    }
});

// ✅ Request logging (now includes TraceId)
app.UseSerilogRequestLogging();

app.UseHttpsRedirection();

// ✅ Custom validations
app.UseMiddleware<DuplicateKeyMiddleware>();

// ✅ Global exception handling
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

#endregion

app.Run();