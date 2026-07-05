using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface ILeadService
    {
        Task<int> AddLead(LeadDto Lead);
        Task<int> UpdateLead(LeadDto Lead);
        Task<int> DeleteLead(int LeadId);
        Task<int> RestoreLead(int LeadId);
        Task<List<LeadDto>> GetAllLeads();
        Task<List<LeadDto>> GetDeletedLead();
        Task<LeadDto> GetLead(int LeadId);
    }
}
