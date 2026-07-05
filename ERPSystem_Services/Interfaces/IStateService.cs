using System;
using System.Collections.Generic;
using System.Text;
using ERPSystem_Dtos;
namespace ERPSystem_Services.Interfaces
{
    public interface IStateService
    {
        Task<int> AddState(StateDto state);
        Task<int> UpdateState(StateDto state);
        Task<int> DeleteState(int StateId);
        Task<int> RestoreState(int StateId);
        Task<List<StateDto>> GetStates();
        Task<StateDto> GetState(int Id);
    }
}
