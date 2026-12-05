using SchoolManagementSystem.Core.Entities.SchoolEntities;
using SchoolManagementSystem.Core.ViewModels.Responses;
using SchoolManagementSystem.Core.ViewModels.SchoolVMs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Application.Interfaces
{
    public interface ISchoolService
    {
        Task<ServiceResponse<bool>> RegisterSchool(AddSchoolViewModel model);
        Task<ServiceResponse<School>> ConfirmEmailOtpAsync(string email, string otp);
        Task<ServiceResponse<List<SchoolListViewModel>>> GetSchoolsAsync(SchoolFilterModel filter);
        Task<ServiceResponse<SchoolAdminInvitationResponse>> InviteSchoolAdmin(Guid schoolId, Guid createdById, string tokenHash);
        Task<ServiceResponse<string>> CompletePrincipalRegistration(RegisterPrincipalViewModel model);
    }
}
