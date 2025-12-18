var builder = WebApplication.CreateBuilder(args);

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Information);

// Configure Kestrel to listen on port 8080
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.ListenAnyIP(8080);
});

var app = builder.Build();

// Get logger for request logging
var logger = app.Logger;

// Add exception handling middleware for graceful error handling
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "text/plain";
        await context.Response.WriteAsync("An error occurred.");
    });
});

// Map the root endpoint with Docker whale ASCII art using async handler
app.MapGet("/", async (HttpContext context, ILogger<Program> requestLogger) =>
{
    // Log query string (equivalent to fmt.Println(r.URL.RawQuery))
    var queryString = context.Request.QueryString.Value ?? string.Empty;
    requestLogger.LogInformation("Request received with query string: {QueryString}", queryString);
    
    // Set content type to plain text
    context.Response.ContentType = "text/plain; charset=utf-8";
    
    // Write ASCII art response using WriteAsync
    await context.Response.WriteAsync(@"
          ##         .
    ## ## ##        ==
 ## ## ## ## ##    ===
/""""""""""""""""""""""\___/ ===
{                       /  ===-
\______ O           __/
 \    \         __/
  \____\_______/

	
Hello from Docker!

");
});

// Run with proper lifetime management and graceful shutdown
try
{
    logger.LogInformation("Starting ArithmeticService on port 8080");
    app.Run();
}
catch (Exception ex)
{
    logger.LogCritical(ex, "Application terminated unexpectedly");
    throw;
}
