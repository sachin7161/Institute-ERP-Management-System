using ERPSystem_Dtos;
using ERPSystem_Services.Implementations;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
//using Mono.TextTemplating;

namespace ERPSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CityController : Controller
    {
        private readonly IStateService _Service;
        private readonly ICityService _cityService;

        public CityController(IStateService service, ICityService cityService)
        {
            _Service = service;
            _cityService = cityService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> AddCity()
        {
            ViewData["Cities"]=await _cityService.GetCities();
            List<StateDto> lst = await _Service.GetStates();
            ViewBag.State = new SelectList(lst, "StateId", "StateName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddCity(CityDto city)
        {
            int ct = await _cityService.AddCity(city);
            ViewData["Cities"] = await _cityService.GetCities();
            List<StateDto> lst = await _Service.GetStates();
            ViewBag.State = new SelectList(lst, "StateId", "StateName");
            if (ct == 0)
            {
                ViewBag.errormsg = "!! Not Added City";
            }
            else
            {
                ViewBag.msg = " City Added Successfully";
            }
            return View();
        }

        [HttpGet]

        public async Task<JsonResult> GetCities()
        {
            List<CityDto> lst = await _cityService.GetCities();
            return Json(lst);
        }

        [HttpGet]
        public async Task<JsonResult> GetCity(int id)
        {
            CityDto city = await _cityService.GetCity(id);
            return Json(city);
        }

        [HttpPost]
        public async Task<JsonResult> UpdateCity([FromBody] CityDto city)
        {
            int res = await _cityService.UpdateCity(city);
            return Json(res);
        }


        [HttpPost]
        public async Task<JsonResult> DeleteCity(int id)
        {
            int res = await _cityService.DeleteCity(id);
            return Json(res);
        }
    }
}
