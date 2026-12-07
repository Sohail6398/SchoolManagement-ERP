using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SchoolManagementSystem.Application.Interfaces;
using SchoolManagementSystem.Application.Services;
using SchoolManagementSystem.Core.ViewModels;
using SchoolManagementSystem.Core.ViewModels.Responses;
using SchoolManagementSystem.Core.ViewModels.SchoolVMs;
using SchoolManagementSystem.Infrastructure.CommonUtilities;
using SchoolManagementSystem.Infrastructure.Extensions;
using System.Diagnostics.Contracts;
using System.Security.Cryptography;
using System.Text;

namespace SchoolManagementSystem.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolController : ControllerBase
    {
        private readonly ISchoolService _schoolService;
        private readonly IEmailService _emailService;
        private readonly IWebHostEnvironment _env;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;

        public SchoolController(ISchoolService schoolService,
             IEmailService emailService,
                IWebHostEnvironment env,
                ITokenService tokenService,
                IConfiguration configuration)
        {
            this._schoolService = schoolService;
            this._emailService = emailService;
            this._env = env;
            this._tokenService = tokenService;
            this._configuration = configuration;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("RegisterSchool")]
        public async Task<IActionResult> RegisterSchool([FromForm] AddSchoolViewModel model)
        {
            if (ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }
            var result = await _schoolService.RegisterSchool(model);
            if (result.IsSuccess == false)
            {
                return StatusCode(result.StatusCode, result);
            }
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("SendEmailOTP")]
        public async Task<IActionResult> SendOTPEmail(SendOTPRequestVM request)
        {
            try
            {
                var response = new ServiceResponse<bool>();
                if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.SchoolName))
                {
                    response.IsSuccess = false;
                    response.Message = "Invalid Email or School";
                    return BadRequest(response);
                }
                var otp = await _tokenService.CreateOTP(request.Email);
                var templatePath = Path.Combine(_env.WebRootPath, "EmailTemplates", CommonProperties.OTPEmailTemplate);
                var emailBody = EmailTemplateHelper.GetTemplate(templatePath, new Dictionary<string, string>
            {
                { "SchoolName", request.SchoolName },
                { "OTP", otp }
            });
                await _emailService.SendAsync(request.Email, "OTP for School Registration", emailBody);
                // update the response to indicate success
                response.IsSuccess = true;
                response.Message = "Email has sent to your registered email. OTP is valid for 10 minutes";
                return Ok(response);
            }
            catch (Exception ex)
            {
                var response = new ServiceResponse<bool>
                {
                    IsSuccess = false,
                    Message = $"An error occurred while sending the OTP email: {ex.Message}",
                    StatusCode = 500
                };
                return StatusCode(500, response);
            }
        }

        // Method to confirm the otp.
        [AllowAnonymous]
        [HttpPost]
        [Route("ConfirmOTP")]
        public async Task<IActionResult> ConfirmEmailOTP(ConfirmEmailRequestVM request)
        {
            var result = await _schoolService.ConfirmEmailOtpAsync(request.Email, request.OTP);
            if (result.IsSuccess)
            {
                var templatePath = Path.Combine(_env.WebRootPath, "EmailTemplates", CommonProperties.SchoolRegistrationEmailTemplate);
                var body = EmailTemplateHelper.GetTemplate(templatePath,
                                                            new Dictionary<string, string>
                                                            {
                                                            { "SchoolName", result.Data!.SchoolName },
                                                            { "AdminEmail", result.Data!.Email },
                                                            { "Phone", result.Data!.PhoneNumber },
                                                            { "Address", result.Data!.AddressLine1 },
                                                            { "Year", DateTime.UtcNow.Year.ToString() }
                                                            });
                await _emailService.SendAsync(result.Data!.Email, "School Registration Successful", body);
                return Ok(result);
            }
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        [Route("GetAllSchools")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> GetSchools([FromBody] SchoolFilterModel filter)
        {
            var result = await _schoolService.GetSchoolsAsync(filter);
            if (result.IsSuccess)
            {
                return Ok(result);
            }
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        [Route("{schoolId}/InviteAdmin")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> InviteSchoolAdmin(Guid schoolId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // 1. Grab User ID from the extension method setup previously
            var claimUserId = User.GetUserId();
            if (string.IsNullOrEmpty(claimUserId) || !Guid.TryParse(claimUserId, out Guid userId))
            {
                return Unauthorized(new ServiceResponse<string> { IsSuccess = false, Message = "Invalid user token identity." });
            }

            // 2. Generate and Hash the Token using Native System.Security.Cryptography
            var token = Guid.NewGuid().ToString();
            string tokenHash;
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(token));
                tokenHash = Convert.ToHexString(bytes).ToLower();
            }

            // 3. Trigger Service Layer to save the logic securely
            var result = await _schoolService.InviteSchoolAdmin(schoolId, userId, tokenHash);
            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            // 4. Construct domain name and link safely at Controller level
            var domainName = _configuration["APP_DOMAIN"] ?? _configuration["AppSettings:DomainName"];
            var invitationLink = $"{domainName!.TrimEnd('/')}/invite?token={token}";
            var schoolName = result.Data; // The service returned the school name in response.Data

            try
            {
                // 5. Handle environment template reading exclusively in Controller
                var templatePath = Path.Combine(_env.WebRootPath, "EmailTemplates", "SchoolAdminInvitationTemplate.html");
                var emailBody = EmailTemplateHelper.GetTemplate(templatePath, new Dictionary<string, string>
                {
                    { "SchoolName", result.Data!.SchoolName },
                    { "InvitationLink", invitationLink },
                    { "Year", DateTime.UtcNow.Year.ToString() }
                });

                // 6. Send the compiled email via the controller's injected service
                await _emailService.SendAsync(result.Data!.Email, $"Invitation to join {result.Data!.SchoolName} as Admin", emailBody);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ServiceResponse<string>
                {
                    IsSuccess = false,
                    Message = $"Invitation saved but email failed to send: {ex.Message}"
                });
            }

            return Ok(new ServiceResponse<string>
            {
                IsSuccess = true,
                StatusCode = 200,
                Message = "Invitation sent successfully.",
                Data = invitationLink // Returned for testing purposes
            });
        }

        [HttpPost]
        [Route("register-admin")]
        [AllowAnonymous] 
        public async Task<IActionResult> RegisterAdmin([FromBody] RegisterPrincipalViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var result = await _schoolService.CompletePrincipalRegistration(model);
                if (!result.IsSuccess)
                {
                    return StatusCode(result.StatusCode, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                // Safety boundary logging handling exception states
                return StatusCode(500, new ServiceResponse<string>
                {
                    IsSuccess = false,
                    StatusCode = 500,
                    Message = $"An error occurred during account setup validation pipelines: {ex.Message}"
                });
            }
        }

        [HttpPost]
        [Route("GetSchoolById")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> GetSchoolById(Guid schoolId)
        {
            var result = await _schoolService.GetSchoolByIdAsync(schoolId);
            if (result.IsSuccess)
            {
                return Ok(result);
            }
            return StatusCode(result.StatusCode, result);
        }
    }
}
