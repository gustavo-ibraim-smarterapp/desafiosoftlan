using ConsumerService.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Minio;
using Minio.DataModel;
using Polly.Retry;

namespace ConsumerService.Infrastructure.Services;

public class MinIOStorageService : IStorageService
{
    private readonly MinioClient _minioClient;
    private readonly string _bucketName;
    private readonly ILogger _logger;
    private readonly AsyncRetryPolicy _retryPolicy;
    private static bool _bucketExists = false;

    public MinIOStorageService(
        IMinioClient minioClient, IConfiguration configuration, ILogger<MinIOStorageService> logger)
    {
        _minioClient = (MinioClient)minioClient;
        _bucketName = configuration["MinIO:Bucket"] ?? "estados";
        _logger = logger;

        _retryPolicy = RetryPolicyFactory.CreateRetryPolicy(_logger, "MinIO_Save");
    }

    public async Task SaveAsync(string content, string objectKey)
    {
        await _retryPolicy.ExecuteAsync(async () =>
        {
            await EnsureBucketExistsAsync();

            _logger.LogInformation("Tentando salvar arquivo no MinIO: {ObjectKey}", objectKey);

            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(content);
            MemoryStream stream = new MemoryStream(bytes);

            PutObjectArgs putArgs = new PutObjectArgs()
                .WithBucket(_bucketName)
                .WithObject(objectKey)
                .WithContentType("application/json")
                .WithObjectSize(bytes.Length)
                .WithStreamData(stream);

            await _minioClient.PutObjectAsync(putArgs);
            _logger.LogInformation("Arquivo salvo no MinIO com sucesso: {ObjectKey}", objectKey);
        });
    }

    private async Task EnsureBucketExistsAsync()
    {
        if (_bucketExists)
            return;

        try
        {
            try
            {
                MakeBucketArgs makeArgs = new MakeBucketArgs()
                    .WithBucket(_bucketName);

                await _minioClient.MakeBucketAsync(makeArgs);
                _logger.LogInformation("Bucket '{BucketName}' criado no MinIO", _bucketName);
            }
            catch (Exception ex2) when (ex2.Message.Contains("Bucket already owned by") || ex2.Message.Contains("AlreadyOwnedByYou"))
            {
                _logger.LogDebug("Bucket '{BucketName}' já existe no MinIO", _bucketName);
            }

            _bucketExists = true;
        }
        catch (Exception ex)
        {
                _logger.LogError(ex, "Erro ao criar bucket '{BucketName}'. MinIO pode não estar disponível", _bucketName);
                _bucketExists = false;
        }
    }

    public async Task<bool> ObjectExistsAsync(string objectKey)
    {
        try
        {
            StatObjectArgs statArgs = new StatObjectArgs()
                .WithBucket(_bucketName)
                .WithObject(objectKey);

            ObjectStat response = await _minioClient.StatObjectAsync(statArgs);
            return true;
        }
        catch (Minio.Exceptions.ObjectNotFoundException)
        {
            return false;
        }
        catch (Minio.Exceptions.BucketNotFoundException)
        {
            return false;
        }
        catch (Exception)
        {
            return false;
        }
    }
}

