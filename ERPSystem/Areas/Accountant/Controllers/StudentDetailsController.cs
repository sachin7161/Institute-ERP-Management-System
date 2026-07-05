using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERPSystem.Areas.Accountant.Controllers
{
    [Area("Accountant")]
    public class StudentDetailsController : Controller
    {
        private readonly IStudentdetailsService _studentService;
        private readonly ICityService _cityService;
        private readonly IBrancheService _branchService;
        private readonly IExtraServices _extraServices;
        public StudentDetailsController
        (
            IStudentdetailsService studentService,
            ICityService cityService,
            IBrancheService branchService,
            IExtraServices extraServices

        )
        {
            _studentService = studentService;
            _cityService = cityService;
            _branchService = branchService;
            _extraServices = extraServices;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> AddStudentDetails()
        {
            List<StudentDetailDto> students =await _studentService.GetAllStudentDetails();

            int count = students.Count + 1;

            StudentDetailDto dto = new StudentDetailDto()
            {
                PermenantIdentitficationNumber ="SCTI0126" + count.ToString("000")
            };

            ViewData["Students"] = students;
            ViewBag.City =new SelectList(await _cityService.GetCities(),"CityId","CityName");

            ViewBag.Branch =new SelectList(await _branchService.GetAllBranches(),"BranchId","BranchName");

            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> AddStudentDetails(StudentDetailDto student)
        {
            List<StudentDetailDto> students =await _studentService.GetAllStudentDetails();

            int count = students.Count + 1;

            student.PermenantIdentitficationNumber ="SCTI0126" + count.ToString("000");
            student.Password = await _extraServices.GeneratePassword(8);

            int res =await _studentService.AddStudentDetails(student);


            ViewData["Students"] =await _studentService.GetAllStudentDetails();

            ViewBag.City =new SelectList(await _cityService.GetCities(),"CityId","CityName");

            ViewBag.Branch =new SelectList(await _branchService.GetAllBranches(),"BranchId","BranchName");

           
            EmailDto email = new EmailDto()
            {
                EmployeeName = student.StudentName,
                EmailAddress = student.EmailAddress,
                Subject = "Student Registration Successful",
                Message = "Dear " + student.StudentName +
              ", Your registration has been completed successfully. " +
              "Your Student Code is: <b>"+student.PermenantIdentitficationNumber 
              +"</b> and your password is: <b>" + student.Password +
              "</b>. Please keep your login credentials safe. Thank You."
            };
            if (res > 0)
            {
                await _extraServices.SendMail(email);

                ViewBag.msg =
                    "Student Registration Successfully Completed.<br/>" +
                    "Please check your registered email for login credentials.";
            }
            else
            {
                ViewBag.errormsg =
                    "Student Registration Failed";
            }

            StudentDetailDto dto = new StudentDetailDto()
            {
                PermenantIdentitficationNumber ="SCTI0126" + (count + 1).ToString("000")
            };

            return View(dto);
        }

        [HttpGet]
        public async Task<JsonResult> GetStudents()
        {
            List<StudentDetailDto> lst =
                await _studentService.GetAllStudentDetails();

            return Json(lst);
        }

        [HttpGet]
        public async Task<JsonResult> GetStudent(int id)
        {
            StudentDetailDto student =
                await _studentService.GetByIdStudentDetails(id);

            return Json(student);
        }

        [HttpPost]
        public async Task<JsonResult> UpdateStudent([FromBody] StudentDetailDto student)
        {
            int res =await _studentService.UpdateStudentDetails(student);

            return Json(res);
        }

        [HttpPost]
        public async Task<JsonResult> DeleteStudent(int id)
        {
            int res =
                await _studentService.DeleteStudentDetails(id);

            return Json(res);
        }
    }
}