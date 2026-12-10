using BookNest.Application.Interface.Account;
using BookNest.Application.Interface.User;
using BookNest.Application.Services.Account;
using BookNest.Application.Services.User;
using BookNest.Domain.Common.Config;
using BookNest.Domain.Data;
using BookNest.Domain.Interfaces.Account;
using BookNest.Domain.Interfaces.User;
using BookNest.Infrastructure.CommonService.Dapper;
using BookNest.Infrastructure.CommonService.JwtService;
using BookNest.Infrastructure.Repository.Account;
using BookNest.Infrastructure.Repository.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookNest.Infrastructure.CommonService.RegisterService
{
    public static class RegisterService
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // bind DataConfig from "ConnectionStrings" section
            services.Configure<DataConfig>(configuration.GetSection("ConnectionStrings"));
            services.Configure<JwtConfig>(configuration.GetSection("JwtConfig"));
            services.Configure<GoogleAuthConfig>(configuration.GetSection("ExternalAuth:Google"));
            services.Configure<SmtpSetting>(configuration.GetSection("SMTPSettings"));
            services.AddScoped<DBContext>();
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
            });


            // register repositories (interface, implementation)
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IAccountRepository, AccountRepository>();
            // register application infra services (if any)
            services.AddScoped<IJwtTokenService, JwtTokenService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAccountService, AccountService>();

            return services;
        }
    }
}
