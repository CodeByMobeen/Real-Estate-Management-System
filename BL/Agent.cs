namespace RealEstateApp.BL;

public class Agent : Person
{
    private decimal commissionRate;
    public decimal CommissionRate { get => commissionRate; set => commissionRate = value < 0 || value > 100 ? throw new ArgumentOutOfRangeException(nameof(value)) : value; }
    public Agent(int id, string name, string cnic, string phone, string email, decimal commissionRate) : base(id, name, cnic, phone, email) { CommissionRate = commissionRate; }
    public override string GetRole() => "Agent";
}
