using Azure.Messaging.ServiceBus;
using ChatRepository.Models;
using System.Text.Json;

namespace ChatRepository.Services
{
    public class UsersessionAgent : BackgroundService
    {
        private ServiceBusSessionProcessor _processor;
        private ChatSessionService _sessionService;
        private AgentShiftService _agentService;
        private ILogger<UsersessionAgent> _logger;

        public UsersessionAgent(
            ServiceBusClient client,
            ChatSessionService sessionService,
            AgentShiftService agentService,
            ILogger<UsersessionAgent> logger)
        {
            _sessionService = sessionService;
            _agentService = agentService;
            _logger = logger;

            _processor = client.CreateSessionProcessor("chat-request-queue", new ServiceBusSessionProcessorOptions
            {
                MaxConcurrentSessions = 10,
                AutoCompleteMessages = true
            });
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var agentId = Guid.NewGuid().ToString().Substring(0, 8);
            var agent = new AgentSession
            {
                AgentId = agentId,
                Name = $"Agent-{agentId}",
                ShiftStart = DateTime.UtcNow,
                ShiftEnd = DateTime.UtcNow.AddHours(8)
            };
            _agentService.RegisterAgent(agent);

            _processor.ProcessMessageAsync += HandleMessage;
            _processor.ProcessErrorAsync += HandleError;

            await _processor.StartProcessingAsync(stoppingToken);
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        private async Task HandleMessage(ProcessSessionMessageEventArgs args)
        {
            try
            {
                var body = args.Message.Body.ToString();
                var session = JsonSerializer.Deserialize<ChatSession>(body);

                if (session != null)
                {
                    var agent = _agentService.GetAvailableAgent();
                    if (agent != null)
                    {
                        _sessionService.AssignAgent(session.SessionId, agent.AgentId);
                        _agentService.AddSession(agent.AgentId, session.SessionId);
                        _sessionService.AddMessage(session.SessionId, agent.AgentId, "Agent", "Hi, how can I help?");
                        _logger.LogInformation($"Session {session.SessionId} -> Agent {agent.Name}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error: {ex.Message}");
            }
        }

        private async Task HandleError(ProcessErrorEventArgs args)
        {
            _logger.LogError($"Error: {args.Exception.Message}");
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            await _processor.StopProcessingAsync(cancellationToken);
            await base.StopAsync(cancellationToken);
        }
    }
}
