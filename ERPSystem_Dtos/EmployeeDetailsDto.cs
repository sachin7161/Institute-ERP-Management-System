using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public class EmployeeDetailsDto
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public int EmployeeRoleId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Gender { get; set; }
        public string EmailAddress { get; set; }
        public string MobileNumber { get; set; }
        public DateTime BirthDate { get; set;  }
        public string AlternateNumber { get; set; }
        public int CityId { get; set; }
        public string CityName { get; set; }

        public string EmployeeCode { get; set; }
        public int BranchId { get; set; }
        public string BranchCode { get; set; }
        public string ProfilePhoto { get; set; }
    }
}
