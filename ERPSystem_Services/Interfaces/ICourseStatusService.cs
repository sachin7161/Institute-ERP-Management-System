using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public  interface ICourseStatusService
    {
        Task<int> AddCourseStatus(CourseStatusDto courseSta);
        Task<int> UpdateCourseStatus(CourseStatusDto coursesta);
        Task<int> DeleteCourseStatus(int courseStatusId);
        Task<int>RestoreCourseStatus(int courseStatusId);
        Task<List<CourseStatusDto>> GetAllCourseStatus();
        Task<List<CourseStatusDto>> GetDeleteCourseStatus();
        Task<CourseStatusDto> GetCourseStatus( int courseStatusId);
    }
}
