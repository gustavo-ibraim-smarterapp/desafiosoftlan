namespace ConsumerService.Infrastructure;

using ConsumerService.Application.Interfaces;
using ConsumerService.Application.Services;
using ConsumerService.Domain.Interfaces;
using ConsumerService.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Minio;
using RabbitMQ.Client;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IMinioClient>(sp =>
        {
            string endpoint = configuration["MinIO:Endpoint"] ?? "localhost:9000";
            string accessKey = configuration["MinIO:AccessKey"] ?? "minio";
            string secretKey = configuration["MinIO:SecretKey"] ?? "minio123";
            ILogger<IMinioClient> logger = sp.GetRequiredService<ILogger<IMinioClient>>();
            
            endpoint = endpoint.Replace("http://", "").Replace("https://", "");
            
            MinioClient client = new MinioClient()
                .WithEndpoint(endpoint)
                .WithCredentials(accessKey, secretKey)
                .Build();

            logger.LogInformation("MinIO client inicializado. Endpoint: {Endpoint}", endpoint);

            return client;
        });

        services.AddSingleton<RabbitMQ.Client.IConnection>(sp =>
        {
            ConnectionFactory factory = new RabbitMQ.Client.ConnectionFactory
            {
                HostName = configuration["RabbitMQ:HostName"] ?? "localhost",
                Port = Convert.ToInt32(configuration["RabbitMQ:Port"] ?? "5672"),
                UserName = configuration["RabbitMQ:UserName"] ?? "guest",
                Password = configuration["RabbitMQ:Password"] ?? "guest"
            };
            return factory.CreateConnection();
        });

        services.AddSingleton<RabbitMQ.Client.IModel>(sp =>
        {
            IConnection connection = sp.GetRequiredService<RabbitMQ.Client.IConnection>();
            IModel channel = connection.CreateModel();
            channel.QueueDeclare(queue: "estados_to_process", durable: true, exclusive: false, autoDelete: false);
            channel.QueueDeclare(queue: "estados_processed", durable: true, exclusive: false, autoDelete: false);
            return channel;
        });

        services.AddScoped<IStorageService, MinIOStorageService>();
        services.AddScoped<IConfirmationPublisher, RabbitMQConfirmationPublisher>();

        return services;
    }

    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IEstadosProcessor, EstadosProcessor>();
        return services;
    }
}

