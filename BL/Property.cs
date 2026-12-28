namespace RealEstateApp.BL;

public abstract class Property
{
    private decimal price;
    public int PropertyId { get; set; }
    public int ProjectId { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public decimal AreaSize { get; set; }
    public decimal Price { get => price; set => price = value < 0 ? throw new ArgumentOutOfRangeException(nameof(value)) : value; }
    public string Status { get; set; } = "Available";
    protected Property(int id, int projectId, string address, string city, decimal areaSize, decimal price, string status) { PropertyId = id; ProjectId = projectId; Address = address; City = city; AreaSize = areaSize; Price = price; Status = status; }
    public abstract string GetTypeName();
    public abstract decimal CalculateRegistrationFee();
    public virtual string GetDetails() => $"{GetTypeName()} | {Address}, {City} | {AreaSize} sqft | {Price:C} | {Status}";
    public override string ToString() => $"{PropertyId} - {Address} ({Status})";
}
