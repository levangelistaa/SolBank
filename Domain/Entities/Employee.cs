namespace PraticaBackEnd.Domain.Entities;

public class Employee : Person
{
    private string _position { get; set; }
    private decimal _salary { get; set; }
    private DateOnly _hireDate { get; set; }
    public Employee(int id, string name, int age, string email, string password, string position, decimal salary, DateOnly hireDate):base(id, name, age, email, password)
    {
        _position = position;
        _salary = salary;
        _hireDate = hireDate;
    }
}
