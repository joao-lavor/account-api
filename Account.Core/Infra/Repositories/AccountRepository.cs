using Account.Core.Entities;
using Account.Core.Infra.Interfaces;

namespace Account.Core.Infra.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly IMySqlDbConnection _connection;
        private string _table = "accounts";

        public AccountRepository(IMySqlDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<AccountEntity?> GetByEmailAsync(string email)
        {
            var _sqlQuery = $@"select * from {_table} where email = @email";
            var _param = new { email };
            var _result = await _connection.QueryFirstOrDefaultAsync<AccountEntity>(_sqlQuery, _param);
            return _result;
        }
    }
}
