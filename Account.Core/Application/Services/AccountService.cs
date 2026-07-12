using Account.Core.Application.DTOs;
using Account.Core.Application.Interfaces;
using Account.Core.Infra.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace Account.Core.Application.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IConfiguration _configuration;
        public AccountService(IAccountRepository accountRepository, IConfiguration configuration)
        {
            _accountRepository = accountRepository;
            _configuration = configuration;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var account = await _accountRepository.GetByEmailAsync(request.Email);

            if (account == null)
                return null;

            if (!account.IsActive)
            {
                return null;
            }

            var validPassword = BCrypt.Net.BCrypt.Verify(request.Password, account.PasswordHash);
            if (!validPassword)
                return null;

            var secretKey = _configuration["Jwt:SecretKey"];
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim("sub", account.Id.ToString()),
                new Claim("name", account.UserName),
                new Claim("email", account.Email),
                new Claim("role", account.Role.ToString())
            };

            var expiration = DateTime.UtcNow.AddHours(1);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: expiration,
                signingCredentials: credentials
            );
            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return new LoginResponse
            {
                AccessToken = tokenString,
                TokenType = "Bearer",
                ExpiresIn = 3600
            };

        }
    }
}
