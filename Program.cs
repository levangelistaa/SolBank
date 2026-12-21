namespace PraticaBackEnd;

using PraticaBackEnd.Presentation;
using System.ComponentModel.Design;
using System.IO;

public class Program
{
    public static void Main()
    {
        BankTerminal terminalBank = new();
        terminalBank.Start();
    }
}