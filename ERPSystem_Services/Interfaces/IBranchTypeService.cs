using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IBranchTypeService
    {
        Task<int>AddBranchType(BranchTypeDto branchType);
        Task<int>UpdateBranchType(BranchTypeDto branchType);
        Task<int>DeletBranchType(int  branchTypeId);
        Task<int>RestoredBranchType(int branchTypeId);
        Task<List<BranchTypeDto>> GetAllBranchTypes();
        Task<List<BranchTypeDto>> GetDeletedBranchType();
        Task<BranchTypeDto> GetBranchType( int branchtypeId);
    }
}
