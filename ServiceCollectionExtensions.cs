using Elele.Hrm.Application.Interfaces;
/*using Elele.Hrm.Application.Services;
using Elele.Hrm.Domain.Entities;
//using Elele.Hrm.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<ILeaveRequestService, LeaveRequestService>();
        return services;
    }

    public static IServiceCollection AddCommonInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<EleleHrmDbContext>(options =>
            options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

        services.AddIdentity<ApplicationUser, IdentityRole>()
            .AddEntityFrameworkStores<EleleHrmDbContext>()
            .AddDefaultTokenProviders();

        return services;
    }
}
*/