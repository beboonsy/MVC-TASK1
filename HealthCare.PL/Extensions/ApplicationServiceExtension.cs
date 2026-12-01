using HealthCare.BLL.Implementations;
using HealthCare.BLL.Services;
using HealthCare.DAL.Data.Interceptors;
using System.Reflection;

namespace HealthCare.PL.Extensions
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddControllersWithViews();

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
                       .AddInterceptors(
                           new CreatedAtInterceptor(),
                           new ModifiedAtInterceptor(),
                           new SoftDeleteInterceptor());
            });

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IDoctorService, DoctorService>();
            services.AddScoped<IPatientService, PatientService>();
            services.AddScoped<IAppointmentService, AppointmentService>();

            services.AddAutoMapper(config =>
                config.AddMaps(Assembly.GetExecutingAssembly()));

            return services;
        }
    }
}
