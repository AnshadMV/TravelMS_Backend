namespace TravelMS.WebAPI.Extensions
{
    using TravelMS.Application.CoreService.Interfaces.IRepositories;
    using TravelMS.Application.CoreService.Interfaces.IServices;
    using TravelMS.Application.CoreService.Services;
    using CoreService.Infrastructure.Cache;
    using TravelMS.Infrastructure.CoreService.Dapper;
    using TravelMS.Infrastructure.CoreService.Repositories;
    using TravelMS.Infrastructure.CoreService.Email;
    using TravelMS.Infrastructure.CoreService.Service;

    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<DapperContext>();
            services.AddHttpContextAccessor();   //IP/Device capturing

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<ITenantRepository, TenantRepository>();
            services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
            services.AddScoped<IStaffRepository, StaffRepository>();
            services.AddScoped<IPlatformUserRepository, PlatformUserRepository>();
            services.AddScoped<IPermissionRepository, PermissionRepository>();
            services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
            services.AddScoped<IDefaultRolePermissionRepository, DefaultRolePermissionRepository>();
            services.AddScoped<IAuditRepository, AuditRepository>();

            services.AddScoped<IAuthService, AutheService>();
            services.AddScoped<ITenantService, TenantService>();
            services.AddScoped<ISubscriptionService, SubscriptionService>();
            services.AddScoped<IStaffService, StaffService>();
            services.AddScoped<IPlatformUserService, PlatformUserService>();
            services.AddScoped<IPermissionService, PermissionService>();
            services.AddScoped<IRolePermissionService, RolePermissionService>();
            services.AddScoped<IDefaultRolePermissionService, DefaultRolePermissionService>();
            services.AddScoped<IAuditService, AuditService>();

            services.AddCors(opt =>opt.AddPolicy("ServiceCors", policy =>policy.WithOrigins(
                "http://localhost:3000",
                "https://localhost:7144",
                "http://localhost:5000",
                "http://localhost:5001",
                "http://localhost:5002",
                "https://localhost:7050",
                "https://localhost:7068",
                "https://localhost:4200",
                "http://localhost:4200"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()));


            // OTP + Email related services 
            services.AddScoped<IOtpRepository, OtpRepository>();
            services.AddScoped<IOtpService, OtpService>();
            services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
            services.AddScoped<IEmailService, SmtpEmailService>();

            ////API Gateway Health Check
            //services.AddHealthChecks().AddCheck<SqlConnectionHealthCheck>("SqlDatabase",failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Unhealthy,tags: ["database"]);
            //services.AddSingleton<SqlConnectionHealthCheck>();


            //Redis
            services.AddScoped<IRedisCacheService, RedisCacheService>();


            //Google Auth
            services.Configure<OAuthSettings>(configuration.GetSection("OAuth"));              
            services.AddHttpClient<IGoogleAuthProvider, GoogleAuthProvider>(); 
            services.AddScoped<IOAuthService, OAuthService>();  


            return services;
        }
    }
}