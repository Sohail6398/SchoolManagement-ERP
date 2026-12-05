using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Application.Interfaces;
using SchoolManagementSystem.Core.Entities.SchoolEntities;
using SchoolManagementSystem.Core.ViewModels.SchoolVMs;
using System.Security.Claims;

namespace SchoolManagementSystem.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IRolePermissionService _rolePermissionService;
        private ISchoolContext _schoolContext;

        public RolesController(IRolePermissionService rolePermissionService, ISchoolContext schoolContext)
        {
            this._rolePermissionService = rolePermissionService;
            this._schoolContext = schoolContext;
        }

        [HttpGet]
        [Route("RoleManagement/GetSystemRoles")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> GetSystemRoles()
        {
            var result = await _rolePermissionService.GetAllRolesAsync();
            return StatusCode(result.StatusCode, result);
        }

        [Authorize]
        [HttpGet]
        [Route("RoleManagement/GetSchoolRoles")]
        public async Task<IActionResult> GetSchoolRoles()
        {
            if (_schoolContext.SchoolId == Guid.Empty)
                return Unauthorized("School context missing");

            var result = await _rolePermissionService.GetAllRolesAsyncBySchoolId(_schoolContext.SchoolId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        [Authorize]
        [Route("RoleManagement/CreateRole")]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleRequest model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            Guid? schoolId = User.IsInRole("SuperAdmin")
                ? null
                : _schoolContext.SchoolId;

            var result = await _rolePermissionService.CreateRoleAsync(model.RoleName, schoolId, userId!);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete]
        [Authorize]
        [Route("RoleManagement/DeleteRole{roleId}")]
        public async Task<IActionResult> DeleteRole(string roleId)
        {
            var result = await _rolePermissionService.DeleteRoleAsync(roleId);
            return StatusCode(result.StatusCode, result);
        }


    }
}
