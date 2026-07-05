using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IProfileService
    {
      
            Task<int> ChangeProfilePhoto(ChangeProfilePhotoDto model);
    }
}
