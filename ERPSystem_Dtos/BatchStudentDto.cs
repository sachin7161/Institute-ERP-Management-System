using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public class BatchStudentDto
    {
        public int BatchStudentId {  get; set; }
        public int BatchId { get; set; }
        public string BatchName { get; set; }
        public int RegistrationId {  get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } 
    }
}
