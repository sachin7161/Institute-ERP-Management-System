using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public  class CourseTopicDto
    {
        public int CourseTopicId { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public int TopicId { get; set; }
        public string TopicName { get; set; }
        public string PdfFile { get; set; }
    }
}
