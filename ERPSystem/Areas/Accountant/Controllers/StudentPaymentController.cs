using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Internal;

namespace ERPSystem.Areas.Accountant.Controllers
{
    [Area("Accountant")]
    public class StudentPaymentController : Controller
    {
        private readonly IStudentRegistrationsService _registeredServices;
        private readonly IEmployeeService _employeeService;
        private readonly IStudentPaymentService _studentPaymentService;
        public StudentPaymentController(IStudentPaymentService studentPaymentService,IStudentRegistrationsService registeredServices, IEmployeeService employeeService)
        {
            _registeredServices = registeredServices;
            _employeeService = employeeService;
            _studentPaymentService = studentPaymentService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> PaymentAdd()
        {
            List<StudentRegistrationDto>lst=await _registeredServices.GetAllStudent();
            List<EmployeeDto> elst = await _employeeService.GetAllEmployees();
            ViewBag.Student = new SelectList(lst, "StudentId", "StudentName");
            ViewBag.Employee = new SelectList(elst, "EmployeeId", "EmployeeName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> PaymentAdd(StudentPaymentDto sp)
        {
            int res=await _studentPaymentService.AddPyment(sp);
            if (res > 0)
            {
                ViewBag.msg = "Payment Added Successfully";
            }
            else
            {
                ViewBag.errormsg = "Payment Not Added";
            }
            List<StudentRegistrationDto> lst = await _registeredServices.GetAllStudent();
            List<EmployeeDto> elst = await _employeeService.GetAllEmployees();
            ViewBag.Student = new SelectList(lst, "StudentId", "StudentName");
            ViewBag.Employee = new SelectList(elst, "EmployeeId", "EmployeeName");
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPayments()
        {
            List<StudentPaymentDto> lst = await _studentPaymentService.GetAllPyment();

            return Json(lst);
        }

        [HttpGet]
        public async Task<IActionResult> GetByIdPayment(int id)
        {
            StudentPaymentDto sp = await _studentPaymentService.GetByIdStudent(id);

            return Json(sp);
        }

        [HttpPost]
        public async Task<IActionResult> UpdatePayment([FromBody] StudentPaymentDto sp)
        {
            int res = await _studentPaymentService.UpdatePyment(sp);

            if (res > 0)
            {
                return Ok();
            }

            return BadRequest();
        }

        [HttpPost]
        public async Task<IActionResult> DeletePayment(int id)
        {
            int res = await _studentPaymentService.DeletePyment(id);

            if (res > 0)
            {
                return Ok();
            }

            return BadRequest();
        }
    }
}
