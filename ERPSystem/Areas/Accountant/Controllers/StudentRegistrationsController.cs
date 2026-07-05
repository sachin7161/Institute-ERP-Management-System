using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERPSystem.Areas.Accountant.Controllers
{
    [Area("Accountant")]
    public class StudentRegistrationsController : Controller
    {

        readonly IStudentdetailsService _studentdetailsService;
        readonly ITrainingCoursesService _trainingcoursesService;
        readonly IEmployeeService _employeeService;
        readonly ICourseStatusService _courseStatusService;
        readonly IStudentRegistrationsService _registrationsService;
        public StudentRegistrationsController(IStudentRegistrationsService registrationsService,IStudentdetailsService studentdetailsService, ITrainingCoursesService trainingcoursesService, IEmployeeService employeeService, ICourseStatusService courseStatusService)
        {
            _studentdetailsService = studentdetailsService;
            _trainingcoursesService = trainingcoursesService;
            _employeeService = employeeService;
            _courseStatusService = courseStatusService;
            _registrationsService = registrationsService;
        }

        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> StudentRegistration()
        {
            List<StudentDetailDto> sdlst = await _studentdetailsService.GetAllStudentDetails();
            List<TrainingCourseDto> tlst = await _trainingcoursesService.GetAllTraningCourse();
            List<EmployeeDto> elst = await _employeeService.GetAllEmployees();
            List<CourseStatusDto> clst = await _courseStatusService.GetAllCourseStatus();
            ViewBag.students = new SelectList(sdlst, "StudentId", "StudentName");

            ViewBag.courses = new SelectList(tlst, "CourseId", "CourseName");

            ViewBag.employees = new SelectList(elst, "EmployeeId", "EmployeeName");

            ViewBag.statuses = new SelectList(clst, "CourseStatusId", "StatusName");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> StudentRegistration(StudentRegistrationDto st)
        {

            int res=await _registrationsService.AddStudentRegistration(st);
            List<StudentDetailDto>sdlst=await _studentdetailsService.GetAllStudentDetails();
            List<TrainingCourseDto>tlst=await _trainingcoursesService.GetAllTraningCourse();
            List<EmployeeDto>elst=await _employeeService.GetAllEmployees();
            List<CourseStatusDto> clst = await _courseStatusService.GetAllCourseStatus();
            if (res > 0)
            {
                ViewBag.msg = "Student Registration Successsfully";
            }
            else
            {
                ViewBag.error = "Student Not Add";
            }
            ViewBag.students = new SelectList(sdlst,"StudentId","StudentName");

            ViewBag.courses = new SelectList(tlst,"CourseId","CourseName");

            ViewBag.employees = new SelectList(elst,"EmployeeId","EmployeeName");

            ViewBag.statuses = new SelectList(clst,"CourseStatusId","StatusName");
            return View(st);
        }

        [HttpGet]
        public async Task<IActionResult> GetStudentRegistration()
        {
            List<StudentRegistrationDto>lst=await _registrationsService.GetAllStudent();
            return Json(lst);
        }

        [HttpGet]
        public async Task<IActionResult> GetByIdStudent(int id)
        {
            StudentRegistrationDto st=await _registrationsService.GetByIdStudent(id);
            return Json(st);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStudent([FromBody] StudentRegistrationDto st)
        {
            int res = await _registrationsService.UpdateStudent(st);

            if (res > 0)
            {
                return Ok();
            }

            return BadRequest();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            int res = await _registrationsService.DeleteStudent(id);

            if (res > 0)
            {
                return Ok();
            }

            return BadRequest();
        }
    }
}
