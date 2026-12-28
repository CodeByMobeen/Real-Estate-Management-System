namespace RealEstateApp.BL;

public class User
{
    public int UserId { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public string Role { get; set; }
    public string Email { get; set; }
    public int? AgentId { get; set; }
    public User(string userName, string password) : this(userName, password, "Admin") { }
    public User(string userName, string password, string role) { UserName = userName; Password = password; Role = role; }
}
