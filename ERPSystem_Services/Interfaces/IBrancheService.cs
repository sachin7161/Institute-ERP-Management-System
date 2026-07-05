using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IBrancheService
    {
        Task<int> AddBranch(BranchDto branch);
        Task<int>UpdateBranch(BranchDto branch);
        Task<int>DeleteBranch(int  branchId);
        Task<int> RestoreBranch(int branchId);
        Task<List<BranchDto>> GetAllBranches();
        Task<BranchDto> GetBranch( int branchId);
        Task<List<BranchDto>> DeletedAllBranch();
    }
}
