using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IBatchServices
    {
        Task<int> AddBatch(BatchDto batch);
        Task<int>UpdateBatch(BatchDto batch);
        Task<int>DeleteBatch(int  batchId);
        Task<int>RestoreBatch(int batchId);
        Task<List<BatchDto>> GetAllBatch();
        Task<BatchDto> GetById(int batchId);
        Task<List<BatchDto>> GetDeleted();
    }
}
