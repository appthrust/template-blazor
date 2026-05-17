var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents();

var app = builder.Build();

var status = () => Results.Json(new
{
    service = "blazor",
    databaseConfigured = !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("DATABASE_URL")),
});

app.MapGet("/api/status", status);
app.MapGet("/healthz", status);
app.MapGet("/", () => Results.Content("""
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="utf-8" />
  <meta name="viewport" content="width=device-width, initial-scale=1" />
  <title>Blazor App</title>
</head>
<body style="font-family: system-ui, sans-serif; padding: 2rem;">
  <h1>Blazor App</h1>
  <p>AppThrust template running on ASP.NET Core.</p>
</body>
</html>
""", "text/html"));
app.MapRazorComponents<App.Components.App>();

app.Run();
