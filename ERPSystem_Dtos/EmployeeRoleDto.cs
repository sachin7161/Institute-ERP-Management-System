using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public class EmployeeRoleDto
    {
        public int EmployeeRoleId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }    
    }
}
