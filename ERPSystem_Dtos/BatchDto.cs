using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public class BatchDto
    {
        public int BatchId { get; set; }
        public string BatchName { get; set; }   
        public int TopicId { get; set; }
        public string TopicName { get; set; }   
        public DateTime StartDate {  get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }

        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }

    }
}
