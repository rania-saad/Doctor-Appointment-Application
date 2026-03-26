// Middleware/PerformanceLoggingMiddleware.cs
using System.Diagnostics;

namespace DoctorAppointment.API.Middlewares
{
    public class PerformanceLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<PerformanceLoggingMiddleware> _logger;

        public PerformanceLoggingMiddleware(RequestDelegate next, ILogger<PerformanceLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var sw = Stopwatch.StartNew();

            try
            {
                await _next(context);
            }
            finally
            {
                sw.Stop();

                if (sw.ElapsedMilliseconds > 1000) // Log slow requests
                {
                    _logger.LogWarning(
                        "Slow request: {Method} {Path} took {Duration}ms",
                        context.Request.Method,
                        context.Request.Path,
                        sw.ElapsedMilliseconds);
                }
            }
        }
    }
}