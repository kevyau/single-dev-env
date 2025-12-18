var builder = WebApplication.CreateBuilder(args);

// Configure Kestrel to listen on port 8080
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.ListenAnyIP(8080);
});

var app = builder.Build();

// Map the root endpoint with Docker whale ASCII art
app.MapGet("/", () =>
{
    return @"
          ##         .
    ## ## ##        ==
 ## ## ## ## ##    ===
/""""""""""""""""""""""\___/ ===
{                       /  ===-
\______ O           __/
 \    \         __/
  \____\_______/

	
Hello from Docker!

";
});

app.Run();
