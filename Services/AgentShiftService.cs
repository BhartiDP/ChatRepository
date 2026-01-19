using ChatRepository.Models;

namespace ChatRepository.Services
{
    public class AgentShiftService
    {
        private Dictionary<string, AgentSession> _agents = new();
        private ILogger<AgentShiftService> _logger;

        public AgentShiftService(ILogger<AgentShiftService> logger)
        {
            _logger = logger;
        }

        public void RegisterAgent(AgentSession agent)
        {
            _agents[agent.AgentId] = agent;
            _logger.LogInformation($"Agent {agent.Name} registered for shift {agent.ShiftStart} to {agent.ShiftEnd}");
        }

        public AgentSession GetAvailableAgent()
        {
            var agent = _agents.Values
                .Where(a => a.IsOnShift())
                .OrderBy(a => a.ActiveSessions)
                .FirstOrDefault();

            if (agent != null)
                _logger.LogInformation($"Assigned to agent {agent.AgentId}");
            else
                _logger.LogWarning("No available agents");

            return agent;
        }

        public AgentSession GetAgent(string agentId)
        {
            _agents.TryGetValue(agentId, out var agent);
            return agent;
        }

        public List<AgentSession> GetOnShiftAgents()
        {
            return _agents.Values.Where(a => a.IsOnShift()).ToList();
        }

        public void AddSession(string agentId, string sessionId)
        {
            var agent = GetAgent(agentId);
            if (agent != null)
            {
                agent.SessionIds.Add(sessionId);
                agent.ActiveSessions++;
                _logger.LogInformation($"Agent {agentId} now has {agent.ActiveSessions} sessions");
            }
        }

        public void RemoveSession(string agentId, string sessionId)
        {
            var agent = GetAgent(agentId);
            if (agent != null)
            {
                agent.SessionIds.Remove(sessionId);
                agent.ActiveSessions = Math.Max(0, agent.ActiveSessions - 1);
            }
        }
    }
}
