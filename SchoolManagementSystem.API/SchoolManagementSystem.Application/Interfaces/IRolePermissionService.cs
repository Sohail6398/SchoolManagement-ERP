using SchoolManagementSystem.Core.Entities.Authorization;
using SchoolManagementSystem.Core.ViewModels.Responses;
using SchoolManagementSystem.Core.ViewModels.RoleVMs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Application.Interfaces
{
    public interface IRolePermissionService
    {
        Task<ServiceResponse<List<RolesListViewModel>>> GetAllRolesAsync();
        Task<ServiceResponse<string>> CreateRoleAsync(string roleName, Guid? schoolId, string UserId);
        Task<ServiceResponse<string>> DeleteRoleAsync(string roleId);
        Task<ServiceResponse<List<RolesListViewModel>>> GetAllRolesAsyncBySchoolId(Guid schoolId);

        //Task<ServiceResponse<string>> AssignAllPermissionsToRoleAsync(string roleName);

        //Task<ServiceResponse<string>> AssignRoleToUserAsync(string userId, string roleName);

        //Task<ServiceResponse<List<string>>> GetRolePermissionsAsync(string roleName);
    }
}
