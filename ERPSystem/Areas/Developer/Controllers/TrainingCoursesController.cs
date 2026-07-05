using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ERPSystem.Areas.Developer.Controllers
{
    [Area("Developer")]
    public class TrainingCoursesController : Controller
    {
        private readonly ITrainingCoursesService _service;
        private readonly ITrainingTopicsService _topicsService;
        private readonly ICourseTopicsService _courseTopicservice;
        private readonly ITopicContentsService _contentService;

        public TrainingCoursesController(
            ITrainingCoursesService service,
            ITrainingTopicsService topicsService,
            ICourseTopicsService courseTopicsService,
            ITopicContentsService contentService)
        {
            _service = service;
            _topicsService = topicsService;
            _courseTopicservice = courseTopicsService;
            _contentService = contentService;
        }




        public IActionResult AddCourse()
        {
            return View();
        }




        [HttpPost]
        public async Task<JsonResult> AddCourse(TrainingCourseDto tc)
        {
            int res = await _service.AddTrainingCourse(tc);

            return Json(res);
        }




        [HttpGet]
        public async Task<JsonResult> GetCourse()
        {
            var data = await _service.GetAllTraningCourse();

            return Json(data);
        }




        [HttpGet]
        public async Task<JsonResult> GetCourseById(int id)
        {
            var data = await _service.GetTraningCourse(id);

            return Json(data);
        }




        [HttpPost]
        public async Task<JsonResult> UpdateCourse([FromBody] TrainingCourseDto tc)
        {
            var res = await _service.UpdateTrainingCourse(tc);

            return Json(res);
        }



        // ===================== DELETE COURSE =====================

        [HttpPost]
        public async Task<JsonResult> DeleteCourse(int id)
        {
            var res = await _service.DeleteTraningCourse(id);

            return Json(res);
        }




        [HttpGet]
        public async Task<IActionResult> GetTopicsByCourse(int courseId)
        {
            var allTopics = await _topicsService.GetAllTrainingeTopic();

            var selectedTopics = await _courseTopicservice
                .GetTopicsByCourseId(courseId);

            List<object> result = new List<object>();

            foreach (var t in allTopics)
            {
                var contents = await _contentService
                    .GetContentByTopicId(t.TopicId);

                result.Add(new
                {
                    topicId = t.TopicId,

                    topicName = t.TopicName,

                    isSelected = selectedTopics
                        .Any(st => st.TopicId == t.TopicId),

                    contentCount = contents.Count()
                });
            }

            return Json(result);
        }




        [HttpPost]
        public async Task<IActionResult> SaveCourseTopics(
            [FromBody] SaveCourseTopicRequestDto request)
        {
            var existingTopics = await _courseTopicservice
                .GetTopicsByCourseId(request.CourseId);




            foreach (var ex in existingTopics)
            {
                if (!request.TopicIds.Contains(ex.TopicId))
                {
                    await _courseTopicservice
                        .DeleteCourseTopic(ex.CourseTopicId);
                }
            }




            foreach (var id in request.TopicIds)
            {
                if (!existingTopics.Any(e => e.TopicId == id))
                {
                    await _courseTopicservice
                        .AddCourseTopic(new CourseTopicDto
                        {
                            CourseId = request.CourseId,
                            TopicId = id
                        });
                }
            }

            return Ok();
        }




        [HttpGet]
        public async Task<JsonResult> GetContentsByTopic(int topicId)
        {
            var data = await _contentService
                .GetContentByTopicId(topicId);

            return Json(data);
        }
        //public async Task<IActionResult> GetCourseSyllabus(int courseId)
        //{
        //    var course = await _service.GetTraningCourse(courseId);

        //    var topics = await _courseTopicservice.GetTopicsByCourseId(courseId);

        //    List<TrainingTopicDto> finalTopics =new List<TrainingTopicDto>();

        //    foreach (var t in topics)
        //    {
        //        TrainingTopicDto topicname = await _topicsService.GetTrainingTopic(t.TopicId);

        //        var contents = await _contentService.GetContentByTopicId(t.TopicId);

        //        List<TopicContentDto> finalContents =contents.Select(c => new TopicContentDto()
        //            {
        //                ContentId = c.ContentId,
        //                TopicId = c.TopicId,
        //                TopicName = topicname,
        //                ContentName = c.ContentName
        //            }).ToList();
        //        TrainingTopicDto topicDto =new TrainingTopicDto()
        //            {
        //                TopicId = t.TopicId,

        //                CourseId = t.CourseId,

        //                TopicName = topicName,

        //                PdfFile = t.PdfFile,

        //                TotalDays = finalContents.Count,

        //                Contents = finalContents
        //            };


        //        finalTopics.Add(topicDto);
        //    }


        //    TrainingCourseDto data =  new TrainingCourseDto()
        //        {
        //            CourseId = course.CourseId,

        //            CourseName = course.CourseName,

        //            FessAmount = course.FessAmount,

        //            Gst = course.Gst,

        //            Topics = finalTopics
        //        };

        //    return Json(data);
        //}

        public async Task<IActionResult> GetCourseSyllabus(int courseId)
        {
            var course = await _service.GetTraningCourse(courseId);

            if (course == null)
            {
                return NotFound();
            }

            var topics = await _courseTopicservice.GetTopicsByCourseId(courseId);

            List<TrainingTopicDto> finalTopics = new List<TrainingTopicDto>();

            foreach (var t in topics)
            {
                var topic = await _topicsService.GetTrainingTopic(t.TopicId);

                var contents = await _contentService.GetContentByTopicId(t.TopicId);

                List<TopicContentDto> finalContents = contents.Select(c => new TopicContentDto
                {
                    ContentId = c.ContentId,
                    TopicId = c.TopicId,
                    TopicName = topic.TopicName, 
                    ContentName = c.ContentName
                }).ToList();

                TrainingTopicDto topicDto = new TrainingTopicDto
                {
                    TopicId = t.TopicId,
                    CourseId = t.CourseId,
                    TopicName = topic.TopicName,
                    PdfFile = t.PdfFile,
                    TotalDays = finalContents.Count,
                    Contents = finalContents
                };

                finalTopics.Add(topicDto);
            }

            TrainingCourseDto data = new TrainingCourseDto
            {
                CourseId = course.CourseId,
                CourseName = course.CourseName,
                FessAmount = course.FessAmount,
                Gst = course.Gst,
                Topics = finalTopics
            };

            return Json(data);
        }
    }
}