var builder = WebApplication.CreateBuilder(args);

// Configure Kestrel to listen on port 8080
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.ListenAnyIP(8080);
});

var app = builder.Build();

// Get logger for request logging
var logger = app.Logger;

// Map the root endpoint with Docker whale ASCII art using async handler
app.MapGet("/", async (HttpContext context) =>
{
    // Log query string (equivalent to fmt.Println(r.URL.RawQuery))
    var queryString = context.Request.QueryString.Value ?? string.Empty;
    logger.LogInformation("{QueryString}", queryString);
    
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

app.Run();
