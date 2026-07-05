using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public  interface IEmployeeRoleService
    {
        Task<int> AddEmployeeRole(EmployeeRoleDto emprole);
        Task<int>UpdateEmployeeRole(EmployeeRoleDto emprole);
        Task<int>DeleteEmployeeRole(int  emproleId);
        Task<int>RestoreEmployeeRole(int emproleId);
        Task<List<EmployeeRoleDto>> GetAllEmployeRole();
        Task<List<EmployeeRoleDto>> GetDeleteEmployeeRole();
        Task<EmployeeRoleDto>GetEmployee(int emproleId);
    }
}
