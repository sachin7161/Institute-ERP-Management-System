using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IExtraServices
    {
        Task SendMail(EmailDto email);
        Task<string> GenerateOtp(int size);
        Task<string> GeneratePassword(int size);
        Task<string> GenerateEmployeeCode();
    }
}
