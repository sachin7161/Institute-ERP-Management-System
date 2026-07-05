using ERPSystem_Dtos;
using ERPSystem_Services.Implementations;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERPSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BranchController : Controller
    {
        private readonly IBrancheService _branchService;
        private readonly ICityService _cityService;
        private readonly IBranchTypeService _branchTypeService;

        public BranchController(
            IBrancheService branchService,
            ICityService cityService,
            IBranchTypeService branchTypeService)
        {
            _branchService = branchService;
            _cityService = cityService;
            _branchTypeService = branchTypeService;
        }

        public async Task<IActionResult> AddBranch()
        {
            ViewData["Branches"] = await _branchService.GetAllBranches();
            List<CityDto> cities = await _cityService.GetCities();
            ViewBag.City = new SelectList(cities, "CityId", "CityName");
             List<BranchTypeDto>branches=await _branchTypeService.GetAllBranchTypes();
            ViewBag.BranchType = new SelectList(branches, "BranchTypeId", "BranchType");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddBranch(BranchDto branch)
        {
            int res = await _branchService.AddBranch(branch);

            ViewData["Branches"] = await _branchService.GetAllBranches();
            ViewBag.City = new SelectList(await _cityService.GetCities(), "CityId", "CityName");
            ViewBag.BranchType = new SelectList(await _branchTypeService.GetAllBranchTypes(), "BranchTypeId", "BranchType");

            if (res == 0)
                ViewBag.errormsg = "Branch Not Added";
            else
                ViewBag.msg = "Branch Added Successfully";

            return View();
        }

        [HttpGet]
        public async Task<JsonResult> GetBranches()
        {
           List<BranchDto>lst=await _branchService.GetAllBranches();
            return Json(lst);   
        }

        [HttpGet]
        public async Task<JsonResult> GetBranch(int id)
        {
           BranchDto branch= await _branchService.GetBranch(id);
            return Json(branch);
        }

        [HttpPost]
        public async Task<JsonResult> UpdateBranch([FromBody] BranchDto branch)
        {
            int res=await _branchService.UpdateBranch(branch);
            return Json(res);
        }

        [HttpPost]
        public async Task<JsonResult> DeleteBranch(int id)
        {
            int res=await _branchService.DeleteBranch(id);
            return Json(res);
        }

        
    }
}