using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public class StudentRegistrationDto
    {
        public int RegistrationId { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public DateTime RegistrationDate { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }    
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public float Discount { get; set; }
        public int CourseStatusId { get; set; }
        public string StatusName { get; set; }
    }
}
