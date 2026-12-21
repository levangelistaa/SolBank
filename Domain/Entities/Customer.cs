namespace PraticaBackEnd.Domain.Entities;

public class Customer : Person
{
    public Customer(string name, int idade, int id)
    {
        this.name = name;
        this.idade = idade;
        this.id = id;
    }
}
