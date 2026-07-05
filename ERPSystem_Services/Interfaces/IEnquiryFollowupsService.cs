using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IEnquiryFollowupsService
    {
        Task<int> AddEnquiryFollowup(EnquiryFollowupDto efollowup);
        Task<int> UpdateEnquiryFollowup(EnquiryFollowupDto efollowup);
        Task<int> DeleteEnquiryFollowup(int EfollowupId);
        Task<int> RestoreEnquiryFollowup(int EfollowupId);
        Task<List<EnquiryFollowupDto>> GetAllEnquiryFollowups();
        Task<List<EnquiryFollowupDto>> GetDeletedEnquiryFollowup();
        Task<EnquiryFollowupDto> GetEnquiryFollowup(int EfollowupId);
    }
}
