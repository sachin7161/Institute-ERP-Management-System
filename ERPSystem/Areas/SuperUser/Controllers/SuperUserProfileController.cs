using Microsoft.AspNetCore.Mvc;

namespace ERPSystem.Areas.SuperUser.Controllers
{
    public class SuperUserProfileController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
