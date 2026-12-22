namespace PraticaBackEnd.Domain.Entities;

public class Customer : Person
{
    private List<string> accounts;
    private bool isActive;
    private DateOnly registrationDate;
    public Customer(string name, int age, string email, string password)
    {
        this.name = name;
        this.age = age;
        this.email = email;
        this.password = password;
    }
}
