using Microsoft.AspNetCore.Mvc;

namespace ERPSystem.Areas.Counsellor.Controllers
{
    public class ProfileController : Controller
    {
        [Area("Counsellor")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
