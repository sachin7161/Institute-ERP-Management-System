using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public  class TopicContentDto
    {
        public int ContentId { get; set; }
        public int TopicId { get; set; }
        public string TopicName { get; set; }
        public string ContentName { get; set; }
        public string VideoFile { get; set; }
        public string Ppts { get; set; }

    }
}
