using NotificationService.Services;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddSingleton<EmailService>();
builder.Services.AddHostedService<RabbitMQConsumerService>();

// Health Check
builder.Services.AddHealthChecks();

var app = builder.Build();

// Health Endpoint
app.MapHealthChecks("/health");

app.MapGet("/", () => "Notification Service is running!");

app.Run();