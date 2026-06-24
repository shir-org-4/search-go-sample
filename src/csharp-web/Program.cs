var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Sample Web App");
app.MapGet("/greet/{name}", (string name) => $"Hello {name}");

app.Run();
