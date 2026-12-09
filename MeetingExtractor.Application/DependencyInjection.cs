using MeetingExtractor.Application.Meetings;
using Microsoft.Extensions.DependencyInjection;

namespace MeetingExtractor.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IMeetingService, MeetingService>();
            services.AddScoped<IMeetingProcessingService, MeetingProcessingService>();

            return services;
        }
    }
}
