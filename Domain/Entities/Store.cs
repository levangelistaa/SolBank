namespace PraticaBackEnd.Domain.Entities;

public class Store
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    private string Cnpj { get; }
    private string Adress { get; set; }
    public bool IsActive { get; private set; }

    public Store(int id, string name, string cnpj, string adress)
    {
        Id = id;
        Name = name;
        Cnpj = cnpj;
        Adress = adress;
        IsActive = true;
    }
}
