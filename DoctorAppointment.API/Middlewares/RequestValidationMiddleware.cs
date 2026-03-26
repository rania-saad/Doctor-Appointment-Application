// Middleware/RequestValidationMiddleware.cs
namespace DoctorAppointment.API.Middlewares
{
    public class RequestValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestValidationMiddleware> _logger;

        public RequestValidationMiddleware(RequestDelegate next, ILogger<RequestValidationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Skip validation for SignalR negotiate requests
            // NOTE: uncomment below code when add signalR hub to skip negotiation validation

            //if (context.Request.Path.StartsWithSegments("/notificationHub/negotiate") ||
            //    context.Request.Path.Value?.EndsWith("/negotiate") == true)
            //{
            //    await _next(context);
            //    return;
            //}

            // Validate Content-Type for POST/PUT/PATCH requests
            if (new[] { "POST", "PUT", "PATCH" }.Contains(context.Request.Method))
            {
                var contentType = context.Request.ContentType?.ToLower() ?? "";

                if (!contentType.Contains("application/json") &&
                    !contentType.Contains("multipart/form-data"))
                {
                    _logger.LogWarning(
                        "Invalid Content-Type: {ContentType} for {Method} {Path}",
                        contentType,
                        context.Request.Method,
                        context.Request.Path);

                    context.Response.StatusCode = StatusCodes.Status415UnsupportedMediaType;
                    await context.Response.WriteAsJsonAsync(new
                    {
                        error = "Unsupported Media Type. Use application/json"
                    });
                    return;
                }

                // Check request size
                if (context.Request.ContentLength > 10 * 1024 * 1024) // 10MB limit
                {
                    _logger.LogWarning(
                        "Request too large: {Size} bytes for {Path}",
                        context.Request.ContentLength,
                        context.Request.Path);

                    context.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
                    await context.Response.WriteAsJsonAsync(new
                    {
                        error = "Request payload too large. Maximum size is 10MB"
                    });
                    return;
                }
            }

            // Validate required headers
            if (!context.Request.Headers.ContainsKey("User-Agent"))
            {
                _logger.LogWarning("Request without User-Agent for {Path}", context.Request.Path);
            }

            await _next(context);
        }
    }
}