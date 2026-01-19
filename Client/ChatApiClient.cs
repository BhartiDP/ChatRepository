using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ChatRepository.Client
{
    
    public class ChatApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _userId;
        private string _currentSessionId;

        public ChatApiClient(string baseUrl, string userId)
        {
            _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
            _userId = userId;
        }

        /// <summary>
        /// Create a new support request
        /// </summary>
        public async Task<CreateRequestResponse> CreateSupportRequestAsync(string subject, string description)
        {
            var request = new CreateRequestDto
            {
                UserId = _userId,
                Subject = subject,
                Description = description
            };

            var response = await _httpClient.PostAsJsonAsync("/api/chat/request", request);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadAsAsync<CreateRequestResponse>();
            _currentSessionId = result.SessionId;
            return result;
        }

        
        public async Task<MessagesResponse> GetMessagesAsync(string sessionId = null)
        {
            sessionId ??= _currentSessionId;
            if (string.IsNullOrEmpty(sessionId))
                throw new InvalidOperationException("No session ID available");

            var response = await _httpClient.GetAsync($"/api/chat/session/{sessionId}/messages");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsAsync<MessagesResponse>();
        }

        
        public async Task<SendMessageResponse> SendMessageAsync(string content, string sessionId = null)
        {
            sessionId ??= _currentSessionId;
            if (string.IsNullOrEmpty(sessionId))
                throw new InvalidOperationException("No session ID available");

            var request = new SendMessageDto
            {
                SenderId = _userId,
                SenderType = "User",
                Content = content
            };

            var response = await _httpClient.PostAsJsonAsync($"/api/chat/session/{sessionId}/message", request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsAsync<SendMessageResponse>();
        }

        /// <summary>
        /// Get session details
        /// </summary>
        public async Task<SessionDetailsResponse> GetSessionAsync(string sessionId = null)
        {
            sessionId ??= _currentSessionId;
            if (string.IsNullOrEmpty(sessionId))
                throw new InvalidOperationException("No session ID available");

            var response = await _httpClient.GetAsync($"/api/chat/session/{sessionId}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsAsync<SessionDetailsResponse>();
        }

        /// <summary>
        /// Get all active sessions for the user
        /// </summary>
        public async Task<UserSessionsResponse> GetUserSessionsAsync()
        {
            var response = await _httpClient.GetAsync($"/api/chat/user/{_userId}/sessions");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsAsync<UserSessionsResponse>();
        }

        /// <summary>
        /// Start polling for messages and display them
        /// </summary>
        public async Task StartPollingAsync(string sessionId = null, int pollIntervalMs = 1000)
        {
            sessionId ??= _currentSessionId;
            if (string.IsNullOrEmpty(sessionId))
                throw new InvalidOperationException("No session ID available");

            Console.WriteLine($"Starting to poll for messages on session {sessionId}...");
            var lastMessageCount = 0;

            while (true)
            {
                try
                {
                    var messages = await GetMessagesAsync(sessionId);

                    if (messages.Messages.Count > lastMessageCount)
                    {
                        // Display new messages
                        for (int i = lastMessageCount; i < messages.Messages.Count; i++)
                        {
                            var msg = messages.Messages[i];
                            Console.WriteLine($"\n[{msg.SenderType}] {msg.Content}");
                        }
                        lastMessageCount = messages.Messages.Count;
                    }

                    // Check if session is still active
                    if (messages.Status == "Inactive" || messages.Status == "Resolved")
                    {
                        Console.WriteLine($"\nSession ended with status: {messages.Status}");
                        break;
                    }

                    await Task.Delay(pollIntervalMs);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error polling for messages: {ex.Message}");
                    await Task.Delay(pollIntervalMs);
                }
            }
        }
    }

    // DTO Classes
    public class CreateRequestDto
    {
        [JsonPropertyName("userId")]
        public string UserId { get; set; }

        [JsonPropertyName("subject")]
        public string Subject { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }
    }

    public class CreateRequestResponse
    {
        [JsonPropertyName("sessionId")]
        public string SessionId { get; set; }

        [JsonPropertyName("userId")]
        public string UserId { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }
    }

    public class SendMessageDto
    {
        [JsonPropertyName("senderId")]
        public string SenderId { get; set; }

        [JsonPropertyName("senderType")]
        public string SenderType { get; set; }

        [JsonPropertyName("content")]
        public string Content { get; set; }
    }

    public class SendMessageResponse
    {
        [JsonPropertyName("messageId")]
        public string MessageId { get; set; }

        [JsonPropertyName("sessionId")]
        public string SessionId { get; set; }

        [JsonPropertyName("sentAt")]
        public DateTime SentAt { get; set; }
    }

    public class MessageDto
    {
        [JsonPropertyName("messageId")]
        public string MessageId { get; set; }

        [JsonPropertyName("sessionId")]
        public string SessionId { get; set; }

        [JsonPropertyName("senderId")]
        public string SenderId { get; set; }

        [JsonPropertyName("senderType")]
        public string SenderType { get; set; }

        [JsonPropertyName("content")]
        public string Content { get; set; }

        [JsonPropertyName("sentAt")]
        public DateTime SentAt { get; set; }

        [JsonPropertyName("isRead")]
        public bool IsRead { get; set; }
    }

    public class MessagesResponse
    {
        [JsonPropertyName("sessionId")]
        public string SessionId { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("agentAssigned")]
        public bool AgentAssigned { get; set; }

        [JsonPropertyName("agentId")]
        public string AgentId { get; set; }

        [JsonPropertyName("messages")]
        public List<MessageDto> Messages { get; set; } = new();

        [JsonPropertyName("unreadCount")]
        public int UnreadCount { get; set; }
    }

    public class SessionDetailsResponse
    {
        [JsonPropertyName("sessionId")]
        public string SessionId { get; set; }

        [JsonPropertyName("userId")]
        public string UserId { get; set; }

        [JsonPropertyName("subject")]
        public string Subject { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }

        [JsonPropertyName("assignedToAgentAt")]
        public DateTime? AssignedToAgentAt { get; set; }

        [JsonPropertyName("agentId")]
        public string AgentId { get; set; }

        [JsonPropertyName("isActive")]
        public bool IsActive { get; set; }

        [JsonPropertyName("lastMessageAt")]
        public DateTime LastMessageAt { get; set; }
    }

    public class UserSessionsResponse
    {
        [JsonPropertyName("userId")]
        public string UserId { get; set; }

        [JsonPropertyName("sessionCount")]
        public int SessionCount { get; set; }

        [JsonPropertyName("sessions")]
        public List<SessionSummary> Sessions { get; set; } = new();
    }

    public class SessionSummary
    {
        [JsonPropertyName("sessionId")]
        public string SessionId { get; set; }

        [JsonPropertyName("subject")]
        public string Subject { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }

        [JsonPropertyName("lastMessageAt")]
        public DateTime LastMessageAt { get; set; }
    }

    // Example Usage
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var client = new ChatApiClient("https://localhost:7000", "user123");

            try
            {
                // Step 1: Create a support request
                Console.WriteLine("Creating support request...");
                var createResponse = await client.CreateSupportRequestAsync(
                    "Can't login to my account",
                    "I'm getting an error when trying to log in");
                Console.WriteLine($"✓ Session created: {createResponse.SessionId}");
                Console.WriteLine($"  Status: {createResponse.Status}");

                // Step 2: Send initial message
                await Task.Delay(1000);
                Console.WriteLine("\nSending message...");
                var msgResponse = await client.SendMessageAsync("I've tried resetting my password");
                Console.WriteLine($"✓ Message sent: {msgResponse.MessageId}");

                // Step 3: Start polling for responses (runs until session ends)
                Console.WriteLine("\nStarting message polling (1 second intervals)...");
                await client.StartPollingAsync();

                // Step 4: Get final session details
                var finalSession = await client.GetSessionAsync();
                Console.WriteLine($"\nFinal session status: {finalSession.Status}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
