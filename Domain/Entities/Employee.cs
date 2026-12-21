namespace PraticaBackEnd.Domain.Entities;

public class Employee : Person
{
    public Employee(string name, int idade)
    {
        this.name = name;
        this.idade = idade;
    }
}
