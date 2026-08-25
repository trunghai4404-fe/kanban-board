using KanbanBoard.Api.Infrastructure;
using KanbanBoard.SharedKernel.Abstractions;
using KanbanBoard.SharedKernel.Behaviors;
using MediatR;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Cấu hình Serilog đọc từ appsettings.json
builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext());

// Cấu hình OpenAPI
builder.Services.AddOpenApi();

// Cấu hình Global Exception Handler (.NET 8+)
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Đăng ký Pipeline Behaviors cho MediatR (Logging & Validation)
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

var app = builder.Build();

// Kích hoạt Exception Handler Middleware
app.UseExceptionHandler();

// Kích hoạt HTTP Request Logging của Serilog
app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/health", () => Results.Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow }))
   .WithName("HealthCheck");

app.Run();
