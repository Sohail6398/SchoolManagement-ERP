using SchoolManagementSystem.Core.ApplicationUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Application.Interfaces
{
    public interface ITokenService
    {
        Task<string> GenerateJWTToken(AppUser user, Guid? schoolId);
        string GenerateRefreshToken();
        Task<string> CreateOTP(string email);
    }
}
