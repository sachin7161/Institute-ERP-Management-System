using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public class EmployeeEmailDto
    {
        public int EmployeeId { get; set; } 
        public string EmployeeName { get; set; }
        public string Gender { get; set; }
        public string EmailAddress {  get; set; }
        public string MobileNumber { get; set; }
        public DateTime Birthdate { get; set; }
        public string AlterMobileNumber { get; set; }
        public string EmployeeCode { get; set; }

    }
}
