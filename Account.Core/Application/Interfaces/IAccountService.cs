using Account.Core.Application.DTOs;

namespace Account.Core.Application.Interfaces
{
    public interface IAccountService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
    }
}
