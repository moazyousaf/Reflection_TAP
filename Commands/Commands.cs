using Contracts;
namespace Commands;
using Microsoft.Extensions.Logging;

public class TimeCommand : ICommand
{
    private readonly ITextOutput _output;
    private readonly IClock _clock;
    private readonly ILogger<TimeCommand> _logger;

    public TimeCommand(ITextOutput output, IClock clock, ILogger<TimeCommand> logger)
    {
        _output = output;
        _clock = clock;
        _logger = logger;
    }
    public void Execute(string[] args)
    {
        _logger.LogWarning("Attento che cadi!");
        DateTime now = _clock.Now();
        _output.WriteLine($"L'ora attuale è: {now:HH:mm:ss}");
        
    }
}

public class HelloCommand : ICommand
{
    private readonly ITextInput _input;
    private readonly ITextOutput _output;
    private readonly ILogger<HelloCommand> _logger;

    public HelloCommand(ITextOutput output, ILogger<HelloCommand> logger)
    {
        _output = output;
        _logger = logger;
    }

    public void Execute(string[] args)
    {
        string name;

        _logger.LogCritical("Attenzione: DB mancante!");

        if (args.Length > 0)
        {
            name = args[0];
        }
        else
        {
            name = "tutti";
        }
        _output.WriteLine($"Ciao, {name}!");

    }
}

public class LogCommand : ICommand
{
    private readonly ITextOutput _output;
    private readonly ILogger<LogCommand> _logger;

    public LogCommand(ITextOutput output, ILogger<LogCommand> logger)
    {
        _output = output;
        _logger = logger;
    }

    public void Execute(string[] args)
    {
        _logger.LogInformation("Informazione generica di LOG");
        _output.WriteLine("Informazione generica di OUTPUT");
    }
}
