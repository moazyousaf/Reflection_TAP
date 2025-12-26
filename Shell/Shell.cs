using Contracts;
using Microsoft.Extensions.DependencyInjection;


public class Shell
{
    private readonly ITextInput _input;
    private readonly ITextOutput _output;
    private readonly IServiceProvider _provider;
    private readonly Type[] _commandTypes;

    public Shell(ITextInput input, ITextOutput output, IServiceProvider provider, Type[] commandTypes)
    {
        _output = output;
        _input = input;
        _provider = provider;
        _commandTypes = commandTypes;
    }

    public void Run()
    {
        _output.WriteLine("Shell Avviata");

        while (true)
        {
            _output.WriteLine("> ");

            string? rawInput = _input.ReadLine();
            if (string.IsNullOrWhiteSpace(rawInput)) continue;

            //Hello Moaz
            string[] tokens = rawInput.Split(" ");
            string commandName = tokens[0] + "Command";

            Type? cmdType = _commandTypes.FirstOrDefault(t => t.Name.Equals(commandName, StringComparison.OrdinalIgnoreCase));
            if (cmdType != null) {
                var cmd = (ICommand)_provider.GetRequiredService(cmdType);
                cmd.Execute(tokens.Skip(1).ToArray());
            } else {
                _output.WriteLine("Comando non trovato.");
            }

        }
    }

}