namespace ChatRepository.Models
{
    public class AgentSession
    {
        public string AgentId { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; }
        public DateTime ShiftStart { get; set; }
        public DateTime ShiftEnd { get; set; }
        public int MaxSessions { get; set; } = 10;
        public int ActiveSessions { get; set; } = 0;
        public List<string> SessionIds { get; set; } = new();

        public bool IsOnShift()
        {
            var now = DateTime.UtcNow;
            return now >= ShiftStart && now <= ShiftEnd && ActiveSessions < MaxSessions;
        }
    }
}
