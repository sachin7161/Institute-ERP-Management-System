using ERPSystem.Controllers;
using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ERPSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class StateController : Controller
    {
        private readonly IStateService _Service;
        public StateController(IStateService Service)
        {
            _Service = Service;
        }
       
        public IActionResult Index()
        {
           return View();   
        }

        public async  Task<IActionResult> AddState()
        {
            ViewData["State"] = await _Service.GetStates();
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> AddState(StateDto st)
        {
            ViewData["State"] = await _Service.GetStates();
            int state = await _Service.AddState(st);
            ModelState.Clear();
            ViewData["State"] = await _Service.GetStates();
                if (state == 0)
                {
                    ViewBag.errormsg = "!! Not Added state";
                }
                else
                {
                    ViewBag.msg = "Added Successfully";
                }
            return View();
        }

        [HttpGet]

        public async Task<IActionResult> GetStates()
        {
            List<StateDto> lst = await _Service.GetStates();
            return Json(lst);   
        }
        [HttpGet]
        public async Task<IActionResult> GetState(int id)
        {
            StateDto state=await _Service.GetState(id);
            return Json(state);
        }

        [HttpPost]

        public async Task<IActionResult> UpdateState([FromBody] StateDto state)
        {
            int res=await _Service.UpdateState(state);
            return Json(res);

        }
        [HttpPost]
        public async Task<IActionResult> DeleteState(int id)
        {
            int res=await _Service.DeleteState(id);
            return Json(res);
        }
    }
}
