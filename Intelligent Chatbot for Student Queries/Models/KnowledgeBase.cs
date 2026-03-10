namespace Intelligent_Chatbot_for_Student_Queries.Models
{
    public class KnowledgeBase
    {
        public int Id { get; set; }

        public string Category { get; set; }  // Student / Employee

        public string Question { get; set; }

        public string Keywords { get; set; }

        public string Answer { get; set; }
    }
}
