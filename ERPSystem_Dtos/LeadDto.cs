using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public  class LeadDto
    {
        public int LeadId { get; set; }
        public string CndidateName { get; set; }
        public int QualificationId {  get; set; }
        public string QualificationName { get; set; }
        public string EmailAddress { get; set; }
        public string MobileNumber { get; set; }
        public int CityId { get; set; }
        public string CityName { get; set; }
        public int LeadSourceId { get; set; }


    }
}
