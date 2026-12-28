namespace RealEstateApp.BL;

public class SiteVisit
{
    public int VisitId { get; set; }
    public int PropertyId { get; set; }
    public int ClientId { get; set; }
    public int AgentId { get; set; }
    public DateTime VisitDate { get; set; }
    public string Status { get; set; }
    public string Notes { get; set; }
    public SiteVisit(int id, int propertyId, int clientId, int agentId, DateTime date, string status, string notes) { VisitId = id; PropertyId = propertyId; ClientId = clientId; AgentId = agentId; VisitDate = date; Status = status; Notes = notes; }
}
