namespace PraticaBackEnd.Domain.Entities;

public class Customer : Person
{
    public List<Account> Accounts { get; private set; } = new();
    private bool IsActive { get; set; }
    private DateTime RegistrationDate { get; set; }

    public Customer(int id, string name, int age, string email, string password, DateTime registrationDate) : base(id, name, age, email, password)
    {
        this.RegistrationDate = registrationDate;
        IsActive = false;
    }

}
