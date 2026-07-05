using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IOragnizationDetailsService
    {
        Task<int> AddDetail(OragnizationDetailDto oragnizationd);
        Task<int>UpdateDetail(OragnizationDetailDto oragnizationd);
        Task<int> DeleteDetail(int oragnizationid);
        Task<int>RestoreDetail(int oragnizationid);
        Task<List<OragnizationDetailDto>> GetAllDetails();
        Task<List<OragnizationDetailDto>> GetDeletedDetails();
        Task<OragnizationDetailDto> GetDetail(int oragnizationId);
    }
}
