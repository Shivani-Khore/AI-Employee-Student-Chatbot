using Intelligent_Chatbot_for_Student_Queries.Models;

public class User
{
    public int UserID { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public int RoleID { get; set; }
    public Role Role { get; set; }
}