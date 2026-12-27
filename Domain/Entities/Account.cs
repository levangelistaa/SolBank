namespace PraticaBackEnd.Domain.Entities;
public class Account
{
    public int Id { get; private set; }
    public string AccountNumber { get; private set; }
    public decimal Balance { get; private set; }
    public Customer CustomerAccount { get; private set; }
    public List<Transaction> TransactionHistory { get; private set; } = new();

    public Account(int id, string accountNumber, Customer customerAccount)
    {
        Id = id;
        AccountNumber = accountNumber;
        Balance = 0.0m;
        CustomerAccount = customerAccount;
    }
}
