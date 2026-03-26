// Middleware/RateLimitingMiddleware.cs
using System.Collections.Concurrent;
using System.Security.Claims;

namespace DoctorAppointment.API.Middlewares
{
    public class RateLimitingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RateLimitingMiddleware> _logger;
        private static readonly ConcurrentDictionary<string, UserRateLimiter> _userLimiters = new();
        private static readonly ConcurrentDictionary<string, IpRateLimiter> _ipLimiters = new();

        public RateLimitingMiddleware(RequestDelegate next, ILogger<RateLimitingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var endpoint = $"{context.Request.Method}:{context.Request.Path}";
            var userId = context.User.Identity?.IsAuthenticated == true
                ? context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                : null;
            var ipAddress = GetIpAddress(context);

            // Check both user-based and IP-based rate limits
            if (!string.IsNullOrEmpty(userId))
            {
                var userLimiter = _userLimiters.GetOrAdd(userId, _ => new UserRateLimiter());
                var (allowed, retryAfter) = userLimiter.TryAddRequest(endpoint);

                if (!allowed)
                {
                    _logger.LogWarning("User rate limit exceeded - UserId: {UserId}, Endpoint: {Endpoint}", userId, endpoint);
                    await ReturnRateLimitResponse(context, retryAfter);
                    return;
                }
            }

            // IP-based rate limiting (always check for DDoS protection)
            var ipLimiter = _ipLimiters.GetOrAdd(ipAddress, _ => new IpRateLimiter());
            var (ipAllowed, ipRetryAfter) = ipLimiter.TryAddRequest(endpoint);

            if (!ipAllowed)
            {
                _logger.LogWarning("IP rate limit exceeded - IP: {IP}, Endpoint: {Endpoint}", ipAddress, endpoint);
                await ReturnRateLimitResponse(context, ipRetryAfter);
                return;
            }

            await _next(context);
        }

        private async Task ReturnRateLimitResponse(HttpContext context, int retryAfter)
        {
            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            context.Response.Headers.Add("Retry-After", retryAfter.ToString());

            await context.Response.WriteAsJsonAsync(new
            {
                error = "Rate limit exceeded",
                message = "Too many requests. Please try again later.",
                retryAfter = retryAfter
            });
        }

        private string GetIpAddress(HttpContext context)
        {
            if (context.Request.Headers.ContainsKey("X-Forwarded-For"))
            {
                return context.Request.Headers["X-Forwarded-For"].ToString().Split(',')[0].Trim();
            }
            return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        }

        private class UserRateLimiter
        {
            private readonly ConcurrentDictionary<string, ConcurrentQueue<DateTime>> _endpointRequests = new();

            public (bool allowed, int retryAfter) TryAddRequest(string endpoint)
            {
                var (limit, windowSeconds) = GetLimitForEndpoint(endpoint);
                var queue = _endpointRequests.GetOrAdd(endpoint, _ => new ConcurrentQueue<DateTime>());

                lock (queue)
                {
                    var now = DateTime.UtcNow;
                    var windowStart = now.AddSeconds(-windowSeconds);

                    while (queue.TryPeek(out var oldestRequest) && oldestRequest < windowStart)
                    {
                        queue.TryDequeue(out _);
                    }

                    if (queue.Count >= limit)
                    {
                        return (false, windowSeconds);
                    }

                    queue.Enqueue(now);
                    return (true, 0);
                }
            }

            private (int limit, int window) GetLimitForEndpoint(string endpoint)
            {
                if (endpoint.Contains("/login", StringComparison.OrdinalIgnoreCase))
                    return (5, 300); // 5 per 5 minutes

                if (endpoint.Contains("/register", StringComparison.OrdinalIgnoreCase))
                    return (3, 600); // 3 per 10 minutes

                if (endpoint.Contains("/refresh-token", StringComparison.OrdinalIgnoreCase))
                    return (10, 300); // 10 per 5 minutes

                if (endpoint.StartsWith("POST:") || endpoint.StartsWith("PUT:") || endpoint.StartsWith("DELETE:"))
                    return (50, 60); // 50 per minute

                return (200, 60); // 200 per minute for GET
            }
        }

        private class IpRateLimiter
        {
            private readonly ConcurrentQueue<DateTime> _requests = new();

            public (bool allowed, int retryAfter) TryAddRequest(string endpoint)
            {
                var (limit, windowSeconds) = GetIpLimit(endpoint);

                lock (_requests)
                {
                    var now = DateTime.UtcNow;
                    var windowStart = now.AddSeconds(-windowSeconds);

                    while (_requests.TryPeek(out var oldestRequest) && oldestRequest < windowStart)
                    {
                        _requests.TryDequeue(out _);
                    }

                    if (_requests.Count >= limit)
                    {
                        return (false, windowSeconds);
                    }

                    _requests.Enqueue(now);
                    return (true, 0);
                }
            }

            private (int limit, int window) GetIpLimit(string endpoint)
            {
                // More aggressive IP limits to prevent DDoS
                if (endpoint.Contains("/login", StringComparison.OrdinalIgnoreCase))
                    return (10, 300);

                if (endpoint.Contains("/register", StringComparison.OrdinalIgnoreCase))
                    return (5, 600);

                return (500, 60); // 500 requests per minute per IP
            }
        }
    }
}