namespace RealEstateApp.BL;

public class House : Property
{
    public int Bedrooms { get; set; }
    public int Floors { get; set; }
    public House(int id, int projectId, string address, string city, decimal area, decimal price, string status, int bedrooms, int floors) : base(id, projectId, address, city, area, price, status) { Bedrooms = bedrooms; Floors = floors; }
    public override string GetTypeName() => "House";
    public override decimal CalculateRegistrationFee() => Price * .03m;
}
