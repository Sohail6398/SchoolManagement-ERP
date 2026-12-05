using SchoolManagementSystem.Core.ViewModels;
using SchoolManagementSystem.Core.ViewModels.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Application.Interfaces
{
    public interface IAuthService
    {
        /// <summary>
        /// Method is authenticate the user if user is authentcated then implement the jwt and return the response.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<ServiceResponse<LoginResponse>> LoginAsync(LoginRequest model);

        /// <summary>
        /// Method get the Permissions of User through userId.
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<List<string>> GetPermissions(string userId);
        Task<ServiceResponse<string>> RefreshTokenAsync(string refreshToken, Guid? schoolId);
        Task LogoutAsync();
    }
}
