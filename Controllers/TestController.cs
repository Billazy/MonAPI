using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace MonAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class TestController : ControllerBase
    {
        [HttpGet("protected")]
        public IActionResult Protected()
        {
            return Ok(new
            {
                Message = "Accès autorisé !",
                Username = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            });
        }
    }
}