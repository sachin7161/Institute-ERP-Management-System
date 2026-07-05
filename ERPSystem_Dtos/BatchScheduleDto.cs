using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public class BatchScheduleDto
    {
        public int SheduleId { get; set; }
        public int BatchId { get; set; }
        public string BatchName { get; set; }
        public int ContentId { get; set; }
        public string ContentName {  get; set; }
        public DateTime ExpectedDate { get; set; }
        public DateTime ActualDate { get; set; }
        public string Remark { get; set; }

    }
}
