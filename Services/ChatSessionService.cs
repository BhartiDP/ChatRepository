using ChatRepository.Models;

namespace ChatRepository.Services
{
    public class ChatSessionService
    {
        private Dictionary<string, ChatSession> _sessions = new();
        private ILogger<ChatSessionService> _logger;

        public ChatSessionService(ILogger<ChatSessionService> logger)
        {
            _logger = logger;
        }

        public ChatSession CreateSession(string userId, string subject)
        {
            var sessionId = Guid.NewGuid().ToString();
            var session = new ChatSession
            {
                SessionId = sessionId,
                UserId = userId,
                Subject = subject,
                Status = "Waiting",
                CreatedAt = DateTime.UtcNow
            };

            _sessions[sessionId] = session;
            _logger.LogInformation($"Session {sessionId} created for user {userId}");
            return session;
        }

        public ChatSession GetSession(string sessionId)
        {
            _sessions.TryGetValue(sessionId, out var session);
            return session;
        }

        public List<ChatMessage> GetMessages(string sessionId)
        {
            var session = GetSession(sessionId);
            return session?.Messages ?? new List<ChatMessage>();
        }

        public ChatMessage AddMessage(string sessionId, string senderId, string senderType, string content)
        {
            var session = GetSession(sessionId);
            if (session == null)
                return null;

            var message = new ChatMessage
            {
                SessionId = sessionId,
                SenderId = senderId,
                SenderType = senderType,
                Content = content,
                SentAt = DateTime.UtcNow
            };

            session.Messages.Add(message);
            session.LastMessageAt = DateTime.UtcNow;
            return message;
        }

        public void UpdateStatus(string sessionId, string status)
        {
            var session = GetSession(sessionId);
            if (session != null)
            {
                session.Status = status;
                _logger.LogInformation($"Session {sessionId} status: {status}");
            }
        }

        public List<ChatSession> GetUserSessions(string userId)
        {
            return _sessions.Values
                .Where(s => s.UserId == userId && s.Status != "Inactive")
                .ToList();
        }

        public void AssignAgent(string sessionId, string agentId)
        {
            var session = GetSession(sessionId);
            if (session != null)
            {
                session.AgentId = agentId;
                session.Status = "Active";
                session.AssignedAt = DateTime.UtcNow;
            }
        }
    }
}
