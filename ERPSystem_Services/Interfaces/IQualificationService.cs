using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IQualificationService
    {
        Task<int>AddQuelification(QualificationDto Qualification);
        Task<int>UpdateQualification(QualificationDto Qualification);
        Task<int>DeleteQualification(int QualificationId);
        Task <int>RestoreQualification(int qualificationid);
        Task<List<QualificationDto>> GetAllQualifications();
        Task<List<QualificationDto>> GetDeletedQualification();
        Task<QualificationDto> GetQualification(int QualificationId);

    }
}
