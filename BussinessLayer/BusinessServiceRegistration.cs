using BusinessLayer.Abstract;
using BusinessLayer.Concrete;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessLayer
{
    public static class BusinessServiceRegistration
    {
        /// <summary>Tüm iş katmanı servislerini DI konteynerine kaydeder.</summary>
        public static IServiceCollection AddBusinessLayer(this IServiceCollection services)
        {
            services.AddScoped<IAboutService, AboutManager>();
            services.AddScoped<IContactService, ContactManager>();
            services.AddScoped<IExperienceService, ExperienceManager>();
            services.AddScoped<IFeatureService, FeatureManager>();
            services.AddScoped<IMessageService, MessageManager>();
            services.AddScoped<IPortfolioService, PortfolioManager>();
            services.AddScoped<IPortfolioImageService, PortfolioImageManager>();
            services.AddScoped<IServiceService, ServiceManager>();
            services.AddScoped<ISkillService, SkillManager>();
            services.AddScoped<ISocialMediaService, SocialMediaManager>();
            services.AddScoped<ITestimonialService, TestimonialManager>();
            services.AddScoped<IEducationService, EducationManager>();
            services.AddScoped<ICertificateService, CertificateManager>();
            services.AddScoped<ISiteSettingService, SiteSettingManager>();

            return services;
        }
    }
}
