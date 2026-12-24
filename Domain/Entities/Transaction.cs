
namespace PraticaBackEnd.Domain.Entities;

public class Transaction
{
    public int Id { get; private set; }
    public string Type { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime DateTransaction { get; }
    public string OriginAccount { get; private set; }
    public string DestinationAccount { get; private set; }
    public string Status { get; private set; }

    public Transaction(int id, string type, decimal amount, string originAccount, string destinationAccount)
    {
        Id = id;
        Type = type;
        Amount = amount;
        OriginAccount = originAccount;
        DestinationAccount = destinationAccount;
        DateTransaction = DateTime.Now;
    }
}
