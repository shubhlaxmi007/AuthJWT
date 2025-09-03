using AuthJWT.DTO.Security;
using AuthJWT.Security.DTO;
using AuthJWT.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthJWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SecurityMasterController : Controller
    {
        private readonly ISecUserService _security;
        public SecurityMasterController(ISecUserService security)
        {
            _security = security;
        }
        [HttpPost("registration")]
        public async Task<ActionResult<bool>> register(AddUserDTO user)
        {
            try
            {
                if (user == null)
                    return BadRequest();

                bool isSuccess = await _security.AddUser(user);
                
                return Ok(isSuccess);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError
                    );
            }
        }

        [HttpPost("login")]
        public async Task<TokenResponseDto?> login(AddSecurityUserMaster user)
        {
            TokenResponseDto Authorize = await _security.Login(user);
            return Authorize;
        }

        [HttpPost("refresh-token")]
        public async Task<ActionResult<TokenResponseDto>> RefreshToken(RefreshTokenRequestDto request)
        {
            var result = await _security.RefreshTokensAsync(request);
            if (result is null || result.AccessToken is null || result.RefreshToken is null)
                return Unauthorized("Invalid refresh token.");

            return Ok(result);
        }

        [Authorize]
        [HttpGet]
        public IActionResult AuthenticatedOnlyEndpoint()
        {
            return Ok("You are authenticated!");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin-only")]
        public IActionResult AdminOnlyEndpoint()
        {
            return Ok("You are and admin!");
        }
    }
}