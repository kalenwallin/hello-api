var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://0.0.0.0:5050");
var app = builder.Build();

app.MapGet("/", () => "Hello, ~~World~~ Lance!");
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.Run();
