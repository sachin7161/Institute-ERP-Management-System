using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERPSystem.Areas.Developer.Controllers
{
    [Area("Developer")]
    public class TopicContentsController : Controller
    {
        public readonly ITrainingTopicsService _trainingTopicsService;
        public readonly ITopicContentsService _topicContentsService;
        IWebHostEnvironment _env;

        public TopicContentsController(ITrainingTopicsService trainingTopicsService,
            ITopicContentsService topicContentsService,
            IWebHostEnvironment env)
        {
            _trainingTopicsService = trainingTopicsService;
            _topicContentsService = topicContentsService;
            _env = env;
        }

        [HttpGet]
        public async Task<IActionResult> AddTopicContent()
        {
            var lst = await _trainingTopicsService.GetAllTrainingeTopic();
            ViewBag.TopicContent = new SelectList(lst, "TopicId", "TopicName");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddTopicContent(TopicContentDto tc, IFormFile videofile, IFormFile PPTfile)
        {
            await SaveFiles(tc, videofile, PPTfile);

            await _topicContentsService.AddContent(tc);

            TempData["msg"] = "Content Added Successfully";
            return RedirectToAction("AddTopicContent");
        }

        public async Task<IActionResult> GetContents()
        {
            var data = await _topicContentsService.GetAllContent();
            return Json(data);
        }

        public async Task<IActionResult> GetContent(int id)
        {
            var data = await _topicContentsService.GetContentById(id);
            return Json(data);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTopicContent(TopicContentDto tc, IFormFile videofile, IFormFile PPTfile)
        {
            var old = await _topicContentsService.GetContentById(tc.ContentId);

            await SaveFiles(tc, videofile, PPTfile, old);

            await _topicContentsService.UpdateContent(tc);

            return Json(1);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _topicContentsService.DeleteContent(id);
            return Json(1);
        }

       
        private async Task SaveFiles(TopicContentDto tc, IFormFile videofile, IFormFile PPTfile, TopicContentDto old = null)
        {
            string Clean(string name) => name.Replace(" ", "_");

           
            if (videofile != null)
            {
                string folder = Path.Combine(_env.WebRootPath, "ContentVideoFile");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = $"{Clean(tc.ContentName)}_video_{Guid.NewGuid()}{Path.GetExtension(videofile.FileName)}";
                string path = Path.Combine(folder, fileName);

                using (FileStream fs = new FileStream(path, FileMode.Create))
                {
                    await videofile.CopyToAsync(fs);
                }

                tc.VideoFile = "/ContentVideoFile/" + fileName;
            }
            else if (old != null)
            {
                tc.VideoFile = old.VideoFile;
            }

          
            if (PPTfile != null)
            {
                string folder = Path.Combine(_env.WebRootPath, "ContentPPt");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = $"{Clean(tc.ContentName)}_ppt_{Guid.NewGuid()}{Path.GetExtension(PPTfile.FileName)}";
                string path = Path.Combine(folder, fileName);

                using (FileStream fs = new FileStream(path, FileMode.Create))
                {
                    await PPTfile.CopyToAsync(fs);
                }

                tc.Ppts = "/ContentPPt/" + fileName;
            }
            else if (old != null)
            {
                tc.Ppts = old.Ppts;
            }
        }
    }
}