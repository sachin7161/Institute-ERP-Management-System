using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IHobbyService
    {
        Task<int>AddHobby(HobbyDto hobby);
        Task<int>UpdateHobby(HobbyDto hobby);
        Task<int>DeleteHobby(int hobbyId);
        Task<int>RestoreHobby(int hobbyId);
        Task<HobbyDto>GetHobby(int  hobbyid);
        Task<List<HobbyDto>> GetAllHobbys();
        Task<List<HobbyDto>> DeletedHobbys();
    }
}
