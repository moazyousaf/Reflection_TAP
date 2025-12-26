using System;
using System.Reflection;
using System.Linq;
using Contracts;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;

public class ConsoleOutput : ITextOutput
{
    public void WriteLine(string message) => Console.WriteLine(message);
}

public class ConsoleInput : ITextInput
{ 
    public string ReadLine() => Console.ReadLine();
}

public class SystemClock : IClock
{
    public DateTime Now() => DateTime.Now;
}

class Program
{
    static void Main(string[] args)
    {
        var services = new ServiceCollection();

        services.AddSingleton<ITextInput, ConsoleInput>();
        services.AddSingleton<ITextOutput, ConsoleOutput>();
        services.AddSingleton<IClock, SystemClock>();

        services.AddLogging(builder =>
        {
           builder.AddConsole();
           builder.SetMinimumLevel(LogLevel.Information);
        });

        services.AddTransient<Shell>();

        string path = @"C:\Users\moazy\CS\Anno 3\TAP\2025\LAB\Reflection-prova\Commands\bin\Debug\net10.0\Commands.dll";
        Assembly asm = Assembly.LoadFrom(path);

        var commandTypes = asm.GetTypes()
                            .Where(t=>typeof(ICommand).IsAssignableFrom(t) && !t.IsInterface)
                            .ToArray();
        
        foreach(var type in commandTypes)
        {
            services.AddTransient(type);
        }

        services.AddTransient<Shell>(provider =>
            new Shell(
                provider.GetRequiredService<ITextInput>(),
                provider.GetRequiredService<ITextOutput>(),
                provider,
                commandTypes
            )
        );

        using var provider = services.BuildServiceProvider();

        var shell = provider.GetRequiredService<Shell>();

        shell.Run();
    }
}