using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface ILeadSourceService
    {
        Task<int> AddLeadSource(LeadSourceDto leadsource);
        Task<int> UpdateLeadSource(LeadSourceDto leadsource);
        Task<int> DeleteLeadSource(int leadSourceId);
        Task<int>RestoreLeadSource(int leadSourceId);
        Task<List<LeadSourceDto>>GetAllLeadSources();
        Task<LeadSourceDto>GetLead(int leadSourceId);
        Task<List<LeadSourceDto>> GetDeletedLeadSource();
    }
}
