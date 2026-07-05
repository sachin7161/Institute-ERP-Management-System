using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public class SaveCourseTopicRequestDto
    {
        public int CourseId { get; set; }
        public List<int> TopicIds { get; set; }
    }
}
