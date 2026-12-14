
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MonAPI.Data;
using MonAPI.Models;
using MonAPI.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace MonAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly JwtService _jwtService;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            JwtService jwtService)
        {
            _userManager = userManager;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _userManager.FindByNameAsync(request.Username);

            if (user == null ||
                !await _userManager.CheckPasswordAsync(user, request.Password))
                return Unauthorized();

            if (!_jwtService.IsValidAudience(request.Audience))
                return BadRequest("Invalid audience");

            var userClaims = await _userManager.GetClaimsAsync(user);

            var token = _jwtService.GenerateToken(
                user.UserName!,
                request.Audience,
                userClaims.ToList());

            var refreshToken = _jwtService.GenerateRefreshToken();

            await _jwtService.SaveRefreshToken(user.UserName!, refreshToken);

            return Ok(new { Token = token, RefreshToken = refreshToken });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
        {
            var user = await _userManager.FindByNameAsync(request.Username);

            if (user == null ||
                !await _jwtService.IsValidRefreshToken(
                    user.UserName!,
                    request.RefreshToken))
                return Unauthorized();

            if (!_jwtService.IsValidAudience(request.Audience))
                return BadRequest("Invalid audience");

            var userClaims = await _userManager.GetClaimsAsync(user);

            var token = _jwtService.GenerateToken(
                user.UserName!,
                request.Audience,
                userClaims.ToList());

            var refreshToken = _jwtService.GenerateRefreshToken();

            await _jwtService.RevokeRefreshToken(request.RefreshToken);

            await _jwtService.SaveRefreshToken(user.UserName!, refreshToken);

            return Ok(new { Token = token, RefreshToken = refreshToken });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var user = new ApplicationUser
            {
                UserName = request.Username
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            result = await _userManager.AddClaimsAsync(user,
                new List<Claim>
                {
                    new Claim(
                        JwtRegisteredClaimNames.Name,
                        request.DisplayName)
                });

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok();
        }

        public record RegisterRequest(
            string Username,
            string Password,
            string DisplayName
        );
    }
}
