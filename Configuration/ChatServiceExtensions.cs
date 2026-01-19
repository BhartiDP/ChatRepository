using Azure.Messaging.ServiceBus;
using ChatRepository.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ChatRepository.Configuration
{
    public static class ChatServiceExtensions
    {
        public static IServiceCollection AddChatServices(this IServiceCollection services, ServiceBusClient client)
        {
            services.AddSingleton(client);
            services.AddSingleton<ChatSessionService>();
            services.AddSingleton<AgentShiftService>();
            services.AddSingleton<ChatMonitorService>();
            services.AddHostedService<UsersessionAgent>();
            return services;
        }
    }
}
