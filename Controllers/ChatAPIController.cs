using Azure.Messaging.ServiceBus;
using ChatRepository.Models;
using ChatRepository.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ChatRepository.Controllers
{
    [ApiController]
    [Route("api/chat")]
    public class ChatAPIController : ControllerBase
    {
        private ServiceBusSender _sender;
        private ChatSessionService _sessionService;
        private AgentShiftService _agentService;
        private ILogger<ChatAPIController> _logger;

        public ChatAPIController(
            ServiceBusClient client,
            ChatSessionService sessionService,
            AgentShiftService agentService,
            ILogger<ChatAPIController> logger)
        {
            _sender = client.CreateSender("chat-request-queue");
            _sessionService = sessionService;
            _agentService = agentService;
            _logger = logger;
        }

        [HttpPost("request")]
        public async Task<IActionResult> CreateRequest([FromBody] CreateRequestDto dto)
        {
            if (string.IsNullOrEmpty(dto.UserId) || string.IsNullOrEmpty(dto.Subject))
                return BadRequest("UserId and Subject required");

            var session = _sessionService.CreateSession(dto.UserId, dto.Subject);

            var msg = JsonSerializer.Serialize(session);
            var busMsg = new ServiceBusMessage(msg)
            {
                SessionId = session.SessionId,
                MessageId = session.SessionId,
                ContentType = "application/json"
            };

            await _sender.SendMessageAsync(busMsg);
            _logger.LogInformation($"Request created: {session.SessionId}");

            return Ok(new { SessionId = session.SessionId, Status = "Waiting" });
        }

        [HttpGet("session/{sessionId}/messages")]
        public IActionResult GetMessages(string sessionId)
        {
            var session = _sessionService.GetSession(sessionId);
            if (session == null)
                return NotFound();

            var messages = _sessionService.GetMessages(sessionId);
            return Ok(new { SessionId = sessionId, Status = session.Status, Messages = messages });
        }

        [HttpGet("session/{sessionId}")]
        public IActionResult GetSession(string sessionId)
        {
            var session = _sessionService.GetSession(sessionId);
            if (session == null)
                return NotFound();

            return Ok(session);
        }

        [HttpPost("session/{sessionId}/message")]
        public IActionResult SendMessage(string sessionId, [FromBody] SendMessageDto dto)
        {
            var session = _sessionService.GetSession(sessionId);
            if (session == null)
                return NotFound();

            var msg = _sessionService.AddMessage(sessionId, dto.SenderId, dto.SenderType, dto.Content);
            return Ok(new { MessageId = msg?.MessageId });
        }

        [HttpGet("user/{userId}/sessions")]
        public IActionResult GetUserSessions(string userId)
        {
            var sessions = _sessionService.GetUserSessions(userId);
            return Ok(new { UserId = userId, Count = sessions.Count, Sessions = sessions });
        }

        [HttpGet("agents/available")]
        public IActionResult GetAvailableAgents()
        {
            var agents = _agentService.GetOnShiftAgents();
            return Ok(new { Available = agents.Count, Agents = agents });
        }
    }

    public class CreateRequestDto
    {
        public string UserId { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
    }

    public class SendMessageDto
    {
        public string SenderId { get; set; }
        public string SenderType { get; set; }
        public string Content { get; set; }
    }
}
