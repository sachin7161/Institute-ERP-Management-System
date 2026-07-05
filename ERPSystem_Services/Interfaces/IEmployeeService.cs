using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IEmployeeService
    {
        Task<int>AddEmployee(EmployeeDto employee);
        Task<int>UpdateEmployee(EmployeeDto employee);
        Task<int>DeleteEmployee(int  employeeId);
        Task<int>RestoreEmployee(int employeeId);
        Task<List<EmployeeDto>> GetAllEmployees();
        Task<List<EmployeeDto>> GetAllDeletedEmployee();
        Task<EmployeeDto> GetEmployee(int employeeId);
    }
}
