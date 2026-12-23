namespace PraticaBackEnd.Domain.Entities;

public class Purchase
{
    public int Id { get; private set; }
    public Store StorePurchase { get; private set; }
    public Card CardPurchase { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime DatePurchase { get; }
    public int Parcelas { get; private set; }
    public string Status { get; private set; }

    public Purchase(int id, Store storePurchase, Card cardPurchase, decimal amount, DateTime datePurchase, int parcelas)
    {
        Status = "Em análise";
    }
}
