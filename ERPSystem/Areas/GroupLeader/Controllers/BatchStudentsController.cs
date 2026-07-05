using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERPSystem.Areas.GroupLeader.Controllers
{
    [Area("GroupLeader")]
    public class BatchStudentsController : Controller
    {
        public readonly IBatchServices _batchServices;
        public readonly IStudentRegistrationsService _studentRegistrationsService;
        public readonly IBatchStudents _batchStudentsService;

        public BatchStudentsController(IBatchServices batchServices, IStudentRegistrationsService studentRegistrationsService,IBatchStudents batchstudent)
        {
            _batchServices= batchServices;
            _studentRegistrationsService =studentRegistrationsService;
            _batchStudentsService = batchstudent;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> AddBatchStudent()
        {
            List<BatchDto>blst=await  _batchServices.GetAllBatch();
            List<StudentRegistrationDto> slst=await _studentRegistrationsService.GetAllStudent();
            List<BatchStudentDto> bslst = await _batchStudentsService.GetAllBatchStudents();
            ViewBag.Batch = new SelectList(blst, "BatchId", "BatchName");
            ViewBag.studentreg = new SelectList(slst, "RegistrationId", "StudentName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddBatchStudent(BatchStudentDto bs)
        {
            int res = await _batchStudentsService.AddBatchStudent(bs);
            if (res > 0)
            {
                ViewBag.msg = "Student Add successfully";
            }
            else
            {
                ViewBag.errormsg = "!! Not Added Student Successfully";
            }
            List<BatchDto> blst = await _batchServices.GetAllBatch();
            List<StudentRegistrationDto> slst = await _studentRegistrationsService.GetAllStudent();
            List<BatchStudentDto> bslst = await _batchStudentsService.GetAllBatchStudents();
            ViewBag.Batch = new SelectList(blst, "BatchId", "BatchName");
            ViewBag.studentreg = new SelectList(slst, "RegistrationId", "StudentName");
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetBatchStudent()
        {
            List<BatchStudentDto> lst = await _batchStudentsService.GetAllBatchStudents();
            return Json(lst);
        }
    }
}
