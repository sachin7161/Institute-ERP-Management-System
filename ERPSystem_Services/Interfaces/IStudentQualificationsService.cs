using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IStudentQualificationsService
    {
        Task<int> AddStudentQualification(StudentQualificationDto squalification);
        Task<int> UpdateStudentQualification(StudentQualificationDto squalification);
        Task<int>DeleteStudentQualification(int studentId);
        Task<int> RestoreStudentQualification(int studentid);
        Task<List<StudentQualificationDto>> GetAllStudentQualification();
        Task<StudentQualificationDto> GetBuIdStudentQualification(int studentid);
        Task<List<StudentQualificationDto>> GetDeletedStudentQualification();
    }
}
