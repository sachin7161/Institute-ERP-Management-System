using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public class TrainingCourseDto
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public float FessAmount { get; set; }
        public float Gst { get; set; }
        public List<TrainingTopicDto> Topics { get; set; } = new List<TrainingTopicDto>();

    }
}
