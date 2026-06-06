using Microsoft.AspNetCore.Mvc;

namespace Payroll_Management_System.Controllers
{
    public class UserController : Controller
    {
        [Route("login")]
        public IActionResult UserLogin()
        {
            return View();
        }


        [Route("profile")]
        public IActionResult UserProfile()
        {
            return View();
        }
    }
}
