using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public class EnquiryDto
    {
        public int EnquiryId { get; set; }
        public string CandidateName { get; set; }
        public DateTime EnquiryDate { get; set; }
        public int QualificationId { get; set; }
        public string QualificationName { get; set; }

        public string EnquiryFor { get; set; }
        public string LeadSource { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }    
        public string IntrestingTrainingMode { get; set; }
        public string IntrestTopic { get; set; }
        public string Status { get; set; }
    }
}
