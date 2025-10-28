using ConsumerService.Application.Services;
using ConsumerService.Domain.Entities;
using ConsumerService.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace ConsumerService.Tests;

public class EstadosProcessorTests
{
    private readonly Mock<IStorageService> _mockStorageService;
    private readonly Mock<IConfirmationPublisher> _mockConfirmationPublisher;
    private readonly Mock<ILogger<EstadosProcessor>> _mockLogger;
    private readonly EstadosProcessor _estadosProcessor;

    public EstadosProcessorTests()
    {
        _mockStorageService = new Mock<IStorageService>();
        _mockConfirmationPublisher = new Mock<IConfirmationPublisher>();
        _mockLogger = new Mock<ILogger<EstadosProcessor>>();

        _estadosProcessor = new EstadosProcessor(_mockStorageService.Object, _mockConfirmationPublisher.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task DeveIgnorarMensagensDuplicadasQuandoJaProcessadas()
    {
        var correlationId = Guid.NewGuid().ToString();
        EstadosMessage message = new()
        {
            CorrelationId = correlationId,
            Estados = new List<Estado>()
        };

        bool response = await _estadosProcessor.ProcessEstadosAsync(message);
        _mockStorageService.Verify(x => x.SaveAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        _mockConfirmationPublisher.Verify(x => x.PublishConfirmationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task DeveProcessarESalvarMensagensQuandoNaoProcessadas()
    {
        var correlationId = Guid.NewGuid().ToString();
        var message = new EstadosMessage
        {
            CorrelationId = correlationId,
            Estados = new List<Estado>
            {
                new Estado { Id = 1, Nome = "Acre", Sigla = "AC" }
            },
            Timestamp = DateTime.UtcNow.ToString("o"),
            Source = "ProducerService"
        };

        _mockStorageService.Setup(x => x.ObjectExistsAsync(It.IsAny<string>())).ReturnsAsync(false);
        _mockConfirmationPublisher.Setup(x => x.PublishConfirmationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(Task.CompletedTask);
        await _estadosProcessor.ProcessEstadosAsync(message);

        _mockStorageService.Verify(x => x.SaveAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        _mockConfirmationPublisher.Verify(x => x.PublishConfirmationAsync(correlationId, "estados", It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task DevePularSalvarQuandoArquivoJaExisteNoMinIO()
    {
        var correlationId = Guid.NewGuid().ToString();
        var message = new EstadosMessage
        {
            CorrelationId = correlationId,
            Estados = new List<Estado>
            {
                new Estado { Id = 1, Nome = "Acre", Sigla = "AC" }
            },
            Timestamp = DateTime.UtcNow.ToString("o"),
            Source = "ProducerService"
        };

        _mockStorageService
            .Setup(x => x.ObjectExistsAsync(It.IsAny<string>()))
            .ReturnsAsync(true);

        _mockConfirmationPublisher
            .Setup(x => x.PublishConfirmationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
            .Returns(Task.CompletedTask);

        await _estadosProcessor.ProcessEstadosAsync(message);

        _mockStorageService.Verify(x => x.SaveAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        _mockConfirmationPublisher.Verify(x => x.PublishConfirmationAsync(correlationId, "estados", It.IsAny<string>()), Times.Once);
    }
}

