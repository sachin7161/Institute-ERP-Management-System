using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public class BranchDto
    {
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int BranchTypeId { get; set; }
        public string BranchType { get; set; }
        public int CityId { get; set; }
        public string CityName { get; set; }    
        public string Address { get; set; }
        public string ContactNumber { get; set; }
        public string EmailAddress { get; set; }    
        public string BranchCode { get; set; }  
    }
}
