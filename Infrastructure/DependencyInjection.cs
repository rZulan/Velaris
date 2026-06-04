using Application.Common.Interfaces;
using Application.Features.Records.DTOs;
using Infrastructure.Data;
using Infrastructure.Exports;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(config.GetConnectionString("Velaris")));
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IPermissionRepository, PermissionRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ICutOffRepository, CutOffRepository>();
            services.AddScoped<IRecordListRepository, RecordListRepository>();
            services.AddScoped<IRecordRepository, RecordRepository>();
            services.AddScoped<IDeductionRepository, DeductionRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ISedarApiRepository, SedarApiRepository>();
            services.AddScoped<IPendingAccountRepository, PendingAccountRepository>();
            services.AddScoped<IHistoryRepository, HistoryRepository>();

            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IUserService, UserService>();

            services.AddHttpClient<ISedarApiService, SedarApiService>(client =>
            {
                client.BaseAddress = new Uri("http://10.10.13.9:8001/api/");
                client.DefaultRequestHeaders.Add("API-KEY", config["SedarApi:ApiKey"]);
            });

            services.AddScoped<IRecordExporter<ExportRecordDTO>, RecordExporter>();

            return services;
        }
    }
}
