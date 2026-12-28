namespace RealEstateApp.BL;

public class Plot : Property
{
    public string PlotNumber { get; set; }
    public string Category { get; set; }
    public Plot(int id, int projectId, string address, string city, decimal area, decimal price, string status, string plotNumber, string category) : base(id, projectId, address, city, area, price, status) { PlotNumber = plotNumber; Category = category; }
    public override string GetTypeName() => "Plot";
    public override decimal CalculateRegistrationFee() => Price * .02m;
}
