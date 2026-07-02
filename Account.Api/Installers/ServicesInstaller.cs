using Account.Core.Application.Interfaces;
using Account.Core.Application.Services;

namespace Account.Api.Installers
{
    public static class ServicesInstaller
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IAccountService, AccountService>();
            return services;
        }
    }
}