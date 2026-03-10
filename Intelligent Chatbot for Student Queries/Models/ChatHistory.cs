namespace Intelligent_Chatbot_for_Student_Queries.Models
{
    using System;

    public class ChatHistory
    {
        public int Id { get; set; }   // Primary Key

        public int UserID { get; set; }

        public string UserMessage { get; set; }

        public string AIResponse { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
