var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "¡Hola, mundo! Versión 2.0 desplegada automáticamente con GitHub Actions y Render.");

app.Run();
