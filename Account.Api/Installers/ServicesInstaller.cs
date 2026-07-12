using Account.Core.Application.DTOs;
using Account.Core.Application.Interfaces;
using Account.Core.Application.Services;
using Account.Core.Application.Validators;
using FluentValidation;

namespace Account.Api.Installers
{
    public static class ServicesInstaller
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IValidator<LoginRequest>, LoginRequestValidator>();
            return services;
        }
    }
}