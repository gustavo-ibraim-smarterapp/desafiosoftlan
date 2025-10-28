namespace ProducerService.Infrastructure;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ProducerService.Application.Interfaces;
using ProducerService.Application.Services;
using ProducerService.Domain.Interfaces;
using ProducerService.Domain.ValueObjects;
using ProducerService.Infrastructure.Services;
using RabbitMQ.Client;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient();

        services.AddSingleton<RabbitMQ.Client.IConnection>(sp =>
        {
            ConnectionFactory factory = new ()
            {
                HostName = configuration["RabbitMQ:HostName"] ?? "localhost",
                Port = configuration.GetValue<int>("RabbitMQ:Port", 5672),
                UserName = configuration["RabbitMQ:UserName"] ?? "guest",
                Password = configuration["RabbitMQ:Password"] ?? "guest"
            };

            ILogger<IConnection> logger = sp.GetRequiredService<ILogger<RabbitMQ.Client.IConnection>>();
            logger.LogInformation("Conectando ao RabbitMQ em {HostName}:{Port}", factory.HostName, factory.Port);

            try
            {
                RabbitMQ.Client.IConnection connection = factory.CreateConnection();
                logger.LogInformation("Conectado ao RabbitMQ com sucesso");
                return connection;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao conectar ao RabbitMQ em {HostName}:{Port}", factory.HostName, factory.Port);
                throw;
            }
        });

        services.AddSingleton<RabbitMQ.Client.IModel>(sp =>
        {
            RabbitMQ.Client.IConnection connection = sp.GetRequiredService<RabbitMQ.Client.IConnection>();
            RabbitMQ.Client.IModel channel = connection.CreateModel();
            
            channel.QueueDeclare(queue: "estados_to_process", durable: true, exclusive: false, autoDelete: false);
            channel.QueueDeclare(queue: "estados_processed", durable: true, exclusive: false, autoDelete: false);

            return channel;
        });

        services.AddScoped<IMessageConsumer, RabbitMQMessageConsumer>();
        services.AddScoped<IMessagePublisher, RabbitMQMessagePublisher>();

        return services;
    }

    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IConfirmationService, ConfirmationService>();
        services.AddScoped<IProducerService, ProducerServiceApp>();
        return services;
    }
}