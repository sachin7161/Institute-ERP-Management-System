using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public class BatchExamDto
    {
        public int BatchExamId { get; set; }
        public int BatchId { get; set; }
        public string BatchName { get; set; }
        public DateTime ExamDate { get; set; }
        public DateTime StartTime {  get; set; }
        public DateTime EndTime { get; set; }
        public string Status { get; set; }

    }
}
