using Microsoft.AspNetCore.Mvc;

namespace QuestionBank.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
    }
}
