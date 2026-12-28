using Microsoft.Data.SqlClient;
using RealEstateApp.BL;

namespace RealEstateApp.DL;

public static class SiteVisitDL
{
    public static List<SiteVisit> GetAll() => DbHelper.Execute(connection =>
    {
        const string query = "SELECT [visitId], [propertyId], [clientId], [agentId], [visitDate], [status], [notes] FROM [dbo].[SiteVisits];";
        using SqlCommand command = new(query, connection);
        using SqlDataReader reader = command.ExecuteReader();
        List<SiteVisit> items = new();
        while (reader.Read()) items.Add(ReadSiteVisit(reader));
        return items;
    });

    public static SiteVisit GetById(int id) => DbHelper.Execute(connection =>
    {
        const string query = "SELECT [visitId], [propertyId], [clientId], [agentId], [visitDate], [status], [notes] FROM [dbo].[SiteVisits] WHERE [visitId] = @id;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@id", id);
        using SqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? ReadSiteVisit(reader) : null;
    });

    public static List<SiteVisit> Search(string q) => DbHelper.Execute(connection =>
    {
        const string query = "SELECT [visitId], [propertyId], [clientId], [agentId], [visitDate], [status], [notes] FROM [dbo].[SiteVisits] WHERE [status] LIKE @search OR [notes] LIKE @search;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@search", $"%{q ?? string.Empty}%");
        using SqlDataReader reader = command.ExecuteReader();
        List<SiteVisit> items = new();
        while (reader.Read()) items.Add(ReadSiteVisit(reader));
        return items;
    });

    public static void Add(SiteVisit x) => DbHelper.Execute(connection =>
    {
        const string query = "INSERT INTO [dbo].[SiteVisits] ([propertyId], [clientId], [agentId], [visitDate], [status], [notes]) OUTPUT INSERTED.[visitId] VALUES (@propertyId, @clientId, @agentId, @visitDate, @status, @notes);";
        using SqlCommand command = new(query, connection);
        AddParameters(command, x);
        x.VisitId = Convert.ToInt32(command.ExecuteScalar());
    });

    public static void Update(SiteVisit x) => DbHelper.Execute(connection =>
    {
        const string query = "UPDATE [dbo].[SiteVisits] SET [propertyId] = @propertyId, [clientId] = @clientId, [agentId] = @agentId, [visitDate] = @visitDate, [status] = @status, [notes] = @notes WHERE [visitId] = @id;";
        using SqlCommand command = new(query, connection);
        AddParameters(command, x);
        DbHelper.AddParameter(command, "@id", x.VisitId);
        command.ExecuteNonQuery();
    });

    public static void Delete(int id) => DbHelper.Execute(connection =>
    {
        const string query = "DELETE FROM [dbo].[SiteVisits] WHERE [visitId] = @id;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@id", id);
        command.ExecuteNonQuery();
    });

    private static SiteVisit ReadSiteVisit(SqlDataReader reader)
    {
        int notesOrdinal = reader.GetOrdinal("notes");
        return new SiteVisit(
            reader.GetInt32(reader.GetOrdinal("visitId")),
            reader.GetInt32(reader.GetOrdinal("propertyId")),
            reader.GetInt32(reader.GetOrdinal("clientId")),
            reader.GetInt32(reader.GetOrdinal("agentId")),
            reader.GetDateTime(reader.GetOrdinal("visitDate")),
            reader.GetString(reader.GetOrdinal("status")),
            reader.IsDBNull(notesOrdinal) ? string.Empty : reader.GetString(notesOrdinal));
    }

    private static void AddParameters(SqlCommand command, SiteVisit x)
    {
        DbHelper.AddParameter(command, "@propertyId", x.PropertyId);
        DbHelper.AddParameter(command, "@clientId", x.ClientId);
        DbHelper.AddParameter(command, "@agentId", x.AgentId);
        DbHelper.AddParameter(command, "@visitDate", x.VisitDate);
        DbHelper.AddParameter(command, "@status", x.Status);
        DbHelper.AddParameter(command, "@notes", x.Notes);
    }
}
