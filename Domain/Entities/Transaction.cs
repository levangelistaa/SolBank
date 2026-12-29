using PraticaBackEnd.Domain.Enums;

namespace PraticaBackEnd.Domain.Entities;

public class Transaction
{
    public int Id { get; private set; }
    public TransactionType Type { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime DateTransaction { get; }
    public Account? OriginAccount { get; private set; }
    public Account? DestinationAccount { get; private set; }
    public string Status { get; private set; }

    public Transaction(int id, TransactionType type, decimal amount, Account? originAccount, Account? destinationAccount)
    {
        Id = id;
        Type = type;
        Amount = amount;
        OriginAccount = originAccount;
        DestinationAccount = destinationAccount;
        DateTransaction = DateTime.Now;
    }
}
