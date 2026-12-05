using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.Interfaces;
using SchoolManagementSystem.Core.ApplicationUser;
using SchoolManagementSystem.Core.Entities.Authorization;
using SchoolManagementSystem.Core.ViewModels.Responses;
using SchoolManagementSystem.Core.ViewModels.RoleVMs;
using SchoolManagementSystem.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Application.Services
{
    public class RolesPermissionsService : IRolePermissionService
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;

        public RolesPermissionsService(RoleManager<AppRole> roleManager,
            IUnitOfWork unitOfWork,
            UserManager<AppUser> userManager,
            IMapper mapper)
        {
            this._roleManager = roleManager;
            this._unitOfWork = unitOfWork;
            this._userManager = userManager;
            this._mapper = mapper;
        }

        /// <summary>
        /// Get the all roles for all School.
        /// </summary>
        /// <returns></returns>
        public async Task<ServiceResponse<List<RolesListViewModel>>> GetAllRolesAsync()
        {
            var response = new ServiceResponse<List<RolesListViewModel>>();
            var roles = (await _roleManager.Roles.ToListAsync())
                .Where(r=>r.SchoolId == null);

            if (roles.Count() == 0)
            {
                response.IsSuccess = false;
                response.Message = "No roles found.";
                response.StatusCode = 404;
                return response;
            }
            response.IsSuccess = true;
            response.Data = _mapper.Map<List<RolesListViewModel>>(roles);
            response.StatusCode = 200;
            return response;
        }

        /// <summary>
        /// Get the all roles by School Id.
        /// </summary>
        /// <param name="schoolId"></param>
        /// <returns></returns>
        public async Task<ServiceResponse<List<RolesListViewModel>>> GetAllRolesAsyncBySchoolId(Guid schoolId)
        {
            var response = new ServiceResponse<List<RolesListViewModel>>();
            var roles = (await _roleManager.Roles.ToListAsync())
                .Where(r => r.SchoolId == schoolId);

            if (roles.Count() == 0)
            {
                response.IsSuccess = false;
                response.Message = "No roles found.";
                response.StatusCode = 404;
                return response;
            }
            response.IsSuccess = true;
            response.Data = _mapper.Map<List<RolesListViewModel>>(roles);
            response.StatusCode = 200;
            return response;
        }

        /// <summary>
        /// Create the new role.
        /// </summary>
        /// <param name="roleName"></param>
        /// <param name="schoolId"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public async Task<ServiceResponse<string>> CreateRoleAsync(string roleName, Guid? schoolId,string UserId)
        {
            var response = new ServiceResponse<string>();
            if(string.IsNullOrWhiteSpace(roleName))
            {
                response.StatusCode = 400;
                response.IsSuccess = false;
                response.Message = "Invalid Role name";
                return response;
            }
            
            var existingRole = await _roleManager.FindByNameAsync(roleName);
            if (existingRole != null && existingRole.SchoolId == schoolId)
            {
                response.StatusCode = 400;
                response.IsSuccess = false;
                response.Message = "This role is already exist";
                return response;
            }
            bool isSystemRole = schoolId == null;
            var role = new AppRole
            {
                Name = roleName,
                NormalizedName = roleName.ToUpper(),
                SchoolId = schoolId,
                CreatedById = UserId,
                CreatedBy = await _userManager.FindByIdAsync(UserId),
                CreatedDate = DateTime.UtcNow,
                IsSystemRole = isSystemRole
            };

            var result = await _roleManager.CreateAsync(role);

            if (!result.Succeeded)
            {
                response.StatusCode = 501;
                response.IsSuccess = false;
                response.Message = "Role is not created. Please try after some time";
                return response;
            }

            // update the response
            response.IsSuccess = true;
            response.StatusCode = 201;
            response.Message = "Role created successfully";
            return response;
        }

        /// <summary>
        /// Delete the role by Id.
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public async Task<ServiceResponse<string>> DeleteRoleAsync(string roleId)
        {
            var response = new ServiceResponse<string>();
            if (string.IsNullOrEmpty(roleId))
            {
                response.StatusCode = 400;
                response.IsSuccess = false;
                response.Message = "Invalid Role Id";
                return response;
            }
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role == null)
            {
                response.StatusCode = 404;
                response.IsSuccess = false;
                response.Message = "Role not found";
                return response;
            }
            var result = await _roleManager.DeleteAsync(role);
            if(!result.Succeeded)
            {
                response.IsSuccess = false;
                response.StatusCode = 501;
                response.Message = "Role could not be deleted. Please try after some time.";
            }
            response.IsSuccess = true;
            response.StatusCode = 200;
            response.Message = "Role deleted successfully.";
            return response;
        }
        
    }
}
