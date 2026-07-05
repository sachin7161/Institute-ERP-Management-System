using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERPSystem.Areas.Accountant.Controllers
{
    [Area("Accountant")]
    public class SudentqualificationController : Controller
    {
        private readonly IStudentQualificationsService _service;
        private readonly IQualificationService qualificationService;
        private readonly IStudentdetailsService _sdetails;

        public SudentqualificationController(IStudentQualificationsService service,IQualificationService qualificationService, IStudentdetailsService sdetails)
        {
            _service = service;
            this.qualificationService = qualificationService;
            _sdetails = sdetails;
        }

        public IActionResult Index()
        {
            return View();
        }

        

        [HttpGet]
        public async Task<IActionResult> AddQualification()
        {
            ViewData["Qualifications"] = await _service.GetAllStudentQualification();
            List<QualificationDto>lst= await qualificationService.GetAllQualifications();
            List<StudentDetailDto>st=await _sdetails.GetAllStudentDetails();
            ViewBag.StudentQualifications =new SelectList(lst, "QualificationId", "QualificationName");
            ViewBag.Studentdetails = new SelectList(st, "StudentId", "StudentName");

            return View();
        }

        

        [HttpPost]
        public async Task<IActionResult> AddQualification
        (
            StudentQualificationDto qualification
        )
        {
            int res =
                await _service.AddStudentQualification(qualification);

            ViewData["Qualifications"] =
                await _service.GetAllStudentQualification();

            if (res > 0)
            {
                ViewBag.msg =
                    "Qualification Added Successfully";
            }
            else
            {
                ViewBag.errormsg =
                    "Qualification Not Added";
            }

            return View();
        }

       

        [HttpGet]
        public async Task<JsonResult> GetQualifications()
        {
            List<StudentQualificationDto> lst =
                await _service.GetAllStudentQualification();

            return Json(lst);
        }

       

        [HttpGet]
        public async Task<JsonResult> GetQualification(int id)
        {
            StudentQualificationDto qualification =
                await _service.GetBuIdStudentQualification(id);

            return Json(qualification);
        }

        

        [HttpPost]
        public async Task<JsonResult> UpdateQualification
        (
            [FromBody]
            StudentQualificationDto qualification
        )
        {
            int res =
                await _service.UpdateStudentQualification(qualification);

            return Json(res);
        }

     

        [HttpPost]
        public async Task<JsonResult> DeleteQualification(int id)
        {
            int res =
                await _service.DeleteStudentQualification(id);

            return Json(res);
        }
    }
}