using AutoMapper;
using Azure.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.Interfaces;
using SchoolManagementSystem.Core.ApplicationUser;
using SchoolManagementSystem.Core.Entities.Authorization;
using SchoolManagementSystem.Core.Entities.SchoolEntities;
using SchoolManagementSystem.Core.ViewModels;
using SchoolManagementSystem.Core.ViewModels.Responses;
using SchoolManagementSystem.Infrastructure.Database;
using SchoolManagementSystem.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Application.Services
{
    public class AuthService:IAuthService
    {
        #region Properties
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly IMapper _mapper;
        private readonly ITokenService _tokenService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly SchoolAppDbContext _context;
        #endregion

        #region Constructor
        public AuthService(SignInManager<AppUser> signInManager, 
            UserManager<AppUser> userManager,
            IMapper mapper, 
            ITokenService tokenService, 
            IUnitOfWork unitOfWork, 
            RoleManager<AppRole> roleManager,
            SchoolAppDbContext context)
        {
            this._signInManager = signInManager;
            this._userManager = userManager;
            this._mapper = mapper;
            this._tokenService = tokenService;
            this._unitOfWork = unitOfWork;
            this._roleManager = roleManager;
            this._context = context;
        }
        #endregion

        /// <summary>
        /// Service method to login the User.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<ServiceResponse<LoginResponse>> LoginAsync(LoginRequest model)
        {
            ServiceResponse<LoginResponse> response = new ServiceResponse<LoginResponse>();

            if (model == null)
            {
                response.IsSuccess = false;
                response.Message = "Invalid login request.";
                response.StatusCode = 400;
                return response;
            }

            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
            {
                response.IsSuccess = false;
                response.Message = "Invalid username or password.";
                response.StatusCode = 401;
                return response;
            }
            var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, false);
            if (!result.Succeeded)
            {
                response.IsSuccess = false;
                response.Message = "Invalid username or password.";
                response.StatusCode = 401;
                return response;
            }

            // Get School Info
            Guid schoolId = Guid.Empty;
            string schoolName = "";
            schoolId = await _context.Students
                .Where(x => x.UserId == user.Id)
                .Select(x => x.SchoolId)
                .FirstOrDefaultAsync();

            if (schoolId == Guid.Empty)
            {
                schoolId = await _context.Teachers
                    .Where(x => x.UserId == user.Id)
                    .Select(x => x.SchoolId)
                    .FirstOrDefaultAsync();
            }
            if (schoolId == Guid.Empty)
            {
                schoolId = await _context.Staffs
                    .Where(x => x.UserId == user.Id)
                    .Select(x => x.SchoolId)
                    .FirstOrDefaultAsync();
            }
            if (schoolId == Guid.Empty)
            {
                schoolId = await _context.Principals
                    .Where(x => x.UserId == user.Id)
                    .Select(x => x.SchoolId)
                    .FirstOrDefaultAsync();
            }

            // Get School Name
            if (schoolId != Guid.Empty)
            {
                schoolName = await _context.Schools
                    .Where(x => x.SchoolId == schoolId)
                    .Select(x => x.SchoolName)
                    .FirstOrDefaultAsync() ?? "";
            }
               var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "";
            // Generate JWT + Refresh Token
            var accessToken = await _tokenService.GenerateJWTToken(user, schoolId);
            var refreshToken = _tokenService.GenerateRefreshToken();

            using var sha256 = SHA256.Create();
            var refreshTokenHash = sha256.ComputeHash(Encoding.UTF8.GetBytes(refreshToken));
            user.RefreshToken = Convert.ToBase64String(refreshTokenHash);
            user.RefreshTokenExpireTime = DateTime.UtcNow.AddDays(2);
            // Update user with refresh token
            await _userManager.UpdateAsync(user);

            var permissions = await GetPermissions(user.Id);

            // Get School Info (from Student / Teacher / Staff)


            response.IsSuccess = true;
            response.StatusCode = 200;
            response.Message = "Login successful";
            response.Data = new LoginResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                SchoolId = schoolId,
                SchoolName = schoolName,
                Role = role,
                Permissions = permissions,
                User = _mapper.Map<UserViewModel>(user)
            };

            return response;
        }

        /// <summary>
        /// Refresh JWT Token
        /// </summary>
        /// <param name="refreshToken"></param>
        /// <param name="schoolId"></param>
        /// <returns></returns>
        public async Task<ServiceResponse<string>> RefreshTokenAsync(string refreshToken,Guid? schoolId)
        {
            var response = new ServiceResponse<string>();
            // Hash the incoming token and compare it with one that stored in database.
            using var sha256 = SHA256.Create();
            var hashRefreshToken = sha256.ComputeHash(Encoding.UTF8.GetBytes(refreshToken));
            var hashedIncomingToken = Convert.ToBase64String(hashRefreshToken);
            // Find the user based on fresh token.
            var user = await _userManager.Users.FirstOrDefaultAsync(e => e.RefreshToken == hashedIncomingToken);
            if (user == null)
            {
                response.IsSuccess = false;
                response.StatusCode = 403;
                response.Message = "Token has been expired";
                return response;
            }

            if (user.RefreshTokenExpireTime < DateTime.UtcNow)
            {
                response.IsSuccess = false;
                response.StatusCode = 403;
                response.Message = "Token has been expired";
                return response;
            }

            // Generate new access token
            var newAccessToken = await _tokenService.GenerateJWTToken(user, schoolId);

            // update the response.
            response.IsSuccess = true;
            response.StatusCode = 200;
            response.Message = "Token refreshed successfully";
            response.Data = newAccessToken;
            return response;
        }
        public async Task<List<string>> GetPermissions(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return new List<string>();

            var roles = await _userManager.GetRolesAsync(user);

            var roleIds = await _roleManager.Roles
                .Where(r => roles.Contains(r.Name!))
                .Select(r => r.Id)
                .ToListAsync();

            var permissions = await _unitOfWork.Repository<RolePermission>()
                .GetAllAsync();

            return permissions
                .Where(x => roleIds.Contains(x.RoleId))
                .Select(x => x.Permission.Name)
                .Distinct()
                .ToList();
        }
        public async Task LogoutAsync()
        {
           await _signInManager.SignOutAsync();
        }
    }
}
