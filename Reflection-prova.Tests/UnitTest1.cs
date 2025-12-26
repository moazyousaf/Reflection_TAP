using Contracts;
using Commands;
using Moq;
using Xunit;
using Castle.Core.Logging;
namespace Reflection_prova.Tests;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;

public class TimeCommandTests
{
    [Fact]
    public void Execute_DeveRestituireIlTempoCorrente()
    {
        var mockOutput = new Mock<ITextOutput>();
        var stubClock = new Mock<IClock>();
        var mockLogger = new Mock<ILogger<TimeCommand>>();

        var orarioFisso = new DateTime(2025, 12, 25, 13, 08, 09);

        stubClock.Setup(c=>c.Now()).Returns(orarioFisso); 

        var cmd = new TimeCommand(mockOutput.Object, stubClock.Object, mockLogger.Object);

        cmd.Execute(new string[0]);

        mockOutput.Verify(x=>x.WriteLine(It.Is<string>(s=>s.Contains("13:08:09"))), Times.Once);

    }
}

public class HelloCommandTests
{
    [Fact]
    public void Execute_DeveSalutareUtente()
    {
        var mockOutput = new Mock<ITextOutput>();
        var mockLogger = new Mock<ILogger<HelloCommand>>();

        var cmd = new HelloCommand(mockOutput.Object, mockLogger.Object);

        cmd.Execute(new[] { "Moaz" });

        mockOutput.Verify(x=>x.WriteLine("Ciao, Moaz!"), Times.Once);

    }
}

public class LogCommandTests
{
    [Fact]
    public void Execute_DeveRestituireIlTempoCorrente()
    {
        var mockOutput = new Mock<ITextOutput>();
        var mockLogger = new Mock<ILogger<LogCommand>>();


        var cmd = new LogCommand(mockOutput.Object, mockLogger.Object);

        cmd.Execute(new string[0]);

        mockOutput.Verify(x=>x.WriteLine(It.Is<string>(s=>s.Contains("Informazione generica di OUTPUT"))), Times.Once);

    }
}
