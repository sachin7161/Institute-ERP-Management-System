using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ERPSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LeadSourceController : Controller
    {
        public readonly ILeadSourceService _LeadSourceService;
        public LeadSourceController(ILeadSourceService leadSourceService)
        {
            _LeadSourceService = leadSourceService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> AddLeadSource()
        {
            ViewData["LeadSource"]=await _LeadSourceService.GetAllLeadSources();
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> AddLeadSource( LeadSourceDto leads)
        {
            int led = await _LeadSourceService.AddLeadSource(leads);
            ViewData["LeadSource"] = await _LeadSourceService.GetAllLeadSources();
            ModelState.Clear();
            if (led != 0)
            {
                ViewBag.msg = "LeadSource Added Successfully";
            }
            else
            {
                ViewBag.errormsg = "Not Added LeadSource";
            }
            return View();
        }

        [HttpGet]

        public async Task<IActionResult> GetAllLeadSource()
        {
            List<LeadSourceDto>lst=await _LeadSourceService.GetAllLeadSources();
            return Json(lst);
        }
        [HttpGet]
        public async Task<IActionResult>GetById(int id)
        {
            LeadSourceDto lead = await _LeadSourceService.GetLead(id);
            return Json(lead);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateLeadSource([FromBody] LeadSourceDto leads)
        {
            int res=await _LeadSourceService.UpdateLeadSource(leads);
            return Json(res);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteLeadSource(int id)
        {
            int re=await _LeadSourceService.DeleteLeadSource(id);
            return Json(re);
        }
    }
}
