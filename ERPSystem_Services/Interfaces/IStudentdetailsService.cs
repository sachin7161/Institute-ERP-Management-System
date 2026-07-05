using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IStudentdetailsService
    {
        Task<int>AddStudentDetails(StudentDetailDto sdetails);
        Task<int>UpdateStudentDetails(StudentDetailDto sdetails);
        Task<int>DeleteStudentDetails(int studentId);
        Task<int>RestoreStudentDetails(int studentid);
        Task<List<StudentDetailDto>>GetAllStudentDetails();
        Task<StudentDetailDto>GetByIdStudentDetails(int studentid);
        Task<List<StudentDetailDto>>GetStudentDetails();
    }
}
