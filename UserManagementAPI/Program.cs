using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Swagger configuration
builder.Services.AddSwaggerGen();

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// 1. Error handling middleware
app.UseMiddleware<ErrorHandlingMiddleware>();

// 2. Enable Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "User Management API v1");
        c.RoutePrefix = string.Empty;
    });
}

// 3. Authentication middleware
app.UseMiddleware<AuthenticationMiddleware>();

// 4. Logging middleware
app.UseMiddleware<RequestLoggingMiddleware>();

// 5. Standard ASP.NET Core middleware
app.UseHttpsRedirection();
app.UseAuthorization();

// 6. Map controllers
app.MapControllers();

app.Run();