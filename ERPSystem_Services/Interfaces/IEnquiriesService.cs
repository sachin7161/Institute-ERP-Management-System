using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IEnquiriesService
    {
        Task<int>AddEnquiry(EnquiryDto enquiry);
        Task<int>UpdateEnquiry(EnquiryDto enquiry);
        Task<int>DeleteEnquiry(int enquiryId);
        Task<int>RestoreEnquiry(int enquiryId);
        Task<List<EnquiryDto>> GetAllEnquiries();
        Task<List<EnquiryDto>> GetAllDeletedEnquiries();
        Task<EnquiryDto> GetEnquiry(int EnquiryId);
    }
}
