using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public class StudentQualificationDto
    {
        public int StudentQualificationId { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int QualificationId { get; set; }
        public string QualificationName { get; set; }
        public string University { get; set; }
        public string Medium { get; set; }
        public DateTime PassingYear { get; set; }
        public float Percentage { get; set; }
    }
}
