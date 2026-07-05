using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public  class StudentPaymentDto
    {
        public int PaymentId { get; set; }
        public int RegistrationId { get; set; }
        public DateTime PaymentDate { get; set; }
        public float PaymentAmount { get; set; }
        public string PaymentFor { get; set; }
        public string PaymentMode { get; set; }
        public string PaymentDescription { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }    
    }
}
