using Backend.DTOs;
using Backend.Repositories.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Server.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserController(IUserInterface account) : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync(RegisterDto user)
        {
            var result = await account.RegisterAsync(user);
            return Ok(result);
        }
        [AllowAnonymous]

        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync(LoginDto user)
        {
            var result = await account.LoginAsync(user);
            return Ok(result);
        }
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrenctUser()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized(new { Message = "User is not authenticated." });
            }

            var UserId = Guid.Parse(userIdClaim);
            var result = await account.GetCurrentUserAsync(UserId);
            return Ok(result);
        }
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingUsers()
        {
            var users = await account.GetPendingUsersAsync();
            return Ok(users);
        }

        [HttpPost("approve/{userId}")]
        public async Task<IActionResult> ApproveUser(Guid userId)
        {
            var result = await account.ApproveUserAsync(userId);
            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
        [Authorize(Roles ="Admin")]
        
        [HttpDelete("{userId}")]
        public async Task<IActionResult> Delete(Guid userId)
        {
            var result = await account.DeleteUserAsync(userId);

            return Ok(result);
        }


    }
}
