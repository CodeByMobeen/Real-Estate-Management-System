namespace RealEstateApp.BL;

public class Commercial : Property
{
    public string UnitType { get; set; }
    public int FloorNumber { get; set; }
    public Commercial(int id, int projectId, string address, string city, decimal area, decimal price, string status, string unitType, int floor) : base(id, projectId, address, city, area, price, status) { UnitType = unitType; FloorNumber = floor; }
    public override string GetTypeName() => "Commercial";
    public override decimal CalculateRegistrationFee() => Price * .05m;
}
