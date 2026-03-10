using Microsoft.AspNetCore.Mvc;

namespace Intelligent_Chatbot_for_Student_Queries.Controllers
{
    using Intelligent_Chatbot_for_Student_Queries.Services;
    using Microsoft.AspNetCore.Mvc;

    public class ChatController : Controller
    {
        private readonly ChatService _chatService;

        public ChatController(ChatService chatService)
        {
            _chatService = chatService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SendMessage(string message)
        {
            var response = _chatService.GetResponse(message);

            return Json(new { reply = response });
        }
    }
}
