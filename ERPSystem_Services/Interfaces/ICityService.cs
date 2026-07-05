using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface ICityService
    {
        Task<int> AddCity(CityDto city);
        Task<int> UpdateCity(CityDto city);
        Task<int> DeleteCity(int CityId);
        Task<int> RestoreCity(int CityId);
        Task<List<CityDto>> GetCities();
        Task<CityDto> GetCity(int CityId) ;
        Task<List<CityDto>> GetStateWiseCities(int StateId);
    }
}
