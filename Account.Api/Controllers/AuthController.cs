using Account.Core.Application.DTOs;
using Account.Core.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Account.Api.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly IValidator<LoginRequest> _validator;

        public AuthController(IAccountService accountService, IValidator<LoginRequest> validator)
        {
            _accountService = accountService;
            _validator = validator;
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginRequest request)
        {
           /* var validation = await _validator.ValidateAsync(request);
            if (!validation.IsValid)
                return BadRequest(validation.Errors.Select(x => x.ErrorMessage));
           */


            var _result = await _accountService.LoginAsync(request);

            if (_result == null)
                return Unauthorized();

            return Ok(_result);
        }
    }
}