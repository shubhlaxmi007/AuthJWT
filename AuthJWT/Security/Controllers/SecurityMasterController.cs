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
        public async Task<string> login(AddSecurityUserMaster user)
        {
            string Authorize = await _security.Login(user);
            return Authorize.ToString();
        }
    }
}