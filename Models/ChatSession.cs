namespace ChatRepository.Models
{
    public class ChatSession
    {
        public string SessionId { get; set; }
        public string UserId { get; set; }
        public string AgentId { get; set; }
        public string Subject { get; set; }
        public string Status { get; set; } = "Waiting";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? AssignedAt { get; set; }
        public DateTime? LastMessageAt { get; set; }
        public List<ChatMessage> Messages { get; set; } = new();
    }
}
