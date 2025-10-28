using FluentAssertions;
using Xunit;

namespace Domain.Tests;

public class EstadoTests
{
    [Fact]
    public void EstadoDeveTerPropriedadesObrigatorias()
    {
        var estado = new Web.API.Domain.Entities.Estado
        {
            Id = 1,
            Nome = "Acre",
            Sigla = "AC"
        };
        estado.Id.Should().Be(1);
        estado.Nome.Should().Be("Acre");
        estado.Sigla.Should().Be("AC");
    }

    [Fact]
    public void EstadosMessageDeveTerTodosEstados()
    {
        var message = new ConsumerService.Domain.Entities.EstadosMessage
        {
            CorrelationId = Guid.NewGuid().ToString(),
            Timestamp = DateTime.UtcNow.ToString("o"),
            Source = "ProducerService",
            Estados = new List<ConsumerService.Domain.Entities.Estado>
            {
                new ConsumerService.Domain.Entities.Estado { Id = 1, Nome = "Acre", Sigla = "AC" },
                new ConsumerService.Domain.Entities.Estado { Id = 2, Nome = "Alagoas", Sigla = "AL" }
            }
        };

        message.CorrelationId.Should().NotBeNullOrEmpty();
        message.Timestamp.Should().NotBeNullOrEmpty();
        message.Source.Should().Be("ProducerService");
        message.Estados.Should().HaveCount(2);
        message.Estados[0].Nome.Should().Be("Acre");
        message.Estados[1].Nome.Should().Be("Alagoas");
    }
}
