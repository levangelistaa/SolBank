using PraticaBackEnd.Services;

namespace PraticaBackEnd.Presentation;
public class BankTerminal
{

    public void Start()
    {
        BankOperations bank = new BankOperations();
        var inExecution = true;

        while (inExecution)
        {
            var opcao = BankMenu();

            if(opcao == "1")
            {
                bank.CheckBalance();
            }
            else if(opcao == "2")
            {
                bank.Deposit();
            }
            else if(opcao == "3")
            {
                bank.Sake();
            }
            else if(opcao == "4")
            {
                Console.WriteLine();
                Console.WriteLine("Obrigado por utilizar nosso sistema!");
                inExecution = false;
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Opção Inválida! Tente novamente");
            }
        }
    }

    private string BankMenu()
    {
        Console.WriteLine();
        Console.WriteLine("====== BANK ======");
        Console.WriteLine("1 - Verificar Saldo");
        Console.WriteLine("2 - Realizar Depósito");
        Console.WriteLine("3 - Realizar Saque");
        Console.WriteLine("4 - Sair");
        Console.WriteLine();
        Console.Write("Digite a opção desejada: ");
        var opcao = Console.ReadLine();

        return opcao;
    }
}
