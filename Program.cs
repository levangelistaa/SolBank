namespace PraticaBackEnd;

using PraticaBackEnd.Presentation;

public class Program
{
    public static void Main()
    {
        BankTerminal terminalBank = new();
        terminalBank.Start();
    }
}