using Account.Core.Application.DTOs;
using Account.Core.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Account.Api.Controllers
{
    [Route("v1/[Controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AuthController(IAccountService accountService) 
        { 
            _accountService = accountService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginRequest request)
        {
            var _result = await _accountService.LoginAsync(request);

            if (_result == null)
                return Unauthorized();

            return Ok(_result);
        }
    }
}
