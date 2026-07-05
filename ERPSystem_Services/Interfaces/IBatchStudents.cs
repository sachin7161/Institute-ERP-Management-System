using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IBatchStudents
    {
        Task<int>AddBatchStudent(BatchStudentDto batchStudent);
        Task<int>UpdateBatchStudent(BatchStudentDto batchStudent);
        Task<int>DeleteBatchStudent(int batchStudentId);
        Task<int> RestoreBatchStudent(int batchStudentId);
        Task<List<BatchStudentDto>> GetAllBatchStudents();
        Task<BatchStudentDto> GetBYIdBatchStudents(int batchStudentId);
        Task<List<BatchStudentDto>> GetDeleted();
    }
}
