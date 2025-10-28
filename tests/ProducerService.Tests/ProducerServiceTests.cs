using ProducerService.Domain.ValueObjects;
using ProducerService.Application.Services;
using ProducerService.Domain.Interfaces;
using Moq;
using Microsoft.Extensions.Logging;
using FluentAssertions;
using Xunit;

namespace ProducerService.Tests;

public class ConfirmationServiceTests
{
    private readonly Mock<IMessageConsumer> _mockMessageConsumer;
    private readonly Mock<ILogger<ConfirmationService>> _mockLogger;
    private readonly ConfirmationService _confirmationService;

    public ConfirmationServiceTests()
    {
        _mockMessageConsumer = new Mock<IMessageConsumer>();
        _mockLogger = new Mock<ILogger<ConfirmationService>>();
        _confirmationService = new ConfirmationService(_mockMessageConsumer.Object, _mockLogger.Object);
    }

    [Fact]
    public void DeveChamarMessageConsumerQuandoIniciar()
    {
        _mockMessageConsumer
            .Setup(x => x.ConsumeConfirmationAsync(It.IsAny<Action<string>>()))
            .Returns(Task.CompletedTask);

        var task = _confirmationService.StartConsumingAsync();

        task.Should().NotBeNull();
        _mockMessageConsumer.Verify(x => x.ConsumeConfirmationAsync(It.IsAny<Action<string>>()), Times.Once);
    }
}

public class CorrelationIdTests
{
    [Fact]
    public void DeveGerarGuidUnico()
    {
        var correlationId1 = CorrelationId.New();
        var correlationId2 = CorrelationId.New();

        correlationId1.Should().NotBeNullOrEmpty();
        correlationId2.Should().NotBeNullOrEmpty();
        correlationId1.Should().NotBe(correlationId2);
    }
}
