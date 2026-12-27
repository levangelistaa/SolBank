using PraticaBackEnd.Domain.Enums;

namespace PraticaBackEnd.Domain.Entities;

public class Card
{
    public int Id { get; private set; }
    public string CardNumber { get; private set; }
    public CardType CardType { get; private set; }
    public DateOnly ExpirationDate { get; }
    public string Status { get; private set; }
    public Account CardAccount { get; private set; }
    public decimal CreditLimit { get; private set; }
    public decimal AvailableLimit { get; private set; }
    public List<Purchase> HistoryPurchase { get; private set; } = new();

    public Card(int id, string cardNumber, CardType cardType, Account cardAccount,
            DateOnly expirationDate, decimal creditLimit = 0)
    {
        Id = id;
        CardNumber = cardNumber;
        CardType = cardType;
        CardAccount = cardAccount;
        ExpirationDate = expirationDate;

        if (cardType == CardType.Credit && creditLimit > 0)
        {
            CreditLimit = creditLimit;
        }
        else
        {
            CreditLimit = 0;
        }

        AvailableLimit = CreditLimit;
    }
}
