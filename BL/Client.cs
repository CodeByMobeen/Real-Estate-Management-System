namespace RealEstateApp.BL;

public class Client : Person
{
    public string ClientType { get; set; }
    public Client(int id, string name, string cnic, string phone, string email, string clientType) : base(id, name, cnic, phone, email) { ClientType = clientType; }
    public Client(Client other) : this(other.Id, other.Name, other.Cnic, other.Phone, other.Email, other.ClientType) { }
    public override string GetRole() => "Client";
}
