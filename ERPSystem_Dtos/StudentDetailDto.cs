using System;

namespace ERPSystem_Dtos
{
    public class StudentDetailDto
    {
        public int StudentId { get; set; }

        public string StudentName { get; set; }

        public string Gender { get; set; }

        public string EmailAddress { get; set; }

        public string MobileNumber { get; set; }

        public DateTime BirthDate { get; set; }

        public string AlternateNumber { get; set; }

        public string ParentName { get; set; }

        public string ParentMobileNumber { get; set; }

        public int CityId { get; set; }

        public string CityName { get; set; }

        public string PermenantIdentitficationNumber { get; set; }

        public string Password { get; set; }

        public int BranchId { get; set; }

        public string BranchName { get; set; }
       
    }
}