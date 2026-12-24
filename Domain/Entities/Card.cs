namespace PraticaBackEnd.Domain.Entities;

public class Card
{
    public int Id { get; private set; }
    public int CardNumber { get; private set; }
    public string CardType { get; private set; }
    public DateOnly ExpirationDate { get; }
    public string Status { get; private set; }
    public Account CardAccount { get; private set; }
    public decimal CreditLimit { get; private set; }
    public decimal AvailableLimit { get; private set; }
    public Purchase HistoryPurchase { get; private set; }

    public Card(int id, int cardNumber, string cardType, Account cardAccount)
    {
        Id = id;
        CardNumber = cardNumber;
        CardType = cardType;
        CardAccount = cardAccount;
    }
}
