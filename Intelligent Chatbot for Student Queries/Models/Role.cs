namespace Intelligent_Chatbot_for_Student_Queries.Models
{
    public class Role
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; }  // Admin, Student, Employee
        public ICollection<User> Users { get; set; }
    }
}
