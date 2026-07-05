using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface ICourseTopicsService
    {
        Task<int>AddCourseTopic(CourseTopicDto courseTopic);
        Task<int>UpdateCourseTopic(CourseTopicDto courseTopic);
        Task<int>DeleteCourseTopic(int  courseTopicId);
        Task<int>RestoreCourseTopic(int courseTopicId);
        Task<List<CourseTopicDto>> GetAllCourseTopics();
        Task<List<CourseTopicDto>> GetDeletedCourseTopic();
        Task<CourseTopicDto> GetCourseTopicById(int courseTopicId);
        Task<List<CourseTopicDto>> GetTopicsByCourseId(int courseId);
        Task<int> DeleteByCourseId(int courseId);
    }
}
