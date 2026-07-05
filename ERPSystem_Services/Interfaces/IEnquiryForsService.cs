using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IEnquiryForsService
    {
        Task<int> AddEnquiry(EnquiryForDto enquiryFor);
        Task<int>UpdateEnquiry(EnquiryForDto enquiryFor);
        Task<int>DeleteEnquiry(int enquiryId);
        Task<int>RestoreEnquiry(int enquiryId);
        Task<List<EnquiryForDto>> GetAllEnquiryFor();
        Task<List<EnquiryForDto>> GetDeletedEnquiry();
        Task<EnquiryForDto> GetEnquiryFor(int enquiryId);
    }
}
