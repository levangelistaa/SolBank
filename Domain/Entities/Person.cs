namespace PraticaBackEnd.Domain.Entities;

public class Person
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    private int Age { get; set; }
    public string Email { get; private set; }
    private string Password { get; set; }

    public Person(int id, string name, int age, string email, string password)
    {
        Id = id;
        Name = name;
        Age = age;
        Email = email;
        Password = password;


    }
}
