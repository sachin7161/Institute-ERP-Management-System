using ERPSystem_Dtos;
using ERPSystem_Services;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
//using Mono.TextTemplating;

namespace ERPSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class QualificationController : Controller
    {
        private readonly IQualificationService _qualification;

        public QualificationController(IQualificationService qualification)
        {
            _qualification = qualification;
        }

        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> AddQualification()
        {
            ViewData["Qualification"] = await _qualification.GetAllQualifications();
            return View();
        }
        [HttpPost]

        public async Task<IActionResult> AddQualification(QualificationDto qualification)
        {
            int quali = await _qualification.AddQuelification(qualification);
            ViewData["Qualification"] = await _qualification.GetAllQualifications();
            if (quali == 0)
            {
                ViewBag.errormsg = "!! Not Added Qualification";
            }
            else
            {
                ViewBag.msg = "Added Successfully";
            }
            ModelState.Clear();

            return View();

        }

        [HttpGet]
        public async Task<IActionResult> GetQualification()
        {
            List<QualificationDto> lst = await _qualification.GetAllQualifications();
            return Json(lst);
        }

        [HttpGet]
        public async Task<IActionResult> GetQualificationById(int id)
        {
            QualificationDto qu = await _qualification.GetQualification(id);
            return Json(qu);

        }
        [HttpPost]
        public async Task<IActionResult> UpdateQualification([FromBody] QualificationDto qu)
        {
            int q=await _qualification.UpdateQualification(qu);
            return Json(q);
        }
        [HttpPost]

        public async Task<IActionResult> DeleteQualification(int id)
        {
            int q=await _qualification.DeleteQualification(id);
            return Json(q);
        }
    }
 }
