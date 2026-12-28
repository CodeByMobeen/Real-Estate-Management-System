using Microsoft.Data.SqlClient;
using RealEstateApp.BL;

namespace RealEstateApp.DL;

public static class ClientDL
{
    public static List<Client> GetAll() => DbHelper.Execute(connection =>
    {
        const string query = "SELECT [clientId], [name], [cnic], [phone], [email], [clientType] FROM [dbo].[Clients];";
        using SqlCommand command = new(query, connection);
        using SqlDataReader reader = command.ExecuteReader();
        List<Client> items = new();
        while (reader.Read()) items.Add(ReadClient(reader));
        return items;
    });

    public static Client GetById(int id) => DbHelper.Execute(connection =>
    {
        const string query = "SELECT [clientId], [name], [cnic], [phone], [email], [clientType] FROM [dbo].[Clients] WHERE [clientId] = @id;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@id", id);
        using SqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? ReadClient(reader) : null;
    });

    public static List<Client> Search(string q) => DbHelper.Execute(connection =>
    {
        const string query = "SELECT [clientId], [name], [cnic], [phone], [email], [clientType] FROM [dbo].[Clients] WHERE [name] LIKE @search OR [phone] LIKE @search OR [cnic] LIKE @search;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@search", $"%{q ?? string.Empty}%");
        using SqlDataReader reader = command.ExecuteReader();
        List<Client> items = new();
        while (reader.Read()) items.Add(ReadClient(reader));
        return items;
    });

    public static void Add(Client x) => DbHelper.Execute(connection =>
    {
        const string query = "INSERT INTO [dbo].[Clients] ([name], [cnic], [phone], [email], [clientType]) OUTPUT INSERTED.[clientId] VALUES (@name, @cnic, @phone, @email, @clientType);";
        using SqlCommand command = new(query, connection);
        AddParameters(command, x);
        x.Id = Convert.ToInt32(command.ExecuteScalar());
    });

    public static void Update(Client x) => DbHelper.Execute(connection =>
    {
        const string query = "UPDATE [dbo].[Clients] SET [name] = @name, [cnic] = @cnic, [phone] = @phone, [email] = @email, [clientType] = @clientType WHERE [clientId] = @id;";
        using SqlCommand command = new(query, connection);
        AddParameters(command, x);
        DbHelper.AddParameter(command, "@id", x.Id);
        command.ExecuteNonQuery();
    });

    public static void Delete(int id) => DbHelper.Execute(connection =>
    {
        const string query = "DELETE FROM [dbo].[Clients] WHERE [clientId] = @id;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@id", id);
        command.ExecuteNonQuery();
    });

    private static Client ReadClient(SqlDataReader reader) => new(
        reader.GetInt32(reader.GetOrdinal("clientId")),
        reader.GetString(reader.GetOrdinal("name")),
        reader.IsDBNull(reader.GetOrdinal("cnic")) ? string.Empty : reader.GetString(reader.GetOrdinal("cnic")),
        reader.GetString(reader.GetOrdinal("phone")),
        reader.IsDBNull(reader.GetOrdinal("email")) ? string.Empty : reader.GetString(reader.GetOrdinal("email")),
        reader.GetString(reader.GetOrdinal("clientType")));

    private static void AddParameters(SqlCommand command, Client x)
    {
        DbHelper.AddParameter(command, "@name", x.Name);
        DbHelper.AddParameter(command, "@cnic", x.Cnic);
        DbHelper.AddParameter(command, "@phone", x.Phone);
        DbHelper.AddParameter(command, "@email", x.Email);
        DbHelper.AddParameter(command, "@clientType", x.ClientType);
    }
}
