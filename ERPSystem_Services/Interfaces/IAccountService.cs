using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IAccountService
    {
        Task<EmployeeDetailsDto> EmployeeLogin(EmployeeLoginDto login);
    }
}
