namespace UserManagementAPI.Middleware
{
    /// <summary>
    /// Middleware to log all incoming HTTP requests and outgoing responses
    /// </summary>
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Log incoming request
            var requestTime = DateTime.UtcNow;
            _logger.LogInformation(
                "Incoming Request: {Method} {Path} at {Time}",
                context.Request.Method,
                context.Request.Path,
                requestTime
            );

            // Call the next middleware in the pipeline
            await _next(context);

            // Log outgoing response
            var responseTime = DateTime.UtcNow;
            var duration = (responseTime - requestTime).TotalMilliseconds;

            _logger.LogInformation(
                "Outgoing Response: {Method} {Path} - Status: {StatusCode} - Duration: {Duration}ms",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                duration
            );
        }
    }
}