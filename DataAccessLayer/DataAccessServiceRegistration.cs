using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccessLayer
{
    public static class DataAccessServiceRegistration
    {
        /// <summary>DbContext ve tüm DAL sınıflarını DI konteynerine kaydeder.</summary>
        public static IServiceCollection AddDataAccessLayer(this IServiceCollection services, string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "'ConnectionStrings:DefaultConnection' bulunamadı. Development için appsettings.Development.json, " +
                    "Production için ortam değişkeni (ConnectionStrings__DefaultConnection) tanımlayın.");
            }

            services.AddDbContext<Context>(options =>
                options.UseSqlServer(connectionString, sql =>
                {
                    sql.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(10), errorNumbersToAdd: null);
                    sql.MigrationsAssembly(typeof(Context).Assembly.GetName().Name);
                }));

            services.AddScoped<IAboutDal, EfAboutDal>();
            services.AddScoped<IContactDal, EfContactDal>();
            services.AddScoped<IExperienceDal, EfExperienceDal>();
            services.AddScoped<IFeatureDal, EfFeatureDal>();
            services.AddScoped<IMessageDal, EfMessageDal>();
            services.AddScoped<IPortfolioDal, EfPortfolioDal>();
            services.AddScoped<IPortfolioImageDal, EfPortfolioImageDal>();
            services.AddScoped<IServiceDal, EfServiceDal>();
            services.AddScoped<ISkillDal, EfSkillDal>();
            services.AddScoped<ISocialMediaDal, EfSocialMediaDal>();
            services.AddScoped<ITestimonialDal, EfTestimonialDal>();
            services.AddScoped<IEducationDal, EfEducationDal>();
            services.AddScoped<ICertificateDal, EfCertificateDal>();
            services.AddScoped<ISiteSettingDal, EfSiteSettingDal>();

            return services;
        }
    }
}
