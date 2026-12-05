
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Application.Interfaces;
using SchoolManagementSystem.Core.ViewModels;
using SchoolManagementSystem.Infrastructure.CommonUtilities;

namespace SchoolManagementSystem.API.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("LoginUser")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            try
            {
                var result = await _authService.LoginAsync(request);
                if (result.IsSuccess)
                {
                    HttpContext.Session.SetString(CommonProperties.UserId, result.Data!.User.Id);
                    HttpContext.Session.SetString(CommonProperties.UserName, result.Data.User.UserName);
                    HttpContext.Session.SetString(CommonProperties.Role, result.Data.Role);
                    HttpContext.Session.SetString(CommonProperties.SchoolId, result.Data.SchoolId.ToString());
                    HttpContext.Session.SetString(CommonProperties.SchoolName, result.Data.SchoolName);
                    return Ok(result);
                }
                else
                {
                    return StatusCode(result.StatusCode, result);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("RefreshToken")]
        public async Task<IActionResult> RefreshToken(string refreshToken)
        {
            try
            {
                string SchoolId = HttpContext.Session.GetString(CommonProperties.SchoolId) ?? "";
                var result = await _authService.RefreshTokenAsync(refreshToken, Guid.Parse(SchoolId));
                if (result.IsSuccess)
                {
                    return Ok(result);
                }
                else
                {
                    return StatusCode(result.StatusCode, result);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [HttpGet]
        [Route("Signout")]
        public async Task<IActionResult> Logout()
        {
            try
            {
                // Clear all session values
                HttpContext.Session.Remove(CommonProperties.UserId);
                HttpContext.Session.Remove(CommonProperties.UserName);
                HttpContext.Session.Remove(CommonProperties.Role);
                HttpContext.Session.Remove(CommonProperties.SchoolId);
                HttpContext.Session.Remove(CommonProperties.SchoolName);

                HttpContext.Session.Clear();
                await _authService.LogoutAsync();

                // Return success response
                return Ok(new { IsSuccess = true, Message = "User logged out successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = "Logout failed.", Error = ex.Message });
            }
        }
    }
}
