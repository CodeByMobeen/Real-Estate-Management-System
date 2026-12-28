using Microsoft.Data.SqlClient;
using RealEstateApp.BL;

namespace RealEstateApp.DL;

public static class AgentDL
{
    public static List<Agent> GetAll() => DbHelper.Execute(connection =>
    {
        const string query = "SELECT [agentId], [name], [cnic], [phone], [email], [commissionRate] FROM [dbo].[Agents];";
        using SqlCommand command = new(query, connection);
        using SqlDataReader reader = command.ExecuteReader();
        List<Agent> items = new();
        while (reader.Read()) items.Add(ReadAgent(reader));
        return items;
    });

    public static Agent GetById(int id) => DbHelper.Execute(connection =>
    {
        const string query = "SELECT [agentId], [name], [cnic], [phone], [email], [commissionRate] FROM [dbo].[Agents] WHERE [agentId] = @id;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@id", id);
        using SqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? ReadAgent(reader) : null;
    });

    public static List<Agent> Search(string q) => DbHelper.Execute(connection =>
    {
        const string query = "SELECT [agentId], [name], [cnic], [phone], [email], [commissionRate] FROM [dbo].[Agents] WHERE [name] LIKE @search OR [phone] LIKE @search;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@search", $"%{q ?? string.Empty}%");
        using SqlDataReader reader = command.ExecuteReader();
        List<Agent> items = new();
        while (reader.Read()) items.Add(ReadAgent(reader));
        return items;
    });

    public static void Add(Agent x) => DbHelper.Execute(connection =>
    {
        const string query = "INSERT INTO [dbo].[Agents] ([name], [cnic], [phone], [email], [commissionRate]) OUTPUT INSERTED.[agentId] VALUES (@name, @cnic, @phone, @email, @commissionRate);";
        using SqlCommand command = new(query, connection);
        AddParameters(command, x);
        x.Id = Convert.ToInt32(command.ExecuteScalar());
    });

    public static void Update(Agent x) => DbHelper.Execute(connection =>
    {
        const string query = "UPDATE [dbo].[Agents] SET [name] = @name, [cnic] = @cnic, [phone] = @phone, [email] = @email, [commissionRate] = @commissionRate WHERE [agentId] = @id;";
        using SqlCommand command = new(query, connection);
        AddParameters(command, x);
        DbHelper.AddParameter(command, "@id", x.Id);
        command.ExecuteNonQuery();
    });

    public static void Delete(int id) => DbHelper.Execute(connection =>
    {
        const string query = "DELETE FROM [dbo].[Agents] WHERE [agentId] = @id;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@id", id);
        command.ExecuteNonQuery();
    });

    private static Agent ReadAgent(SqlDataReader reader) => new(
        reader.GetInt32(reader.GetOrdinal("agentId")),
        reader.GetString(reader.GetOrdinal("name")),
        reader.IsDBNull(reader.GetOrdinal("cnic")) ? string.Empty : reader.GetString(reader.GetOrdinal("cnic")),
        reader.GetString(reader.GetOrdinal("phone")),
        reader.IsDBNull(reader.GetOrdinal("email")) ? string.Empty : reader.GetString(reader.GetOrdinal("email")),
        reader.GetDecimal(reader.GetOrdinal("commissionRate")));

    private static void AddParameters(SqlCommand command, Agent x)
    {
        DbHelper.AddParameter(command, "@name", x.Name);
        DbHelper.AddParameter(command, "@cnic", x.Cnic);
        DbHelper.AddParameter(command, "@phone", x.Phone);
        DbHelper.AddParameter(command, "@email", x.Email);
        DbHelper.AddParameter(command, "@commissionRate", x.CommissionRate);
    }
}
