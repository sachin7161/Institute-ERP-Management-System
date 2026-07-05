using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IStudentRegistrationsService
    {
        Task<int> AddStudentRegistration(StudentRegistrationDto sregistration);
        Task<int> UpdateStudent(StudentRegistrationDto sregistration);
        Task<int> DeleteStudent(int studentId);
        Task<int> RestoreStudent(int studentid);
        Task<List<StudentRegistrationDto>> GetAllStudent();
        Task<StudentRegistrationDto> GetByIdStudent(int studentid);
        Task<List<StudentRegistrationDto>> GetDeletedStudent();
    }
}
