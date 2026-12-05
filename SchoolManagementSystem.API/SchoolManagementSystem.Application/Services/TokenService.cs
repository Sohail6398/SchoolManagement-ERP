using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SchoolManagementSystem.Application.Interfaces;
using SchoolManagementSystem.Core.ApplicationUser;
using SchoolManagementSystem.Core.Entities.SchoolEntities;
using SchoolManagementSystem.Core.ViewModels;
using SchoolManagementSystem.Infrastructure.CommonUtilities;
using SchoolManagementSystem.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Application.Services
{
    public class TokenService : ITokenService
    {
        #region Properties
        private readonly SymmetricSecurityKey symmetricSecurityKey;
        private readonly UserManager<AppUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly string? validIssuer;
        private readonly string? validAudience;
        private readonly double expires;
        #endregion

        #region Constructor
        public TokenService(UserManager<AppUser> userManager,IConfiguration configuration, IUnitOfWork unitOfWork)
        {
            this._userManager = userManager;
            this._unitOfWork = unitOfWork;
            var jwtSettings = configuration.GetSection("JwtSettings").Get<JwtSettings>();
            if(jwtSettings == null || string.IsNullOrEmpty(jwtSettings.Key))
            {
                throw new ArgumentNullException("JwtSettings section is missing in configuration.");
            }
            else
            {
                this.symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key));
                this.validAudience = jwtSettings.ValidAudience;
                this.validIssuer = jwtSettings.ValidIssuer;
                this.expires = jwtSettings.Expires;
            }
        }
        #endregion

        public async Task<string> GenerateJWTToken(AppUser user, Guid? schoolId)
        {
            var claims = await GetClaims(user,schoolId);
            var credentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);
            var jwtToken = new JwtSecurityToken
            (
                issuer:validIssuer,
                audience:validAudience,
                claims:claims,
                expires: DateTime.UtcNow.AddMinutes(expires),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(jwtToken);
        }

        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            var refreshToken = Convert.ToBase64String(randomNumber);
            return refreshToken;
        }

        private async Task<List<Claim>> GetClaims(AppUser user, Guid? schoolId)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id),
                new Claim(ClaimTypes.Name, user.UserName!),
                new Claim(ClaimTypes.Email,user.Email!),
                new Claim(CommonProperties.Gender,user.Gender),
                new Claim(CommonProperties.SchoolId, schoolId.ToString()!)

            };
            var roles = await _userManager.GetRolesAsync(user);

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            return claims;
        }
        public async Task<string> CreateOTP(string email)
        {
            // Generate OTP
            var otp = new Random().Next(100000, 999999).ToString();
            var verification = new EmailVerification
            {
                Email = email,
                OTP = otp,
                Expiry = DateTime.UtcNow.AddMinutes(10),
                CreatedAt = DateTime.UtcNow,
            };

            await _unitOfWork.Repository<EmailVerification>().AddAsync(verification);
            await _unitOfWork.SaveChangesAsync();
            return otp;
        }
    }
}
