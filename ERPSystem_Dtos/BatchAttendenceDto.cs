using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public class BatchAttendenceDto
    {
        public int AttendenceId { get; set; }
        public int BatchId {  get; set; }
        public string BatchName { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public DateTime AttdendenceDate { get; set; }
        public bool IsPresent { get; set; }

    }
}
