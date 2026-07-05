using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface ITrainingCoursesService
    {
        Task<int> AddTrainingCourse(TrainingCourseDto tc);
        Task<int>UpdateTrainingCourse(TrainingCourseDto tc);
        Task<int>DeleteTraningCourse(int TCourseId);
        Task<int> RestoreTraningCourse(int TCoursesId);
        Task<List<TrainingCourseDto>> GetAllTraningCourse();
        Task<TrainingCourseDto> GetTraningCourse(int TCourseId);
        Task<List<TrainingCourseDto>> GetDeletedTCourse();
    }
}
