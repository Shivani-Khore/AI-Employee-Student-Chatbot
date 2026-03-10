namespace Intelligent_Chatbot_for_Student_Queries.Services
{
    using Intelligent_Chatbot_for_Student_Queries.Data;
    using System.Linq;

    public class ChatService
    {
        private readonly ApplicationDbContext _context;

        public ChatService(ApplicationDbContext context)
        {
            _context = context;
        }

        public string GetResponse(string userMessage)
        {
            var message = userMessage.ToLower();

            var knowledge = _context.KnowledgeBases
                .ToList()
                .FirstOrDefault(k => message.Contains(k.Keywords.ToLower()));

            if (knowledge != null)
            {
                return knowledge.Answer;
            }

            return "Sorry, I can only answer company or student related questions.";
        }
        // ai related
        //public async Task<string> GetResponse(string userMessage)
        //{
        //    var knowledge = _context.KnowledgeBases
        //        .FirstOrDefault(k => userMessage.Contains(k.Keywords));

        //    if (knowledge != null)
        //    {
        //        return knowledge.Answer;
        //    }

        //    // Future AI integration
        //    var aiResponse = await _openAIService.GetAIResponse(userMessage);

        //    return aiResponse;
        //}
    }
}
