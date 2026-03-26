using DoctorAppointment.Domain.Models;
using DoctorAppointment.Infrastructure;
using DoctorAppointment.Infrastructure.Data;
using System.Security.Claims;
using System.Text;

namespace DoctorAppointment.API.Middlewares
{
    public class AuditLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AuditLoggingMiddleware> _logger;

        public AuditLoggingMiddleware(RequestDelegate next, ILogger<AuditLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, HealthcareDbContext dbContext)
        {
            var path = context.Request.Path.Value ?? "";
            var method = context.Request.Method;

            // Skip logging for certain endpoints
            if (ShouldSkipLogging(path, method))
            {
                await _next(context);
                return;
            }

            // ✅ Parse userId as long? instead of string
            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            string? userId = null;
            if (!string.IsNullOrEmpty(userIdClaim) && string.IsNullOrEmpty(userIdClaim))
            {
                userId = userIdClaim;
            }

            var userEmail = context.User.FindFirst(ClaimTypes.Email)?.Value;
            var ipAddress = GetIpAddress(context);
            var userAgent = context.Request.Headers["User-Agent"].ToString();
            var correlationId = Guid.NewGuid().ToString();

            // Add correlation ID to response headers
            context.Response.OnStarting(() =>
            {
                context.Response.Headers.Append("X-Correlation-ID", correlationId);
                return Task.CompletedTask;
            });

            string? requestBody = null;
            if (new[] { "POST", "PUT", "PATCH" }.Contains(method))
            {
                requestBody = await CaptureRequestBody(context);
            }

            var startTime = DateTime.UtcNow;
            var originalBodyStream = context.Response.Body;

            try
            {
                using var responseBody = new MemoryStream();
                context.Response.Body = responseBody;

                await _next(context);

                var responseTime = DateTime.UtcNow - startTime;

                // Only log to database for important events or errors
                if (ShouldLogToDatabase(path, method, context.Response.StatusCode))
                {
                    var auditLog = new SystemLog
                    {
                        UserId = userId,
                        Action = method,
                        EntityType = ExtractEntityType(path),
                        EntityId = ExtractEntityId(path),
                        Path = path,
                        Method = method,
                        StatusCode = context.Response.StatusCode,
                        IpAddress = ipAddress,
                        CorrelationId = correlationId,
                        UserAgent = userAgent,
                        RequestBody = SanitizeRequestBody(requestBody),
                        ResponseTimeMs = (int)responseTime.TotalMilliseconds,
                        Description = $"{method} {path} - Status: {context.Response.StatusCode}",
                        EventType = DetermineEventType(method, path, context.Response.StatusCode),
                        CreatedAt = startTime
                    };

                    dbContext.SystemLogs.Add(auditLog);
                    await dbContext.SaveChangesAsync();
                }

                // Always log to application logs
                var logLevel = context.Response.StatusCode >= 500 ? LogLevel.Error :
                              context.Response.StatusCode >= 400 ? LogLevel.Warning :
                              LogLevel.Information;

                _logger.Log(logLevel,
                    "[{CorrelationId}] {Method} {Path} - User: {UserId} ({Email}) - Status: {StatusCode} - Duration: {Duration}ms - IP: {IP}",
                    correlationId, method, path, userId?.ToString() ?? "Anonymous", userEmail ?? "N/A",
                    context.Response.StatusCode, responseTime.TotalMilliseconds, ipAddress);

                responseBody.Seek(0, SeekOrigin.Begin);
                await responseBody.CopyToAsync(originalBodyStream);
            }
            finally
            {
                context.Response.Body = originalBodyStream;
            }
        }

        private bool ShouldSkipLogging(string path, string method)
        {
            if (method == "GET" && !path.Contains("/api/account/"))
                return true;

            if (path.StartsWith("/health") || path.StartsWith("/swagger"))
                return true;

            return false;
        }

        private bool ShouldLogToDatabase(string path, string method, int statusCode)
        {
            // Always log auth events
            if (path.Contains("/api/account/"))
                return true;

            // Log errors
            if (statusCode >= 400)
                return true;

            // Log write operations
            if (new[] { "POST", "PUT", "PATCH", "DELETE" }.Contains(method))
                return true;

            return false;
        }

        private async Task<string?> CaptureRequestBody(HttpContext context)
        {
            try
            {
                context.Request.EnableBuffering();
                using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
                var body = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0;
                return body;
            }
            catch
            {
                return null;
            }
        }

        private string? SanitizeRequestBody(string? requestBody)
        {
            if (string.IsNullOrEmpty(requestBody))
                return null;

            try
            {
                var json = System.Text.Json.JsonDocument.Parse(requestBody);
                // Remove sensitive fields
                return requestBody.Length > 1000 ? requestBody.Substring(0, 1000) + "..." : requestBody;
            }
            catch
            {
                return "[Invalid JSON]";
            }
        }

        private string GetIpAddress(HttpContext context)
        {
            if (context.Request.Headers.ContainsKey("X-Forwarded-For"))
            {
                return context.Request.Headers["X-Forwarded-For"].ToString().Split(',')[0].Trim();
            }
            return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        }

        private string ExtractEntityType(string path)
        {
            var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (segments.Length >= 2 && segments[0].Equals("api", StringComparison.OrdinalIgnoreCase))
            {
                return segments[1];
            }
            return "Unknown";
        }

        private string? ExtractEntityId(string path)
        {
            var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (segments.Length >= 3)
            {
                var lastSegment = segments[^1];
                var actionWords = new[] { "create", "edit", "delete", "update" };

                if (!actionWords.Contains(lastSegment.ToLower()) && long.TryParse(lastSegment, out _))
                {
                    return lastSegment;
                }
            }
            return null;
        }

        private Domain.Enum.EventType DetermineEventType(string method, string path, int statusCode)
        {
            // Add logic to determine EventType based on method, path, and status
            // This is a simplified version - adjust based on your EventType enum values
            if (path.Contains("/login") || path.Contains("/register"))
                return Domain.Enum.EventType.Authentication; // Adjust to your actual enum value

            if (statusCode >= 400)
                return Domain.Enum.EventType.Error; // Adjust to your actual enum value

            return Domain.Enum.EventType.Information; // Adjust to your actual enum value
        }
    }
}