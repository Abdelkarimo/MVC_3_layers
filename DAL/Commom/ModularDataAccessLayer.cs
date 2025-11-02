
namespace DAL.Commom
{
    public static class ModularDataAccessLayer
    {
        public static IServiceCollection AddBuissinesInDAL(this IServiceCollection services)
        {
            services.AddScoped<IEmployeeRepo, EmployeeRepo>();
            services.AddScoped<IDepartmentRepo, DepartmentRepo>();
            return services;
        }
    }
}
