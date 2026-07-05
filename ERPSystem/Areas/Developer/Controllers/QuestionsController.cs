using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERPSystem.Areas.Developer.Controllers
{
    [Area("Developer")]
    public class QuestionsController : Controller
    {
        private readonly IContentQuestionService _questionService;
        private readonly ITopicContentsService _topicContentsService;
        private readonly ITrainingTopicsService _topicService;

        public QuestionsController(
            IContentQuestionService questionService,
            ITopicContentsService topicContentsService,
            ITrainingTopicsService topicService)
        {
            _questionService = questionService;
            _topicContentsService = topicContentsService;
            _topicService = topicService;
        }

        public IActionResult AddQuestion()
        {
            return View();
        }

        public async Task<IActionResult> GetQuestions()
        {
            var data = await _questionService.GetAllContentQuestions();
            return Json(data);
        }

        public async Task<IActionResult> GetQuestion(int id)
        {
            var data = await _questionService.GetContentQuestion(id);
            return Json(data);
        }

        [HttpPost]
        public async Task<IActionResult> AddQuestion([FromBody] ContentQuestionDto q)
        {
            await _questionService.AddContentQuestion(q);
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuestion([FromBody] ContentQuestionDto q)
        {
            await _questionService.UpdateContentQuestion(q);
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _questionService.DeleteContentQuestion(id);
            return Ok();
        }

      
        public async Task<IActionResult> GetTopics()
        {
            var data = await _topicService.GetAllTrainingeTopic();

            return Json(data);
        }

        
        public async Task<IActionResult> GetContentByTopic(int topicId)
        {
            var data = await _topicContentsService.GetContentByTopicId(topicId);
            return Json(data);
        }

    }
}