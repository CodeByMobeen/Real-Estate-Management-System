using Microsoft.Data.SqlClient;
using RealEstateApp.BL;

namespace RealEstateApp.DL;

public static class UserDL
{
    public static User Authenticate(string userName, string password) => DbHelper.Execute(connection =>
    {
        const string query = "SELECT [userId], [userName], [role], [email], [agentId] FROM [dbo].[Users] WHERE [userName] = @userName AND [passwordHash] = @passwordHash;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@userName", userName);
        DbHelper.AddParameter(command, "@passwordHash", PasswordHelper.Hash(password));
        using SqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? ReadUser(reader) : null;
    });

    public static List<User> GetAll() => DbHelper.Execute(connection =>
    {
        const string query = "SELECT [userId], [userName], [role], [email], [agentId] FROM [dbo].[Users];";
        using SqlCommand command = new(query, connection);
        using SqlDataReader reader = command.ExecuteReader();
        List<User> users = new();
        while (reader.Read()) users.Add(ReadUser(reader));
        return users;
    });

    public static User GetById(int id) => DbHelper.Execute(connection =>
    {
        const string query = "SELECT [userId], [userName], [role], [email], [agentId] FROM [dbo].[Users] WHERE [userId] = @userId;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@userId", id);
        using SqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? ReadUser(reader) : null;
    });

    public static List<User> Search(string value) => DbHelper.Execute(connection =>
    {
        const string query = "SELECT [userId], [userName], [role], [email], [agentId] FROM [dbo].[Users] WHERE [userName] LIKE @search;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@search", $"%{value ?? string.Empty}%");
        using SqlDataReader reader = command.ExecuteReader();
        List<User> users = new();
        while (reader.Read()) users.Add(ReadUser(reader));
        return users;
    });

    public static void Add(User item) => DbHelper.Execute(connection =>
    {
        const string query = "INSERT INTO [dbo].[Users] ([userName], [passwordHash], [role], [email], [agentId]) OUTPUT INSERTED.[userId] VALUES (@userName, @passwordHash, @role, @email, @agentId);";
        using SqlCommand command = new(query, connection);
        AddUserParameters(command, item);
        item.UserId = Convert.ToInt32(command.ExecuteScalar());
    });

    public static void Update(User item) => DbHelper.Execute(connection =>
    {
        const string query = "UPDATE [dbo].[Users] SET [userName] = @userName, [passwordHash] = @passwordHash, [role] = @role, [email] = @email, [agentId] = @agentId WHERE [userId] = @userId;";
        using SqlCommand command = new(query, connection);
        AddUserParameters(command, item);
        DbHelper.AddParameter(command, "@userId", item.UserId);
        command.ExecuteNonQuery();
    });

    public static void Delete(int id) => DbHelper.Execute(connection =>
    {
        const string query = "DELETE FROM [dbo].[Users] WHERE [userId] = @userId;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@userId", id);
        command.ExecuteNonQuery();
    });

    private static User ReadUser(SqlDataReader reader)
    {
        int userIdOrdinal = reader.GetOrdinal("userId");
        int userNameOrdinal = reader.GetOrdinal("userName");
        int roleOrdinal = reader.GetOrdinal("role");
        int emailOrdinal = reader.GetOrdinal("email");
        int agentIdOrdinal = reader.GetOrdinal("agentId");
        return new User(reader.GetString(userNameOrdinal), string.Empty, reader.GetString(roleOrdinal))
        {
            UserId = reader.GetInt32(userIdOrdinal),
            Email = reader.IsDBNull(emailOrdinal) ? string.Empty : reader.GetString(emailOrdinal),
            AgentId = reader.IsDBNull(agentIdOrdinal) ? null : reader.GetInt32(agentIdOrdinal)
        };
    }

    private static void AddUserParameters(SqlCommand command, User item)
    {
        DbHelper.AddParameter(command, "@userName", item.UserName);
        DbHelper.AddParameter(command, "@passwordHash", PasswordHelper.Hash(item.Password));
        DbHelper.AddParameter(command, "@role", item.Role);
        DbHelper.AddParameter(command, "@email", item.Email);
        DbHelper.AddParameter(command, "@agentId", item.AgentId.HasValue ? (object)item.AgentId.Value : DBNull.Value);
    }
}
