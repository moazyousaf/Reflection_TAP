namespace Contracts;

public interface ICommand
{
    void Execute(string[] args);

}

public interface ITextInput
{
    string ReadLine();
}

public interface ITextOutput
{
    void WriteLine(string message);
}

public interface IClock
{
    DateTime Now();
}
