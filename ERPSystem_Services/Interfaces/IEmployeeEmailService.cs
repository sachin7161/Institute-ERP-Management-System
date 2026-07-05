using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IEmployeeEmailService
    {
        Task<UserDto> GetEmployeeByEmail(string email);
        Task<UserDto> GetEmployeeById(string userid);
        Task ChangeEmployeePassword(EmployeeChangePasswordDto em);
    }
}
