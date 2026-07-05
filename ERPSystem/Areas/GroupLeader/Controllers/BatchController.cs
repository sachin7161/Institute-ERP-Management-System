using ERPSystem_Dtos;
using ERPSystem_Services.Implementations;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERPSystem.Areas.GroupLeader.Controllers
{
    [Area("GroupLeader")]
    public class BatchController : Controller
    {
        private readonly ITrainingTopicsService _trainingTopicsService;
        private readonly IEmployeeService _employeeService;
        private readonly IBatchServices _batchservice;
        public BatchController(ITrainingTopicsService trainingTopicsService, IEmployeeService employeeService, IBatchServices batchservice)
        {
            _trainingTopicsService = trainingTopicsService;
            _employeeService = employeeService;
            _batchservice = batchservice;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> AddBatch()
        {
            List<TrainingTopicDto> lst = await _trainingTopicsService.GetAllTrainingeTopic();
            List<EmployeeDto> emplst = await _employeeService.GetAllEmployees();
            ViewBag.Topics = new  SelectList(lst, "TopicId", "TopicName");
            ViewBag.Employee = new SelectList(emplst, "EmployeeId", "EmployeeName");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddBatch(BatchDto batch)
        {
            if (batch == null)
            {
                return BadRequest();
            }
            else
            {
                int cnt = await _batchservice.AddBatch(batch);
                if (cnt > 0)
                {
                    ViewBag.msg = "Added Batch Successfully";
                }
                else
                {
                    ViewBag.error = "!!! not Add Batch";
                }
                List<TrainingTopicDto> lst = await _trainingTopicsService.GetAllTrainingeTopic();
                List<EmployeeDto> emplst = await _employeeService.GetAllEmployees();
                ViewBag.Topics = new SelectList(lst, "TopicId", "TopicName");
                ViewBag.Employee = new SelectList(emplst, "EmployeeId", "EmployeeName");
                return View();
            }
        }

           public async Task<IActionResult> GetBatches()
        {
            List<BatchDto>lst=await _batchservice.GetAllBatch();
            return Json(lst);

        }

        [HttpGet]
        public async Task<IActionResult> GetBatch(int id)
        {
            BatchDto batch = await _batchservice.GetById(id);
            return Json(batch);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateBatch([FromBody] BatchDto bt)
        {
            int res = await _batchservice.UpdateBatch(bt);
            return Json(res);
        }

        [HttpPost]
        public async Task<IActionResult> Deletebatch(int id)
        {
            int res=await _batchservice.DeleteBatch(id);
            return Json(res);
        }
    }
}
