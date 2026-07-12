using Account.Core.Infra.Data.Base;
using Account.Core.Infra.Interfaces;

namespace Account.Api.Installers
{
    public static class DbConnectionInstaller
    {
        public static IServiceCollection AddConnection<TdbConnection>(this IServiceCollection services, IConfiguration configuration, string connectionStr)
        {
            var connectionString = configuration.GetConnectionString(connectionStr);
            var mySqlConnection = new MySqlDbConnection(connectionString);
            services.AddScoped<IMySqlDbConnection>(provider => mySqlConnection);
            return services;
        }
    }
}