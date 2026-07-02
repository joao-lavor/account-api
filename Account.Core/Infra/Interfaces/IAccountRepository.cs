using Account.Core.Entities;

namespace Account.Core.Infra.Interfaces
{
    public interface IAccountRepository
    {
        Task<AccountEntity?> GetByEmailAsync(string email);
    }
}
