using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ERPSystem.Areas.Developer.Controllers
{
    [Area("Developer")]
    public class TrainingTopicsController : Controller
    {
        public readonly ITrainingTopicsService _trainingTopicsService;
        IWebHostEnvironment env;
        public TrainingTopicsController(ITrainingTopicsService trainingTopicsService, IWebHostEnvironment webHostEnvironment)
        {
            _trainingTopicsService = trainingTopicsService;
            env = webHostEnvironment;   
        }
      
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> AddtrainingTopic()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddtrainingTopic(TrainingTopicDto tt,IFormFile[] pdf)
        {

            string folder = env.WebRootPath+ "/TrainingTopicPdf/"+tt.TopicName;
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            string data = "";
            int i = 1;
            foreach(IFormFile f in pdf)
            {
                string pdfname = i +tt.TopicName+ Path.GetExtension(f.FileName);
                string pdfpath = folder + "/" + pdfname;
                FileStream fs=new FileStream(pdfpath, FileMode.Create);
                f.CopyTo(fs);
                data += "," + pdfname;
                fs.Close();
                i++;
            }
            data=data.Substring(1,data.Length-1);
            tt.PdfFile = data;
            int p=await _trainingTopicsService.AddTrainingTopic(tt);
            ModelState.Clear();
            ViewBag.msg = "Topic Added Successfully";
            return View();
        }

        [HttpGet]

        public async Task<IActionResult>GetTopic()
        {
            List<TrainingTopicDto> lst = await _trainingTopicsService.GetAllTrainingeTopic();
            return Json(lst);
        }

        [HttpGet]

        public async Task<IActionResult> GetById(int id)
        {
            TrainingTopicDto res=await _trainingTopicsService.GetTrainingTopic(id);
            return Json(res);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateTopic(TrainingTopicDto tt, IFormFile[] pdf)
        {
            var existing = await _trainingTopicsService.GetTrainingTopic(tt.TopicId);

            string folder = Path.Combine(env.WebRootPath, "TrainingTopicPdf", tt.TopicName);

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string data = "";
            int i = 1;

            if (pdf != null && pdf.Length > 0)
            {
                foreach (var f in pdf)
                {
                    string pdfname = i + "_" + tt.TopicName + Path.GetExtension(f.FileName);
                    string pdfpath = Path.Combine(folder, pdfname);

                    using (var fs = new FileStream(pdfpath, FileMode.Create))
                    {
                        await f.CopyToAsync(fs);
                    }

                    data += "," + pdfname;
                    i++;
                }

                if (!string.IsNullOrEmpty(data))
                    data = data.Substring(1);

                tt.PdfFile = data;
            }
            else
            {
                tt.PdfFile = existing.PdfFile;
            }

            int res = await _trainingTopicsService.UpdateTrainingTopic(tt);
            return Json(res);
        }

        public async Task<IActionResult> DeleteTopic(int id)
        {
            int res=await _trainingTopicsService.DeleteTrainingTopic(id);
            return Json(res);
        }
    }
}
