using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ERPSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CourseStatusController : Controller
    {
        private readonly ICourseStatusService _service;

        public CourseStatusController(ICourseStatusService service)
        {
            _service = service;
        }

        public async Task<IActionResult> AddCourseStatus()
        {
            ViewData["CourseStatuses"] = await _service.GetAllCourseStatus();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddCourseStatus(CourseStatusDto dto)
        {
            int res = await _service.AddCourseStatus(dto);

            ViewData["CourseStatuses"] = await _service.GetAllCourseStatus();

            if (res == 0)
                ViewBag.errormsg = "Not Added";
            else
                ViewBag.msg = "Added Successfully";

            return View();
        }

        [HttpGet]
        public async Task<JsonResult> GetCourseStatuses()
        {
            List<CourseStatusDto>lst=await _service.GetAllCourseStatus();
            return Json(lst);
        }

        [HttpGet]
        public async Task<JsonResult> GetCourseStatus(int id)
        {
           CourseStatusDto res= await _service.GetCourseStatus(id);
            return Json(res);
        }

        [HttpPost]
        public async Task<JsonResult> UpdateCourseStatus([FromBody] CourseStatusDto dto)
        {
            int res=await _service.UpdateCourseStatus(dto);
            return Json(res);
        }

        [HttpPost]
        public async Task<JsonResult> DeleteCourseStatus(int id)
        {
            int res=await _service.DeleteCourseStatus(id);
            return Json(res);
        }
    }
}