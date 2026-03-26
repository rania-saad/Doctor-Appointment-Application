// Middleware/PermissionAuthorizationMiddleware.cs
namespace DoctorAppointment.API.Middlewares
{
    public class PermissionAuthorizationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<PermissionAuthorizationMiddleware> _logger;

        public PermissionAuthorizationMiddleware(RequestDelegate next, ILogger<PermissionAuthorizationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!context.User.Identity?.IsAuthenticated ?? true)
            {
                await _next(context);
                return;
            }

            var path = context.Request.Path.Value?.ToLower() ?? "";
            var method = context.Request.Method.ToUpper();

            // Check resource ownership for patient-specific endpoints
            //if (path.Contains("/api/appointments/patient/") ||
            //    path.Contains("/api/prescriptions/patient/") ||
            //    path.Contains("/api/labtests/patient/"))
            //{
            //    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            //    var userRoles = context.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

            //    // Extract patient ID from path
            //    var segments = path.Split('/');
            //    var patientIdIndex = Array.IndexOf(segments, "patient") + 1;

            //    if (patientIdIndex < segments.Length)
            //    {
            //        var requestedPatientId = segments[patientIdIndex];

            //        // Patients can only access their own data
            //        if (userRoles.Contains("Patient"))
            //        {
            //            // In a real app, you'd check if userId maps to requestedPatientId
            //            // For now, we'll allow it to pass through
            //            _logger.LogInformation(
            //                "Patient {UserId} accessing own data for patient {PatientId}",
            //                userId,
            //                requestedPatientId);
            //        }
            //        // Medical staff can access any patient data
            //        else if (userRoles.Any(r => new[] { "Admin", "Doctor", "Nurse", "LabTechnician", "Pharmacist" }.Contains(r)))
            //        {
            //            _logger.LogInformation(
            //                "Medical staff {UserId} ({Roles}) accessing patient data {PatientId}",
            //                userId,
            //                string.Join(", ", userRoles),
            //                requestedPatientId);
            //        }
            //        else
            //        {
            //            _logger.LogWarning(
            //                "Unauthorized access attempt by {UserId} to patient data {PatientId}",
            //                userId,
            //                requestedPatientId);

            //            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            //            await context.Response.WriteAsJsonAsync(new { error = "Access denied to this resource" });
            //            return;
            //        }
            //    }
            //}

            await _next(context);
        }
    }
}