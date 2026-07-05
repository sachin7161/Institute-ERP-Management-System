using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public class TrainingTopicDto
    {
        public int TopicId { get; set; }
        public int CourseId { get; set; }
        public string TopicName { get; set; }   
        public string PdfFile { get; set; }
        public int TotalDays { get; set; }

        public List<TopicContentDto> Contents { get; set; }
            = new List<TopicContentDto>();

    }
}
