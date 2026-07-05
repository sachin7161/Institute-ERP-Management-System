using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ERPSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BranchTypeController : Controller
    {
        private readonly IBranchTypeService _service;

        public BranchTypeController(IBranchTypeService service)
        {
            _service = service;
        }

        public async Task<IActionResult> AddBranchType()
        {
            ViewData["BranchTypes"] = await _service.GetAllBranchTypes();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddBranchType(BranchTypeDto branchType)
        {
            int res = await _service.AddBranchType(branchType);

            ViewData["BranchTypes"] = await _service.GetAllBranchTypes();

            if (res == 0)
                ViewBag.errormsg = "Not Added";
            else
                ViewBag.msg = "Added Successfully";

            return View();
        }

        [HttpGet]
        public async Task<JsonResult> GetBranchTypes()
        {
          List<BranchTypeDto>lst= await _service.GetAllBranchTypes();
            return Json(lst);
        }

        [HttpGet]
        public async Task<JsonResult> GetBranchType(int id)
        {
          BranchTypeDto branch= await _service.GetBranchType(id);
            return Json(branch);
        }

        [HttpPost]
        public async Task<JsonResult> UpdateBranchType([FromBody] BranchTypeDto branchType)
        {
            int res= await _service.UpdateBranchType(branchType);
            return Json(res);
        }

        [HttpPost]
        public async Task<JsonResult> DeleteBranchType(int id)
        {
            int res= await _service.DeletBranchType(id);
            return Json(res);
        }
    }
}