using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Dtos
{
    public class OragnizationDetailDto
    {
        public int OragnizationId { get; set; }
        public string OragnizationName { get; set; }
        public string Address { get; set; }
        public string GSTNumber { get; set; }
        public string PANNumber { get; set; }
        public string TANNumber { get; set; }
        public string Logo { get; set; }
        public string LandlineNumber { get; set; }
        public string MobileNumber { get; set; }
        public string EmailAddress { get; set; }
    }
}
