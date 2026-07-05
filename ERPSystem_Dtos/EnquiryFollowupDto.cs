using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public  class EnquiryFollowupDto
    {
        public int FollowupId { get; set; }
        public int EnquiryId { get; set; }   
        public string CandidateName {  get; set; }
        public DateTime FollowupDate { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Details { get; set; }
        public DateTime NextFollowupDate { get; set; }

    }
}
