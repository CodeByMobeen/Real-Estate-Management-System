namespace RealEstateApp.BL;

public abstract class Person
{
    private string name = "";
    public int Id { get; set; }
    public string Name { get => name; set => name = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Name is required.") : value.Trim(); }
    public string Cnic { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    protected Person(int id, string name, string cnic, string phone, string email) { Id = id; Name = name; Cnic = cnic; Phone = phone; Email = email; }
    public abstract string GetRole();
    public override string ToString() => Name;
}
