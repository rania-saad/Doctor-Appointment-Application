// Middleware/RoleAuthorizationMiddleware.cs
using System.Security.Claims;

namespace DoctorAppointment.API.Middlewares
{
    public class RoleAuthorizationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RoleAuthorizationMiddleware> _logger;

        public RoleAuthorizationMiddleware(RequestDelegate next, ILogger<RoleAuthorizationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Skip for unauthenticated requests (handled by authentication middleware)
            if (!context.User.Identity?.IsAuthenticated ?? true)
            {
                await _next(context);
                return;
            }

            // Skip for public endpoints
            if (IsPublicEndpoint(context))
            {
                await _next(context);
                return;
            }

            try
            {
                var requiredRoles = GetRequiredRoles(context);

                if (requiredRoles.Any())
                {
                    var userRoles = context.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
                    var hasRequiredRole = requiredRoles.Any(role => userRoles.Contains(role, StringComparer.OrdinalIgnoreCase));

                    if (!hasRequiredRole)
                    {
                        var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                        _logger.LogWarning(
                            "Authorization failed for user {UserId}. Required roles: {RequiredRoles}, User roles: {UserRoles}, Path: {Path}",
                            userId,
                            string.Join(", ", requiredRoles),
                            string.Join(", ", userRoles),
                            context.Request.Path);

                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        await context.Response.WriteAsJsonAsync(new
                        {
                            error = "Insufficient permissions",
                            requiredRoles = requiredRoles,
                            userRoles = userRoles
                        });
                        return;
                    }

                    _logger.LogInformation(
                        "User authorized for {Path} with roles: {UserRoles}",
                        context.Request.Path,
                        string.Join(", ", userRoles));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Authorization error for {Path}", context.Request.Path);
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(new { error = "Authorization check failed" });
                return;
            }

            await _next(context);
        }

        private List<string> GetRequiredRoles(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower() ?? "";
            var method = context.Request.Method.ToUpper();

            // Define role requirements for different endpoints
            var roleRequirements = new Dictionary<string, string[]>
            {
                // Admin only endpoints
                ["/api/doctors/create"] = new[] { "Admin" },



                // Medical staff endpoints
                ["/api/patients"] = new[] { "Admin", "Doctor", "Helper", "Patient" },
                ["/api/bookings"] = new[] { "Admin", "Doctor", "Helper", "Patient" },


                // Restricted write operations
                ["/api/bloodbanks"] = new[] { "Admin", "LabTechnician" },
                ["/api/ambulances"] = new[] { "Admin", "AmbulanceDriver", "Paramedic" },
            };

            // Check for exact path match
            if (roleRequirements.TryGetValue(path, out var roles))
            {
                return roles.ToList();
            }

            // Check for pattern match (e.g., /api/patients/123)
            foreach (var requirement in roleRequirements)
            {
                if (path.StartsWith(requirement.Key))
                {
                    // Apply stricter rules for destructive operations
                    if (method == "DELETE")
                    {
                        return new List<string> { "Admin" };
                    }

                    if (method == "POST" || method == "PUT" || method == "PATCH")
                    {
                        return requirement.Value.ToList();
                    }

                    // GET requests - allow all authenticated users
                    return requirement.Value.ToList();
                }
            }

            // Default: require authentication but no specific role
            return new List<string>();
        }

        private bool IsPublicEndpoint(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower() ?? "";

            var publicPaths = new[]
            {
                "/api/account/login",
                "/api/account/register",
                "/health",
                "/swagger"
            };

            return publicPaths.Any(p => path.StartsWith(p));
        }
    }
}