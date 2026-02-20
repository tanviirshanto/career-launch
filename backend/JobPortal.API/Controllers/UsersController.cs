using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using JobPortal.Application.DTOs.User;
using JobPortal.Application.Interfaces;

namespace JobPortal.API.Controllers
{
    [Route("api/users")]
    [ApiController]
    [Authorize(Roles = "USER")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = GetUserId();
            if (userId == Guid.Empty) return Unauthorized();

            var user = await _userService.GetUserProfileAsync(userId);
            if (user == null) return NotFound(new { success = false, message = "User not found" });

            return Ok(new { success = true, data = user });
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserDto dto)
        {
            var userId = GetUserId();
            if (userId == Guid.Empty) return Unauthorized();

            var updatedUser = await _userService.UpdateUserProfileAsync(userId, dto);
            if (updatedUser == null) return NotFound(new { success = false, message = "User not found" });

            return Ok(new { success = true, data = updatedUser });
        }

        [HttpPost("resume")]
        [HttpPost("upload-resume")]
        public async Task<IActionResult> UploadResume([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { success = false, message = "Please upload a file" });

            var userId = GetUserId();
            if (userId == Guid.Empty) return Unauthorized();

            try
            {
                var user = await _userService.UploadResumeAsync(userId, file);
                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        resumeUrl = user.ResumeUrl,
                        resumeOriginalName = user.ResumeOriginalName,
                        resumeSize = user.ResumeSize,
                        resumeUploadDate = user.ResumeUploadDate
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost("profile-picture")]
        [HttpPost("upload-profile-picture")]
        public async Task<IActionResult> UploadProfilePicture([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { success = false, message = "Please upload a file" });

            var userId = GetUserId();
            if (userId == Guid.Empty) return Unauthorized();

            try
            {
                var user = await _userService.UploadProfilePictureAsync(userId, file);
                return Ok(new { success = true, message = "Profile picture uploaded successfully", data = user });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetUserById(Guid id)
        {
             var user = await _userService.GetUserByIdAsync(id);
             if (user == null) return NotFound(new { success = false, message = "User not found" });
             
             return Ok(new { success = true, data = user });
        }

        private Guid GetUserId()
        {
            var idClaim = User.FindFirst("id");
            if (idClaim == null) return Guid.Empty;
            return Guid.Parse(idClaim.Value);
        }
    }
}
