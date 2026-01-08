using System.Text.Json;

namespace UserManagementAPI.Middleware
{
    /// <summary>
    /// Middleware to validate authentication tokens
    /// </summary>
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AuthenticationMiddleware> _logger;

        // Simple token for demonstration - in production, use proper JWT tokens
        private const string ValidToken = "Bearer demo-token-12345";

        public AuthenticationMiddleware(RequestDelegate next, ILogger<AuthenticationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Skip authentication for Swagger endpoints
            if (context.Request.Path.StartsWithSegments("/swagger") ||
                context.Request.Path.StartsWithSegments("/api-docs"))
            {
                await _next(context);
                return;
            }

            // Check if Authorization header exists
            if (!context.Request.Headers.ContainsKey("Authorization"))
            {
                _logger.LogWarning("Request to {Path} missing Authorization header", context.Request.Path);
                await ReturnUnauthorizedResponse(context, "Authorization header is missing.");
                return;
            }

            var authHeader = context.Request.Headers["Authorization"].ToString();

            // Validate token
            if (string.IsNullOrEmpty(authHeader) || !authHeader.Equals(ValidToken, StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("Invalid token attempted for {Path}", context.Request.Path);
                await ReturnUnauthorizedResponse(context, "Invalid or expired token.");
                return;
            }

            _logger.LogInformation("Request to {Path} authenticated successfully", context.Request.Path);

            // Token is valid, proceed to next middleware
            await _next(context);
        }

        private static Task ReturnUnauthorizedResponse(HttpContext context, string message)
        {
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";

            var response = new
            {
                error = "Unauthorized",
                message = message,
                timestamp = DateTime.UtcNow
            };

            var jsonResponse = JsonSerializer.Serialize(response);
            return context.Response.WriteAsync(jsonResponse);
        }
    }
}