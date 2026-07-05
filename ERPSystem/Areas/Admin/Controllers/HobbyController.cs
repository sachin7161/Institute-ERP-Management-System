using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ERPSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HobbyController : Controller
    {
        public readonly IHobbyService _hobbyService;
        public HobbyController(IHobbyService hobbyService)
        {
            _hobbyService = hobbyService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> AddHobby()
        {
            ViewData["Hobby"]=await _hobbyService.GetAllHobbys();
            return View();
        }
        [HttpPost]

        public async Task<IActionResult> AddHobby( HobbyDto hobby)
        {
            int h = await _hobbyService.AddHobby(hobby);
            ViewData["Hobby"] = await _hobbyService.GetAllHobbys();
            ModelState.Clear();
            if (h != 0)
            {
                ViewBag.msg = "Hobby Added Successfully";
            }
            else
            {
                ViewBag.errormsg = "Not added Hobby";
            }
            return View();
        }

        [HttpGet]

        public async Task<IActionResult> GetHobby()
        {
            List<HobbyDto> lst = await _hobbyService.GetAllHobbys();
            return Json(lst);
        }

        public async Task<IActionResult> GetHobbyById(int id)
        {
            HobbyDto hobby = await _hobbyService.GetHobby(id);
            return Json(hobby);

        }

        public async Task<IActionResult> Update([FromBody] HobbyDto hobby)
        {
            int res=await _hobbyService.UpdateHobby(hobby);
            return Json(res);
        }
    }
}
