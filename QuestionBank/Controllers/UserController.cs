using Microsoft.AspNetCore.Mvc;

namespace QuestionBank.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
    }
}
