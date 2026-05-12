using Serilog;
using ComicCollection.Storage;
using ComicCollection.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.File("logs/app.log", rollingInterval: RollingInterval.Day)
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddSingleton<IComicStorage, InMemoryComicStorage>();

var app = builder.Build();

// Конвейер обработки запросов
app.UseMiddleware<RequestResponseLoggingMiddleware>(); // логирование запросов/ответов
app.UseMiddleware<PerformanceMiddleware>();            // измерение времени
app.UseMiddleware<ExceptionHandlingMiddleware>();      // перехват исключений

app.MapControllers();

app.Run();