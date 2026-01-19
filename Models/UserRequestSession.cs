namespace ChatRepository.Models
{
    public class UserRequestSession
    {
        public string SessionId { get; set; }
        public string UserId { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Waiting";
    }
}
