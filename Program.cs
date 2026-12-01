var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hola Mundo, primera aplicacion con Docker!!!");

app.Run();
