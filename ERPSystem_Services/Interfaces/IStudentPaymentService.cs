using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IStudentPaymentService
    {
        Task<int> AddPyment(StudentPaymentDto payment);
        Task<int> UpdatePyment(StudentPaymentDto payment);
        Task<int> DeletePyment(int paymentid);
        Task<int> RestorePyment(int paymentid);
        Task<List<StudentPaymentDto>> GetAllPyment();
        Task<StudentPaymentDto> GetByIdStudent(int payment);
        Task<List<StudentPaymentDto>> GetDeletePyement();
    }
}
