namespace ChatRepository.Models
{
    public class ChatMessage
    {
        public string MessageId { get; set; } = Guid.NewGuid().ToString();
        public string SessionId { get; set; }
        public string SenderId { get; set; }
        public string SenderType { get; set; }
        public string Content { get; set; }
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}
