namespace PraticaBackEnd.Domain.Entities;

public class Employee : Person
{
    private string position;
    private decimal salary;
    private DateOnly hireDate;
    public Employee(string name, int age, string email, string password)
    {
        this.name = name;
        this.age = age;
        this.email = email;
        this.password = password;
    }
}
