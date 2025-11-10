using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace NotificationService.Services;

public class RabbitMQConsumerService : BackgroundService
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly EmailService _emailService;
    private readonly ILogger<RabbitMQConsumerService> _logger;

    public RabbitMQConsumerService(IConfiguration config, EmailService emailService, ILogger<RabbitMQConsumerService> logger)
    {
        _emailService = emailService;
        _logger = logger;

        var factory = new ConnectionFactory()
        {
            HostName = config["RabbitMQ:Host"],
            Port = int.Parse(config["RabbitMQ:Port"]),
            UserName = config["RabbitMQ:Username"],
            Password = config["RabbitMQ:Password"]
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        // Queues
        _channel.QueueDeclare("new_comment", durable: true, exclusive: false, autoDelete: false);
        _channel.QueueDeclare("user_registered", durable: true, exclusive: false, autoDelete: false);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumer = new EventingBasicConsumer(_channel);

        consumer.Received += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            var routingKey = ea.RoutingKey;

            try
            {
                if (routingKey == "new_comment")
                {
                    var data = JsonSerializer.Deserialize<NewCommentEvent>(message)!;
                    await _emailService.SendEmailAsync(
                        data.AuthorEmail,
                        "Նոր մեկնաբանություն!",
                        $"Ձեր «{data.PostTitle}» գրառմանը ավելացվել է մեկնաբանություն:\n\n" +
                        $"\"{data.CommentText}\"\n\n" +
                        $"— {data.CommentAuthor}"
                    );
                }
                else if (routingKey == "user_registered")
                {
                    var data = JsonSerializer.Deserialize<UserRegisteredEvent>(message)!;
                    await _emailService.SendEmailAsync(
                        data.Email,
                        "Բարի գալուստ Blog Platform!",
                        $"Ողջույն, {data.Name}!\n\n" +
                        $"Դուք հաջողությամբ գրանցվել եք մեր բլոգային հարթակում։\n" +
                        $"Հիմա կարող եք ստեղծել Ձեր առաջին գրառումը։"
                    );
                }

                _channel.BasicAck(ea.DeliveryTag, false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message");
                _channel.BasicNack(ea.DeliveryTag, false, true);
            }
        };

        _channel.BasicConsume("new_comment", false, consumer);
        _channel.BasicConsume("user_registered", false, consumer);

        return Task.CompletedTask;
    }

    public override void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        base.Dispose();
    }
}

// DTO-ներ
public record NewCommentEvent(string AuthorEmail, string PostTitle, string CommentText, string CommentAuthor);
public record UserRegisteredEvent(string Email, string Name);