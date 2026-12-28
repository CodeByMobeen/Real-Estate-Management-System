using Microsoft.Data.SqlClient;
using RealEstateApp.BL;

namespace RealEstateApp.DL;

public static class ProjectDL
{
    public static List<Project> GetAll()
    {
        List<Project> projects = LoadProjects(null, null);
        AttachProperties(projects);
        return projects;
    }

    public static Project GetById(int id)
    {
        List<Project> projects = LoadProjects(id, null);
        AttachProperties(projects);
        return projects.FirstOrDefault();
    }

    public static List<Project> Search(string q)
    {
        List<Project> projects = LoadProjects(null, $"%{q ?? string.Empty}%");
        AttachProperties(projects);
        return projects;
    }

    public static void Add(Project x) => DbHelper.Execute(connection =>
    {
        const string query = "INSERT INTO [dbo].[Projects] ([name], [city], [description]) OUTPUT INSERTED.[projectId] VALUES (@name, @city, @description);";
        using SqlCommand command = new(query, connection);
        AddParameters(command, x);
        x.ProjectId = Convert.ToInt32(command.ExecuteScalar());
    });

    public static void Update(Project x) => DbHelper.Execute(connection =>
    {
        const string query = "UPDATE [dbo].[Projects] SET [name] = @name, [city] = @city, [description] = @description WHERE [projectId] = @id;";
        using SqlCommand command = new(query, connection);
        AddParameters(command, x);
        DbHelper.AddParameter(command, "@id", x.ProjectId);
        command.ExecuteNonQuery();
    });

    public static void Delete(int id) => DbHelper.Execute(connection =>
    {
        const string query = "DELETE FROM [dbo].[Projects] WHERE [projectId] = @id;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@id", id);
        command.ExecuteNonQuery();
    });

    private static List<Project> LoadProjects(int? id, string search)
    {
        const string query = "SELECT [projectId], [name], [city], [description] FROM [dbo].[Projects] WHERE (@id IS NULL OR [projectId] = @id) AND (@search IS NULL OR [name] LIKE @search OR [city] LIKE @search);";
        return DbHelper.Execute(connection =>
        {
            using SqlCommand command = new(query, connection);
            command.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = id.HasValue ? id.Value : DBNull.Value;
            command.Parameters.Add("@search", System.Data.SqlDbType.NVarChar, 1000).Value = search == null ? DBNull.Value : search;
            using SqlDataReader reader = command.ExecuteReader();
            List<Project> items = new();
            while (reader.Read())
            {
                int descriptionOrdinal = reader.GetOrdinal("description");
                items.Add(new Project(
                    reader.GetInt32(reader.GetOrdinal("projectId")),
                    reader.GetString(reader.GetOrdinal("name")),
                    reader.GetString(reader.GetOrdinal("city")),
                    reader.IsDBNull(descriptionOrdinal) ? string.Empty : reader.GetString(descriptionOrdinal)));
            }
            return items;
        });
    }

    private static void AttachProperties(List<Project> projects)
    {
        List<Property> properties = PropertyDL.GetAll();
        foreach (Project project in projects)
            project.Properties.AddRange(properties.Where(property => property.ProjectId == project.ProjectId));
    }

    private static void AddParameters(SqlCommand command, Project x)
    {
        DbHelper.AddParameter(command, "@name", x.Name);
        DbHelper.AddParameter(command, "@city", x.City);
        DbHelper.AddParameter(command, "@description", x.Description);
    }
}
