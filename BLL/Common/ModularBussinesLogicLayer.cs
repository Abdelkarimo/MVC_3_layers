
namespace BLL.Common
{
    public static class ModularBussinesLogicLayer
    {
        public static IServiceCollection AddBuissinesInBLL(this IServiceCollection services)
        {
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddAutoMapper(x => x.AddProfile(new DomainProfile()));
            return services;
        }
    }
}
