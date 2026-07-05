using ERPSystem_Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Interfaces
{
    public interface IRolesService
    {
        Task<int>AddRole(RoleDto role);
        Task<int> UpdateRole(RoleDto role);
        Task<int>DeleteRole(int roleid);
        Task<int>RestoreRole(int  roleid);
        Task<List<RoleDto>>GetAllRole();
        Task<List<RoleDto>> GetDeletedRole();
        Task<RoleDto> GetRole(int roleid);
    }
}
