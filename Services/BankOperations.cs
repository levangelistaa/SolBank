namespace PraticaBackEnd.Services;
public class BankOperations
{


    private decimal balance = 1000;

    public void CheckBalance()
    {
        Console.WriteLine();
        Console.WriteLine($"Seu saldo é de R$ {balance}");
    }

    public void Deposit()
    {
        Console.WriteLine();
        Console.WriteLine("Qual valor a depositar?");
        decimal deposit = decimal.Parse(Console.ReadLine());
        balance += deposit;
    }

    public void Sake()
    {
        Console.WriteLine();
        Console.WriteLine("Qual valor a ser sacado?");
        decimal sake = decimal.Parse(Console.ReadLine());
        if(sake > balance)
        {
            Console.WriteLine("Valor Indisponível!");
        }
        else
        {
            balance -= sake;
        }
    }
}

