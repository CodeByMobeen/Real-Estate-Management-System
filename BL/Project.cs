namespace RealEstateApp.BL;

public class Project
{
    public int ProjectId { get; set; }
    public string Name { get; set; }
    public string City { get; set; }
    public string Description { get; set; }
    public List<Property> Properties { get; } = new();
    public Project(int id, string name, string city, string description) { ProjectId = id; Name = name; City = city; Description = description; }
    public override string ToString() => Name;
}
