using Microsoft.AspNetCore.Mvc;

namespace Intelligent_Chatbot_for_Student_Queries.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
