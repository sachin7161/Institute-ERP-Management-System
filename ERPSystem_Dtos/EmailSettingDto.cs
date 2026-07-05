using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public class EmailSettingDto
    {
        public string EmployeeName { get; set; }
        public string EmailAddress { get; set; }
        public string Host { get; set; }
        public string Password { get; set; }
        public int Port { get; set; }
        public bool UseSSL { get; set; }
    }
}
