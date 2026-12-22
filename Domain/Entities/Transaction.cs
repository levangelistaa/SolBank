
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
}
