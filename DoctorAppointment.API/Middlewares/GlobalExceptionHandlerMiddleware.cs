



using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;

namespace DoctorAppointment.API.Middlewares
{
    public class GlobalExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;
        private readonly IHostEnvironment _environment;

        public GlobalExceptionHandlerMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionHandlerMiddleware> logger,
            IHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // Log the exception with full details
            _logger.LogError(exception,
                "An unhandled exception occurred. Path: {Path}, Method: {Method}, User: {User}",
                context.Request.Path,
                context.Request.Method,
                context.User?.Identity?.Name ?? "Anonymous");

            var response = context.Response;
            response.ContentType = "application/json";

            var problemDetails = exception switch
            {
                // Application-specific exceptions
                UnauthorizedAccessException => CreateProblemDetails(
                    context,
                    HttpStatusCode.Forbidden,
                    "Access Denied",
                    "You do not have permission to access this resource.",
                    exception),

                KeyNotFoundException => CreateProblemDetails(
                    context,
                    HttpStatusCode.NotFound,
                    "Resource Not Found",
                    "The requested resource could not be found.",
                    exception),

                ArgumentNullException or ArgumentException => CreateProblemDetails(
                    context,
                    HttpStatusCode.BadRequest,
                    "Invalid Request",
                    "The request contains invalid data.",
                    exception),

                InvalidOperationException => CreateProblemDetails(
                    context,
                    HttpStatusCode.BadRequest,
                    "Invalid Operation",
                    exception.Message,
                    exception),

                TimeoutException => CreateProblemDetails(
                    context,
                    HttpStatusCode.RequestTimeout,
                    "Request Timeout",
                    "The request took too long to process.",
                    exception),

                DbUpdateConcurrencyException dbEx => HandleDatabaseException(context, dbEx),

                // Validation exceptions (if using FluentValidation)
                ValidationException validationEx => CreateValidationProblemDetails(
                    context,
                    validationEx),

                // Default handler for unknown exceptions
                _ => CreateProblemDetails(
                    context,
                    HttpStatusCode.InternalServerError,
                    "Internal Server Error",
                    "An unexpected error occurred. Please try again later.",
                    exception)
            };

            response.StatusCode = problemDetails.Status ?? (int)HttpStatusCode.InternalServerError;

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = _environment.IsDevelopment()
            };

            await response.WriteAsync(JsonSerializer.Serialize(problemDetails, options));
        }

        private ProblemDetails CreateProblemDetails(
            HttpContext context,
            HttpStatusCode statusCode,
            string title,
            string detail,
            Exception exception)
        {
            var problemDetails = new ProblemDetails
            {
                Status = (int)statusCode,
                Title = title,
                Detail = detail,
                Instance = context.Request.Path,
                Type = $"https://httpstatuses.io/{(int)statusCode}"
            };

            // Add additional debug information in development
            if (_environment.IsDevelopment())
            {
                problemDetails.Extensions["traceId"] = context.TraceIdentifier;
                problemDetails.Extensions["exception"] = exception.GetType().Name;
                problemDetails.Extensions["stackTrace"] = exception.StackTrace;

                if (exception.InnerException != null)
                {
                    problemDetails.Extensions["innerException"] = new
                    {
                        message = exception.InnerException.Message,
                        type = exception.InnerException.GetType().Name
                    };
                }
            }
            else
            {
                // Only trace ID in production for support tracking
                problemDetails.Extensions["traceId"] = context.TraceIdentifier;
            }

            return problemDetails;
        }

        private ProblemDetails HandleDatabaseException(HttpContext context, DbUpdateException dbEx)
        {
            var statusCode = HttpStatusCode.InternalServerError;
            var detail = "A database error occurred.";

            // Check for specific database errors
            if (dbEx.InnerException != null)
            {
                var innerMessage = dbEx.InnerException.Message.ToLower();

                if (innerMessage.Contains("unique") || innerMessage.Contains("duplicate"))
                {
                    statusCode = HttpStatusCode.Conflict;
                    detail = "A record with the same information already exists.";
                }
                else if (innerMessage.Contains("foreign key") || innerMessage.Contains("reference"))
                {
                    statusCode = HttpStatusCode.Conflict;
                    detail = "Cannot perform this operation due to existing related records.";
                }
                else if (innerMessage.Contains("delete") && innerMessage.Contains("reference"))
                {
                    statusCode = HttpStatusCode.Conflict;
                    detail = "Cannot delete this record because it is referenced by other records.";
                }
            }

            return CreateProblemDetails(context, statusCode, "Database Error", detail, dbEx);
        }

        private ProblemDetails CreateValidationProblemDetails(
            HttpContext context,
            ValidationException validationException)
        {
            var validationProblemDetails = new ValidationProblemDetails
            {
                Status = (int)HttpStatusCode.BadRequest,
                Title = "Validation Error",
                Detail = "One or more validation errors occurred.",
                Instance = context.Request.Path,
                Type = "https://httpstatuses.io/400"
            };

            // Add validation errors
            foreach (var error in validationException.Errors)
            {
                if (validationProblemDetails.Errors.ContainsKey(error.PropertyName))
                {
                    var existingErrors = validationProblemDetails.Errors[error.PropertyName].ToList();
                    existingErrors.Add(error.ErrorMessage);
                    validationProblemDetails.Errors[error.PropertyName] = existingErrors.ToArray();
                }
                else
                {
                    validationProblemDetails.Errors[error.PropertyName] = new[] { error.ErrorMessage };
                }
            }

            if (_environment.IsDevelopment())
            {
                validationProblemDetails.Extensions["traceId"] = context.TraceIdentifier;
            }

            return validationProblemDetails;
        }
    }

    // Custom exception class for validation (if not using FluentValidation)
    public class ValidationException : Exception
    {
        public IEnumerable<ValidationError> Errors { get; }

        public ValidationException(IEnumerable<ValidationError> errors)
            : base("One or more validation errors occurred.")
        {
            Errors = errors;
        }
    }

    public class ValidationError
    {
        public string PropertyName { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
    }
}
