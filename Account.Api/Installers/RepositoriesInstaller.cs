using Account.Core.Infra.Interfaces;
using Account.Core.Infra.Repositories;

namespace Account.Api.Installers
{
    public static class RepositoriesInstaller
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddConnection<IMySqlDbConnection>(configuration, "minhaConexao");
            services.AddScoped<IAccountRepository, AccountRepository>();
            return services;
        }
    }
}