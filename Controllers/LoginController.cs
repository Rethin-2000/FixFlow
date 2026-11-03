using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Serialization;
using FixFlowApi.DTOs;
using FixFlowApi.Data;
using FixFlowApi.Security;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

namespace FixFlowApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {

        private readonly LoginData _loginData;

        public LoginController(LoginData loginData)
        {
            _loginData = loginData;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.EmployeeId) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Employee ID and password are required."
                });
            }

            var user = _loginData.Login(request.EmployeeId);

            if (user == null ||
                string.IsNullOrWhiteSpace(user.PasswordHash) ||
                !PasswordHasher.VerifyPassword(
                    request.Password,
                    user.PasswordHash))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid Employee ID or password."
                });
            }

            // Create the user's identity.
            var claims = new List<Claim>
    {
        new Claim(
            ClaimTypes.NameIdentifier,
            user.UserId.ToString()),

        new Claim(
            ClaimTypes.Name,
            user.FullName),

        new Claim(
            ClaimTypes.Role,
            user.Role),

        new Claim(
            "EmployeeId",
            user.EmployeeId),

        new Claim(
            "FirstLogin",
            user.FirstLogin.ToString())
    };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            // Issue the authentication cookie.
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return Ok(new
            {
                success = true,
                message = "Login successful.",
                role = user.Role,
                firstLogin = user.FirstLogin
            });
        }


        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(
            [FromBody] ChangePasswordRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.CurrentPassword) ||
                string.IsNullOrWhiteSpace(request.NewPassword))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Both passwords are required."
                });
            }

            if (request.NewPassword.Length < 8)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "New password must contain at least 8 characters."
                });
            }

            // Get the logged-in user's ID from the authentication cookie.
            string userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int userId))
            {
                return Unauthorized();
            }

            // Retrieve the logged-in user's account.
            var user = _loginData.GetUserById(userId);

            if (user == null)
            {
                return Unauthorized();
            }

            // Verify the current password.
            if (!PasswordHasher.VerifyPassword(
                request.CurrentPassword,
                user.PasswordHash))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Current password is incorrect."
                });
            }

            // Generate the new password hash.
            string newPasswordHash =
                PasswordHasher.HashPassword(request.NewPassword);

            // Update the database.
            bool updated = _loginData.ChangePassword(
                userId,
                newPasswordHash);

            var claims = new List<Claim>
{
    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
    new Claim(ClaimTypes.Name, user.FullName),
    new Claim(ClaimTypes.Role, user.Role),
    new Claim("EmployeeId", user.EmployeeId),
    new Claim("FirstLogin", "False")
};

            var identity = new ClaimsIdentity(claims,CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,principal);

            if (!updated)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Unable to change password."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Password changed successfully."
            });
        }


    }
}
