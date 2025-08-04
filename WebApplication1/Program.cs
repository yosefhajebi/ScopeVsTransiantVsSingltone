using WebApplication1.Interfaces;
using WebApplication1.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.AddConsole();
builder.Services.AddTransient<IGreetingService, GreetingService>();
builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();
//app.MapGet("/", () => "Hello World!");

app.Run();
