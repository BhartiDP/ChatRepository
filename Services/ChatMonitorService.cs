using ChatRepository.Models;

namespace ChatRepository.Services
{
    public class ChatMonitorService
    {
        private ChatSessionService _sessionService;
        private ILogger<ChatMonitorService> _logger;

        public ChatMonitorService(ChatSessionService sessionService, ILogger<ChatMonitorService> logger)
        {
            _sessionService = sessionService;
            _logger = logger;
        }

        public async Task MonitorSessionsAsync(CancellationToken cancellation)
        {
            while (!cancellation.IsCancellationRequested)
            {
                try
                {
                    // Check sessions for inactivity
                    _logger.LogInformation("Checking sessions for inactivity...");
                    await Task.Delay(5000, cancellation);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }
}
